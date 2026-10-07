### US-E21-02 — Écran TV en kiosque sur le Pi

**Statut :** En cours

**En tant que** opérateur
**je veux** que le Pi branché sur la TV affiche l'écran TV en plein écran, son compris, dès sa mise sous tension
**afin de** n'avoir ni clavier, ni souris, ni PC à brancher le soir de la partie

**Critères d'acceptation**
- Étant donné le Pi installé (US-E21-01) avec l'option kiosque (`sudo ./install.sh --kiosk`), quand il est mis sous tension, branché en HDMI sur la TV, alors la TV affiche l'écran TV en plein écran, sans barre, curseur ni message du navigateur, dès que le serveur répond.
- Étant donné le kiosque, quand l'écran TV s'ouvre, alors le bouton « Démarrer » n'apparaît pas, le son sort par la TV (HDMI), et la console GM n'affiche pas « Son de la TV non activé ».
- Étant donné le kiosque, quand le serveur n'est pas encore prêt au démarrage, alors la TV affiche un écran d'attente neutre (jamais une page d'erreur du navigateur) et l'écran TV s'ouvre dès que le serveur répond.
- Étant donné Chromium qui se ferme ou plante, quand cela arrive, alors il est relancé seul en quelques secondes, et l'écran TV reprend l'écran courant de la partie.
- Étant donné une soirée de plusieurs heures sans interaction, quand le temps passe, alors l'écran ne se met jamais en veille ni en économiseur d'écran.
- Étant donné une TV qui rogne les bords de l'image, quand l'opérateur règle le débordement, alors un réglage documenté dans `partygame.env` ou `config.txt` le corrige.
- Étant donné le kiosque, quand on mesure la mémoire après le démarrage, partie dans le lobby, alors la mémoire disponible est consignée dans `docs/mesures/charge-raspberry-pi.md`.

**Comportement en cas d'erreur**
Côté public : jamais de page d'erreur du navigateur, au pire l'écran d'attente. Côté GM : la ligne « Écran TV » de la console montre la TV déconnectée, comme aujourd'hui.

**Notes techniques**
- Raspberry Pi OS Lite n'a pas de bureau : installer `cage` (compositeur Wayland qui n'affiche qu'une application) et `chromium-browser` par `apt`, dans `install.sh --kiosk`. Ce sont des paquets de l'OS, pas des dépendances du projet ; Chromium ne doit faire aucun appel réseau sortant (désactiver les mises à jour de composants, la traduction, les suggestions, `--no-first-run`, `--disable-component-update`…), à vérifier par une capture réseau.
- Un service systemd `partygame-kiosk`, lancé après `partygame` sur le compte `partygame` (ou un compte dédié), avec `Restart=always`. Il ouvre `http://localhost:<port>/display/` : l'adresse de bouclage est ce qui permet le code GM (US-E21-03).
- Flags : `--kiosk --autoplay-policy=no-user-gesture-required --noerrdialogs --disable-session-crashed-bubble --check-for-update-interval=31536000`, et un profil temporaire pour ne jamais afficher la restauration de session.
- Attente du serveur : une petite page locale d'attente, ou une boucle `curl /health` avant de lancer Chromium.
- Mémoire : 1 Go pour le serveur et Chromium. Réduire la mémoire GPU au strict utile (`gpu_mem`) et activer le zram si la mesure le demande. Accélération GPU de Chromium sur le Pi 3 : à mesurer, désactivée si elle provoque des artefacts.

**Hors périmètre**
- Le code GM sur l'écran TV (US-E21-03).
- Le pilotage de la TV (allumage, entrée HDMI) par HDMI-CEC.
- Un écran TV sur un autre appareil : c'est le fonctionnement actuel, sans changement.
