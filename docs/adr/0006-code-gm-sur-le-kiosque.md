# ADR 0006 — Code GM affiché sur l'écran TV du kiosque

**Statut :** Accepté
**Date :** 2026-10-07

## Contexte

Le code GM protège la console du game master : n'importe qui sur le réseau peut ouvrir `/gm/`. Il est tiré au hasard à chaque démarrage et n'est affiché que dans la bannière de la console du serveur, jamais dans les logs ni dans une réponse HTTP (ADR 0001, CLAUDE.md).

Sur un Raspberry Pi (phase 7), le serveur tourne en service systemd, sans console visible : personne ne voit la bannière. Sa sortie standard part de plus dans journald, qui est un journal. Le Pi est branché en HDMI sur la TV et y affiche l'écran TV dans Chromium en kiosque, sur `http://localhost:<port>/display/`. Le GM n'a pas forcément d'ordinateur pour se connecter au Pi en SSH le soir de la partie.

## Décision

Quand l'option `GameMaster:ShowCodeOnLocalDisplay` est activée, le serveur envoie le code GM à l'écran TV connecté **depuis le Pi lui-même**, qui l'affiche discrètement dans le lobby et pendant l'attente de reprise d'une partie, et le masque dès que la partie a commencé : les joueurs qui regardent la TV n'ont plus à le voir.

- Une connexion est locale si son adresse distante est une adresse de bouclage et que la requête ne porte aucun en-tête de proxy (`X-Forwarded-For`, `Forwarded`). Le serveur n'interprète jamais ces en-têtes.
- Le code n'entre ni dans l'état de jeu ni dans la projection `Display` : il est envoyé à part (`ReceiveGameMasterCode`), à la seule connexion concernée.
- L'option est désactivée par défaut. L'installation du kiosque sur le Pi (`install.sh --kiosk`) l'active.
- Sous systemd, la bannière n'est plus écrite, puisque la sortie standard n'est pas une console interactive : le code n'arrive jamais dans journald.

### Alternatives écartées

- **Fichier lisible en SSH seulement :** le GM doit avoir un ordinateur et savoir s'en servir le soir de la partie.
- **Code fixe dans la configuration du Pi :** un code qui ne change jamais finit par être connu des habitués.
- **Code masqué dès la première connexion du GM :** une seconde console, ou la même après un rechargement sur un autre appareil, exigerait un redémarrage du serveur.
- **Code envoyé à tout écran TV :** n'importe quel appareil du réseau pourrait ouvrir `/display/` et le lire.

## Conséquences

### Bénéfices

- Le Pi s'utilise sans clavier, sans écran supplémentaire et sans SSH.
- Aucun appareil du réseau autre que le Pi ne peut obtenir le code.

### Coûts et contraintes

- Toute personne qui regarde la TV voit le code. La protection repose sur la présence du GM : un invité qui le lirait pourrait piloter la partie depuis son téléphone. Acceptable pour une soirée entre amis, pas pour un public inconnu.
- Un proxy placé devant le serveur sur le Pi lui-même ferait passer toutes les connexions pour locales : l'exigence de l'absence d'en-tête de proxy l'écarte, et aucun proxy n'est prévu sur le Pi.

### Suivi

- CLAUDE.md : règle de l'interface GM protégée et tableau « Décisions ».
- US-E21-01 (bannière sous systemd) et US-E21-03 (envoi du code et tests de non-fuite).
