### US-E21-01 — Publication et installation sur le Pi

**Statut :** En cours

**En tant que** opérateur
**je veux** préparer une archive du serveur sur mon PC puis l'installer sur le Pi en une commande
**afin de** héberger la soirée sur le Pi sans y installer d'outils de développement, et de le mettre à jour aussi simplement

**Critères d'acceptation**
- Étant donné le dépôt sur le PC, quand l'opérateur exécute `.\scripts\publish-pi.ps1`, alors le script construit le front, publie le serveur en `linux-arm64` autonome et produit une archive `partygame-linux-arm64-<version>.tar.gz` qui contient le serveur, le front, les packs d'exemple et le script d'installation.
- Étant donné un Pi sous Raspberry Pi OS Lite 64 bits fraîchement installé, avec l'archive copiée dessus (`scp`), quand l'opérateur exécute `sudo ./install.sh`, alors le serveur est installé dans `/opt/partygame`, sous un compte système dédié `partygame`, et un service systemd `partygame` est activé et démarré.
- Étant donné le Pi installé, quand il est mis sous tension, alors le serveur démarre seul, et `http://<ip-du-pi>:5000/health` répond `Healthy` depuis un téléphone du même réseau.
- Étant donné le serveur arrêté brutalement (`kill -9`, exception fatale), quand systemd le constate, alors il le redémarre en quelques secondes, et la reprise de partie (E11) est proposée au GM.
- Étant donné une installation existante, quand l'opérateur installe une nouvelle archive, alors les binaires sont remplacés, mais `data/` (partie en cours), `packs/` (packs ajoutés par l'opérateur) et `logs/` sont conservés, ainsi que les réglages locaux.
- Étant donné les réglages locaux, quand l'opérateur veut changer le port ou le dossier des packs, alors il édite un seul fichier, `/etc/partygame/partygame.env`, documenté par des commentaires, et redémarre le service.
- Étant donné un Pi 32 bits, un modèle non pris en charge ou une archive incomplète, quand `install.sh` s'exécute, alors il s'arrête avant toute modification, avec un message précis.
- Étant donné le serveur lancé par systemd, quand le code GM est généré, alors il n'apparaît pas dans le journal systemd (`journalctl -u partygame`) : la bannière n'est écrite que sur une vraie console.
- Étant donné les tests, quand ils s'exécutent, alors un test vérifie que la bannière n'est pas écrite quand la sortie standard n'est pas un terminal interactif, et `install.sh` passe `shellcheck` s'il est disponible.

**Comportement en cas d'erreur**
Côté opérateur : chaque script s'arrête au premier problème, avec un message en français qui nomme l'étape. Côté joueurs et public : sans objet.

**Notes techniques**
- `dotnet publish src/PartyGame.Server -c Release -r linux-arm64 --self-contained`, après `npm run build`. Le script réutilise les vérifications de `scripts/start.ps1` (SDK, Node, types générés à jour) plutôt que de les recopier.
- Service : `Restart=always`, `WorkingDirectory=/opt/partygame`, `EnvironmentFile=/etc/partygame/partygame.env`, `ASPNETCORE_ENVIRONMENT=Production`. Les dossiers `data/`, `packs/` et `logs/` appartiennent au compte `partygame`.
- Écrire sur la carte SD le moins possible : les logs fichiers de Serilog restent, mais la console n'est pas dupliquée dans journald au-delà du nécessaire (niveau `Warning`). À vérifier en mesure (US-E21-04).
- Bannière et code GM : sous systemd, la sortie standard part dans journald, qui est un journal. `StartupBanner` ne s'écrit que si la console est interactive (`Console.IsOutputRedirected`) ; l'adresse des pages est journalisée en `Information` sans le code. Le code passe par l'écran TV du kiosque (US-E21-03).
- Le pare-feu n'est pas activé par défaut sur Raspberry Pi OS : rien à configurer, le documenter.
- Ajouter le script et l'archive à la section « Commandes » de CLAUDE.md, et compléter `docs/installation.md` d'une section Raspberry Pi (préparation de la carte SD avec Raspberry Pi Imager, SSH, installation, mise à jour, réglages).
- Aucune nouvelle dépendance NuGet ou npm.

**Hors périmètre**
- Le kiosque de l'écran TV (US-E21-02).
- La mise à jour à distance ou automatique.
- Les Pi 32 bits.
