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

## Test de charge

À compléter par US-E21-04 : 20 bots, délai de diffusion, processeur, fluidité de la TV, comparaison sans kiosque.
