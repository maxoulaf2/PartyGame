# E21 — Déploiement sur Raspberry Pi

**Phase :** 7. Raspberry Pi et terrain
**Objectif :** qu'un Raspberry Pi branché sur la TV héberge seul la soirée : il démarre le serveur et l'écran TV tout seul à la mise sous tension, sans clavier ni souris, et tient la charge d'une vraie partie.

## Déjà en place

- **Packs compatibles :** la casse des médias est vérifiée partout, pour qu'un pack préparé sur Windows fonctionne sur le Pi (US-E06-02).
- **Logs et données à côté de l'exécutable :** `logs/`, `data/` et `packs/` sont relatifs au dossier de l'exécutable, pas au dossier courant, ce qui convient à un service systemd.
- **Lecture automatique :** l'écran TV détecte que le flag `--autoplay-policy=no-user-gesture-required` permet le son et n'affiche pas le bouton « Démarrer » (US-E14-01).
- **Simulateur de joueurs :** les bots jouent tous les modes, avec un bot GM (US-E12-01), et résument le délai de diffusion.

## Matériel de référence

Le Pi disponible est un **Raspberry Pi 3 Model B v1.2** : 4 cœurs Cortex-A53 à 1,2 GHz, **1 Go** de mémoire, Wi-Fi 2,4 GHz et Ethernet 100 Mbit/s. C'est la cible minimale : ce qui tient sur lui tient sur un Pi 4 ou 5. Les modèles plus anciens (Pi 1, Pi 2, Zero de première génération) ne sont pas pris en charge par .NET 10 en 64 bits.

## User stories

| US | Titre | Statut | Dépend de |
|---|---|---|---|
| [US-E21-01](US-E21-01-publication-et-installation.md) | Publication et installation sur le Pi | Terminée | — |
| [US-E21-02](US-E21-02-ecran-tv-en-kiosque.md) | Écran TV en kiosque sur le Pi | Terminée | US-E21-01 |
| [US-E21-03](US-E21-03-code-gm-sur-le-kiosque.md) | Code GM affiché sur l'écran TV du kiosque | Terminée | US-E21-02 |
| [US-E21-04](US-E21-04-test-de-charge.md) | Test de charge avec 20 bots sur le Pi | Terminée | US-E21-02 |

## Décisions

Toutes les décisions qui bloquaient l'épopée sont prises (2026-10-07).

1. **Raspberry Pi OS Lite 64 bits (Bookworm), sans bureau :** avec 1 Go de mémoire, le bureau complet est trop lourd à côté du serveur et de Chromium. Le serveur est publié pour `linux-arm64`. Options écartées : l'OS avec bureau, et un OS 32 bits (`linux-arm`), plus lent et sans intérêt sur un Pi 3.
2. **Publication sur le PC, installation par script sur le Pi :** un script PowerShell publie le serveur en `linux-arm64` autonome (`--self-contained`), front compris, dans une archive. Un script bash, copié avec elle sur le Pi, installe ou met à jour le service systemd et le kiosque. Ni SDK .NET ni Node.js sur le Pi. Options écartées : construire sur le Pi (lent et lourd sur carte SD), et une image SD prête à flasher (trop coûteuse à produire et à maintenir).
3. **Écran TV en kiosque sur le Pi lui-même, confirmé par le test de charge :** le Pi est branché en HDMI sur la TV et y affiche `/display/` dans Chromium en kiosque, lancé par un compositeur minimal (`cage`). Le test de charge (US-E21-04) a montré que le Pi 3 tient une partie d'une vingtaine de joueurs. En secours, le repli documenté est d'ouvrir l'écran TV sur un autre appareil (PC, navigateur de la TV), le Pi restant le seul serveur. Options écartées : un écran TV toujours sur un autre appareil, et un Pi plus récent obligatoire.
4. **Code GM affiché en permanence sur l'écran TV du kiosque :** sur un Pi sans console, personne ne voit la bannière de démarrage. Le serveur envoie donc le code GM à l'écran TV du kiosque, qui l'affiche discrètement tant que le serveur tourne. Seul un écran TV connecté depuis le Pi lui-même (adresse de bouclage) le reçoit, et seulement si l'option `GameMaster:ShowCodeOnLocalDisplay` est activée, ce que fait l'installation sur le Pi. Voir l'[ADR 0006](../../docs/adr/0006-code-gm-sur-le-kiosque.md). Options écartées : un fichier lisible en SSH seulement (le GM n'a pas forcément d'ordinateur pour s'y connecter), un code fixe dans la configuration du Pi, et un code masqué après la première connexion du GM (il faudrait redémarrer pour connecter une seconde console).

## Ordre de réalisation suggéré

1. US-E21-01, puis US-E21-02 sur le Pi.
2. US-E21-03 et US-E21-04, indépendantes. Mesurer tôt : si le Pi 3 ne tient pas la charge, le repli de la décision 3 change le guide du GM (E22).

## Critère de sortie (phase 7)

Voir le README de [E22](../E22-preparation-du-terrain/README.md#critère-de-sortie-phase-7).
