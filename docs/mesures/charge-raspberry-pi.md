# Charge sur le Raspberry Pi

Mesures demandées par US-E21-02 (mémoire avec le kiosque) et US-E21-04 (test de charge) pour la phase 7 : le Raspberry Pi 3 Model B (1 Go) doit héberger seul la soirée, serveur et écran TV en kiosque compris.

## Protocole mémoire

1. Installer avec `sudo ./install.sh --kiosk`, redémarrer le Pi, attendre 2 à 3 minutes que le démarrage se stabilise.
2. Mettre le Pi dans l'état à mesurer (lobby, ou partie en cours avec des bots lancés depuis un PC).
3. Relever, en SSH :
   - la mémoire disponible : colonne `available` de `free -m` ;
   - le swap ou le zram : `swapon --show` ;
   - la mémoire réelle (PSS) du serveur et du kiosque (cage et tous les processus de Chromium), qui répartit la mémoire partagée entre les processus au lieu de la compter plusieurs fois :

     ```bash
     sudo sh -c 'for p in $(pgrep -f /opt/partygame/PartyGame.Server); do awk "/^Pss:/{print \$2}" /proc/$p/smaps_rollup; done' | awk '{s+=$1} END {printf "Serveur : %d Mo\n", s/1024}'
     sudo sh -c 'for p in $(pgrep -u partygame-kiosk); do awk "/^Pss:/{print \$2}" /proc/$p/smaps_rollup; done' | awk '{s+=$1} END {printf "Kiosque : %d Mo\n", s/1024}'
     ```

   - la mémoire réservée au GPU : `vcgencmd get_mem gpu`.

## Résultats mémoire

| Date | État | Disponible / total | zram utilisé / taille | Serveur (PSS) | Kiosque (PSS) | GPU |
|---|---|---|---|---|---|---|
| 2026-10-07 | Partie en cours, 10 bots | 370 Mo / 905 Mo | 83,6 Mo / 905 Mo | 113 Mo | 417 Mo | 76 Mo |

Le zram était déjà actif : Raspberry Pi OS l'active d'office, l'installation n'a rien eu à faire.

## Analyse

- **Le kiosque tient en mémoire.** En pleine partie, il reste 370 Mo disponibles, soit 40 % de la mémoire, alors que la mesure demandée pour le lobby est moins exigeante. Aucun réglage de `gpu_mem` ni du zram n'est nécessaire.
- **Chromium est le principal consommateur** : 417 Mo, près de quatre fois le serveur (113 Mo). Si la mémoire venait à manquer à 20 joueurs, c'est lui qu'il faudrait alléger, ou déplacer l'écran TV sur un autre appareil (repli de la décision 3 du README de E21).
- **Le zram travaille un peu** (84 Mo compressés) : le système y range des pages peu utilisées, ce qui est son rôle et ne signale pas de manque.

## Protocole du test de charge

1. Sur le Pi, en SSH : ajouter `KIOSK_CHROMIUM_FLAGS=--show-fps-counter` dans `/etc/partygame/partygame.env`, puis `sudo systemctl restart partygame partygame-kiosk`. Le compteur d'images par seconde s'affiche en haut de la TV. Retirer la ligne après la mesure.
2. Lire le code GM sur la TV, puis lancer les bots depuis le PC, avec le pack qui couvre tous les modes :

   ```bash
   dotnet run --project tools/PartyGame.Bots -- --url http://<ip-du-pi>:5000 --count 20 --behavior random:14,fast:3,flaky:3 --gm-code <code> --pack soiree-exemple
   ```

3. Pendant la partie, relever en SSH, toutes les 5 s jusqu'à la fin, le processeur et la mémoire du serveur et du kiosque (`%CPU` cumulé de tous leurs processus, sur 400 % pour les 4 cœurs) :

   ```bash
   top -b -d 5 | grep -E "^top|^MiB|PartyGame|chrom|cage" | tee charge.txt
   ```

   et, au plus fort de la partie, la mémoire comme dans le [protocole mémoire](#protocole-mémoire). Après la partie, `journalctl -k | grep -i "out of memory"` doit être vide.
4. Pendant le blind test, écouter les extraits (coupure, saccade) et noter le compteur d'images par seconde lors des animations (révélation, classement), ou filmer la TV à défaut.
5. Noter le dernier résumé des bots : délai de diffusion (médiane, 95e centile), reconnexions, et arbitrages. Les bots `fast` buzzent dès l'ouverture : un buzzer « gagné par un buzz plus tardif » est un arbitrage où un bot `fast` avait appuyé plus tôt que le gagnant, ce qui doit rester à 0. Vérifier aussi qu'aucun incident n'apparaît dans la console GM.
6. Recommencer sans kiosque : `sudo systemctl stop partygame-kiosk`, écran TV ouvert sur le PC (`http://<ip-du-pi>:5000/display/`), et mêmes relevés.

Seuils d'une soirée tenue : 95e centile du délai de diffusion sous 250 ms, aucun processus tué faute de mémoire, extraits du blind test sans coupure.

## Résultats du test de charge

| Date | Écran TV | Délai médian / 95e centile | Processeur serveur / kiosque (sur 400 %) | Disponible / total | zram utilisé | Images par seconde | Extraits | Arbitrages (plus tardifs) | Incidents |
|---|---|---|---|---|---|---|---|---|---|
| | Kiosque sur le Pi | | | | | | | | |
| | PC | | — | | | — | | | |

## Conclusion du test de charge

À rédiger après la mesure : kiosque sur le Pi 3 retenu, retenu avec des réglages (animations réduites, accélération GPU), ou remplacé par le repli de la décision 3 du README de E21.
