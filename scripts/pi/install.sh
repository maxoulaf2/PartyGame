#!/usr/bin/env bash
# Installs or updates PartyGame on a Raspberry Pi, from the folder extracted from the archive made by
# scripts/publish-pi.ps1. Run it with sudo from that folder: sudo ./install.sh
#
# The binaries in /opt/partygame are replaced; data/ (the saved game), packs/, logs/ and the local settings
# in /etc/partygame/partygame.env are kept. Every check runs before the first change.
set -euo pipefail

readonly app_dir=/opt/partygame
readonly env_file=/etc/partygame/partygame.env
readonly unit_file=/etc/systemd/system/partygame.service
readonly account=partygame
# Folders the server writes, next to its executable: never replaced by an update.
readonly kept=(data packs logs)

source_dir=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)
readonly source_dir
current_step=''

step() {
    current_step=$1
    printf '==> %s\n' "$1"
}

fail() {
    printf '\nInstallation impossible (%s) : %s\n' "$current_step" "$1" >&2
    exit 1
}

trap 'fail "la commande « $BASH_COMMAND » a échoué."' ERR

# --- Checks: nothing is changed before they all pass ------------------------------------------
step 'Vérifications'
[[ $EUID -eq 0 ]] || fail 'lancez le script avec sudo : sudo ./install.sh'
command -v systemctl >/dev/null || fail 'systemd est introuvable : il faut Raspberry Pi OS.'

architecture=$(dpkg --print-architecture 2>/dev/null || uname -m)
[[ $architecture == arm64 ]] \
    || fail "système $architecture : PartyGame demande Raspberry Pi OS 64 bits. Réinstallez la carte SD avec « Raspberry Pi OS Lite (64-bit) »."

model=$(tr -d '\0' </proc/device-tree/model 2>/dev/null || echo 'inconnu')
[[ $model =~ ^Raspberry\ Pi\ (3|4|5|400|500|Zero\ 2|Compute\ Module\ [345]) ]] \
    || fail "modèle « $model » non pris en charge : il faut un Raspberry Pi 3, 4 ou 5, ou un Zero 2 W."

for file in app/PartyGame.Server app/appsettings.json app/wwwroot/index.html packs; do
    [[ -e $source_dir/$file ]] \
        || fail "archive incomplète, $file manque. Refaites l'archive avec .\\scripts\\publish-pi.ps1, recopiez-la et extrayez-la entièrement."
done
printf '    %s, %s\n' "$model" "$architecture"

# --- System dependencies ----------------------------------------------------------------------
# A self-contained .NET still needs ICU, for the Unicode normalization of nicknames and answers.
step 'Dépendances'
# Not grep -q: it would stop reading early, and pipefail would then see ldconfig fail.
if ldconfig -p | grep 'libicuuc\.so' >/dev/null; then
    printf '    À jour\n'
else
    printf "    Installation d'ICU (le Pi doit avoir accès à Internet)…\n"
    apt-get update -qq || fail 'mise à jour de la liste des paquets impossible. Connectez le Pi à Internet, puis relancez le script.'
    icu=$(apt-cache pkgnames libicu | grep -E '^libicu[0-9]+$' | sort -V | tail -n 1 || true)
    [[ -n $icu ]] || fail 'paquet ICU (libicu) introuvable.'
    apt-get install -y -qq --no-install-recommends "$icu" >/dev/null || fail "installation de $icu impossible."
fi

# --- Service account --------------------------------------------------------------------------
step 'Compte de service'
if id -u "$account" >/dev/null 2>&1; then
    printf '    %s existe déjà\n' "$account"
else
    useradd --system --home-dir "$app_dir" --no-create-home --shell /usr/sbin/nologin "$account"
    printf '    %s créé\n' "$account"
fi

# --- Binaries ---------------------------------------------------------------------------------
step "Installation dans $app_dir"
if systemctl is-active --quiet partygame; then
    systemctl stop partygame
fi
mkdir -p "$app_dir"
exclusions=()
for folder in "${kept[@]}"; do
    exclusions+=(! -name "$folder")
done
find "$app_dir" -mindepth 1 -maxdepth 1 "${exclusions[@]}" -exec rm -rf {} +
cp -R "$source_dir/app/." "$app_dir/"
chown -R root:root "$app_dir"
chmod 755 "$app_dir/PartyGame.Server"

for folder in "${kept[@]}"; do
    mkdir -p "$app_dir/$folder"
done
# The sample packs are added, never written over: the operator may have changed or replaced them.
for pack in "$source_dir"/packs/*/; do
    [[ -e $app_dir/packs/$(basename "$pack") ]] || cp -R "$pack" "$app_dir/packs/"
done
for folder in "${kept[@]}"; do
    chown -R "$account:$account" "$app_dir/$folder"
done

# --- Settings ---------------------------------------------------------------------------------
step 'Réglages'
if [[ -f $env_file ]]; then
    printf '    %s conservé\n' "$env_file"
else
    mkdir -p "$(dirname "$env_file")"
    cat >"$env_file" <<'EOF'
# Réglages locaux de PartyGame, lus par le service partygame au démarrage.
# Pour en changer un : retirez le « # » en début de ligne, modifiez la valeur, puis
#   sudo systemctl restart partygame
# Les mises à jour de PartyGame conservent ce fichier.
# Un réglage « Section:Nom » de la documentation s'écrit ici « Section__Nom ».

# Port d'écoute des pages et du hub (défaut : 5000).
#Network__Port=5000

# Adresse annoncée par le QR code, si la détection automatique choisit la mauvaise interface.
#Network__AdvertisedAddress=192.168.1.10

# Dossier des packs (défaut : /opt/partygame/packs). Le compte partygame doit pouvoir le lire.
#Packs__Directory=/opt/partygame/packs

# Fenêtre d'arbitrage du buzzer, en millisecondes (0 à 1000, défaut : 250).
#Buzzer__ArbitrationMilliseconds=250
EOF
    printf '    %s créé\n' "$env_file"
fi

# --- Service ----------------------------------------------------------------------------------
step 'Service systemd'
cat >"$unit_file" <<EOF
# Written by install.sh at each installation: put local settings in $env_file instead.
[Unit]
Description=PartyGame
# The address shown by the QR code is detected at startup: wait for the network.
Wants=network-online.target
After=network-online.target

[Service]
Type=exec
User=$account
Group=$account
WorkingDirectory=$app_dir
ExecStart=$app_dir/PartyGame.Server
Environment=ASPNETCORE_ENVIRONMENT=Production
EnvironmentFile=$env_file
# The game is saved at each change and resumed after a restart (E11).
Restart=always
RestartSec=2

[Install]
WantedBy=multi-user.target
EOF
systemctl daemon-reload
systemctl enable --quiet partygame
systemctl restart partygame

# --- Health -----------------------------------------------------------------------------------
step 'Démarrage'
port=$(
    # shellcheck disable=SC1090
    . "$env_file"
    echo "${Network__Port:-5000}"
)
for _ in $(seq 60); do
    if curl -fsS "http://localhost:$port/health" >/dev/null 2>&1; then
        address=$(hostname -I | awk '{ print $1 }')
        printf '\nPartyGame est installé et démarré.\n'
        printf '  Écran TV    : http://%s:%s/display/\n' "${address:-<ip-du-pi>}" "$port"
        printf '  Game master : http://%s:%s/gm/\n' "${address:-<ip-du-pi>}" "$port"
        printf '  Journal     : journalctl -u partygame\n'
        exit 0
    fi
    sleep 1
done
fail "le serveur ne répond pas sur le port $port après 60 s. Consultez « journalctl -u partygame -n 50 »."
