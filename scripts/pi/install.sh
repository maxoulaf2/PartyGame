#!/usr/bin/env bash
# Installs or updates PartyGame on a Raspberry Pi, from the folder extracted from the archive made by
# scripts/publish-pi.ps1. Run it with sudo from that folder: sudo ./install.sh, or sudo ./install.sh --kiosk
# to also show the TV screen on the Pi's HDMI output. Once installed, the kiosk is kept by later updates.
#
# The binaries in /opt/partygame are replaced, and packs/ becomes a copy of the archive's; data/ (the saved
# game), logs/ and the local settings in /etc/partygame/partygame.env are kept. Every check runs before the first change.
set -euo pipefail

readonly app_dir=/opt/partygame
readonly env_file=/etc/partygame/partygame.env
readonly unit_file=/etc/systemd/system/partygame.service
readonly account=partygame
readonly kiosk_unit_file=/etc/systemd/system/partygame-kiosk.service
readonly kiosk_account=partygame-kiosk
readonly kiosk_home=/var/lib/partygame-kiosk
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

kiosk=false
[[ -f $kiosk_unit_file ]] && kiosk=true
for argument in "$@"; do
    case $argument in
        --kiosk) kiosk=true ;;
        *) fail "option « $argument » inconnue. Usage : sudo ./install.sh [--kiosk]" ;;
    esac
done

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

for file in app/PartyGame.Server app/appsettings.json app/wwwroot/index.html kiosk.sh; do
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
# The kiosk needs a compositor that shows a single application (cage), Chromium, and PipeWire to mix its
# sounds on the HDMI card, which takes a single stream (pactl finds its output): packages of the OS.
kiosk_packages=(cage pipewire pipewire-pulse wireplumber pulseaudio-utils)
kiosk_ready() {
    local package
    for package in "${kiosk_packages[@]}"; do
        [[ $(dpkg-query -W -f='${db:Status-Status}' "$package" 2>/dev/null) == installed ]] || return 1
    done
    { command -v chromium-browser || command -v chromium; } >/dev/null
}
if $kiosk; then
    if kiosk_ready; then
        printf '    Kiosque à jour\n'
    else
        printf '    Installation de cage, Chromium et PipeWire pour le kiosque (le Pi doit avoir accès à Internet)…\n'
        apt-get update -qq || fail 'mise à jour de la liste des paquets impossible. Connectez le Pi à Internet, puis relancez le script.'
        browser=chromium-browser
        apt-cache show "$browser" >/dev/null 2>&1 || browser=chromium
        apt-get install -y -qq "$browser" "${kiosk_packages[@]}" >/dev/null ||
            fail "installation de cage, $browser et PipeWire impossible."
    fi
fi

# --- Service account --------------------------------------------------------------------------
step 'Compte de service'
if id -u "$account" >/dev/null 2>&1; then
    printf '    %s existe déjà\n' "$account"
else
    useradd --system --home-dir "$app_dir" --no-create-home --shell /usr/sbin/nologin "$account"
    printf '    %s créé\n' "$account"
fi
if $kiosk; then
    if ! id -u "$kiosk_account" >/dev/null 2>&1; then
        useradd --system --home-dir "$kiosk_home" --create-home --shell /usr/sbin/nologin "$kiosk_account"
        printf '    %s créé\n' "$kiosk_account"
    fi
    # Screen, GPU, sound, and the input devices that cage opens.
    for group in video render audio input; do
        if getent group "$group" >/dev/null; then
            usermod -a -G "$group" "$kiosk_account"
        fi
    done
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
cp "$source_dir/kiosk.sh" "$app_dir/"
chown -R root:root "$app_dir"
chmod 755 "$app_dir/PartyGame.Server" "$app_dir/kiosk.sh"

for folder in "${kept[@]}"; do
    mkdir -p "$app_dir/$folder"
done
# The packs of the Pi mirror the ones of the archive: a pack removed from packs/ on the PC is removed here.
if [[ -d $source_dir/packs ]]; then
    find "$app_dir/packs" -mindepth 1 -delete
    cp -R "$source_dir/packs/." "$app_dir/packs/"
    printf "    Packs remplacés par ceux de l'archive\n"
fi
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

# Code GM fixe, 6 chiffres (défaut : un nouveau code à chaque démarrage). Éviter 123456 ou 000000.
#GameMaster__Code=482917

# Kiosque de l'écran TV (sudo ./install.sh --kiosk). Après un changement : sudo systemctl restart partygame-kiosk
# Code GM affiché dans un coin de l'écran TV du kiosque (défaut : true avec --kiosk). Après un changement :
#   sudo systemctl restart partygame
#GameMaster__ShowCodeOnLocalDisplay=false
# Flags de Chromium en plus, par exemple --disable-gpu si l'image présente des artefacts.
#KIOSK_CHROMIUM_FLAGS=--disable-gpu
# Carte son de l'écran TV (défaut : la première sortie HDMI ; liste : cat /proc/asound/cards).
#ALSA_CARD=vc4hdmi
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
# The kiosk shows the code of the game master, which nobody sees on the console of a Pi (ADR 0006).
Environment=GameMaster__ShowCodeOnLocalDisplay=$kiosk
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

# --- Kiosk ------------------------------------------------------------------------------------
# Called once the server answers, so that the TV shows the screen at once.
install_kiosk() {
    step 'Kiosque'
    # A login session on tty1 gives cage the screen, the GPU and the sound (pam_systemd).
    cat >/etc/pam.d/partygame-kiosk <<'PAM'
# Written by install.sh: session of the PartyGame kiosk on tty1.
auth     required pam_unix.so nullok
account  required pam_unix.so
session  required pam_unix.so
session  required pam_systemd.so
PAM
    cat >"$kiosk_unit_file" <<UNIT
# Written by install.sh at each installation: put local settings in $env_file instead.
[Unit]
Description=PartyGame TV screen in kiosk
Wants=partygame.service systemd-logind.service
After=partygame.service systemd-logind.service systemd-user-sessions.service
# The kiosk takes the console of tty1.
Conflicts=getty@tty1.service
After=getty@tty1.service

[Service]
Type=simple
User=$kiosk_account
PAMName=partygame-kiosk
TTYPath=/dev/tty1
TTYReset=yes
TTYVHangup=yes
TTYVTDisallocate=yes
StandardInput=tty-fail
StandardOutput=journal
UtmpIdentifier=tty1
UtmpMode=user
EnvironmentFile=$env_file
ExecStart=$app_dir/kiosk.sh
# Chromium closed or crashed: shown again in a few seconds, on the current screen of the game.
Restart=always
RestartSec=2

[Install]
WantedBy=multi-user.target
UNIT
    systemctl daemon-reload
    systemctl disable --quiet getty@tty1.service 2>/dev/null || true
    systemctl enable --quiet partygame-kiosk
    systemctl restart partygame-kiosk
}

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
        if $kiosk; then
            install_kiosk
            printf '  Kiosque     : écran TV sur la sortie HDMI du Pi (journalctl -u partygame-kiosk)\n'
        fi
        exit 0
    fi
    sleep 1
done
fail "le serveur ne répond pas sur le port $port après 60 s. Consultez « journalctl -u partygame -n 50 »."
