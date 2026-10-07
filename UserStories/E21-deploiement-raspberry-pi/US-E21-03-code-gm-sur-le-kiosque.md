### US-E21-03 — Code GM affiché sur l'écran TV du kiosque

**Statut :** En cours (reste la vérification sur le Pi branché à une TV)

**En tant que** game master
**je veux** lire le code GM sur la TV branchée au Pi
**afin de** me connecter à la console sans écran ni clavier sur le Pi, ni ordinateur pour m'y connecter en SSH

**Critères d'acceptation**
- Étant donné l'option `GameMaster:ShowCodeOnLocalDisplay` activée (par `install.sh --kiosk`) et l'écran TV du kiosque ouvert sur `http://localhost:<port>/display/`, quand le serveur démarre, alors l'écran TV affiche le code GM en petit dans un coin, hors des zones rognées, sur tous les écrans de la partie, tant que le serveur tourne.
- Étant donné le serveur redémarré, quand l'écran TV du kiosque se reconnecte, alors il affiche le nouveau code.
- Étant donné un écran TV ouvert depuis un autre appareil du réseau (`http://192.168.1.42:5000/display/`), quand il reçoit ses snapshots, alors aucun ne contient le code GM, même option activée.
- Étant donné l'option désactivée (valeur par défaut, comme sur un PC lancé par `scripts/start.ps1`), quand un écran TV se connecte, même depuis le PC hôte, alors il ne reçoit jamais le code.
- Étant donné une requête relayée (proxy Vite en développement, en-tête `X-Forwarded-For`), quand elle arrive d'une adresse de bouclage, alors elle n'est pas considérée comme locale : le code n'est jamais envoyé à travers un proxy.
- Étant donné les tests, quand ils s'exécutent, alors des tests d'intégration du hub vérifient, avec `LeakAssert.NoSecretReceived`, que le code n'est reçu ni par un écran TV distant, ni par un joueur, ni par un écran TV local option désactivée ; et qu'un écran TV local option activée le reçoit.

**Comportement en cas d'erreur**
Défaut : rien côté joueurs. Si l'écran TV du kiosque n'affiche pas le code (kiosque en panne, écran TV ouvert sur un autre appareil), le code n'est lisible nulle part ailleurs, puisqu'il n'est jamais journalisé. Repli documenté : en SSH, `sudo systemctl stop partygame` puis lancement manuel du serveur dans la console, qui affiche la bannière.

**Notes techniques**
- ADR 0006 : exception à la règle « jamais dans une réponse HTTP » de CLAUDE.md, mise à jour en conséquence.
- Le code ne fait pas partie de l'état de jeu ni de la projection `Display` : comme les incidents, il est envoyé à part (`ReceiveGameMasterCode`, ajouté à `IGameClient`) à la seule connexion qui s'annonce `Display` depuis l'adresse de bouclage, sans proxy, l'option activée. Cela évite de toucher aux projections et à leurs tests de non-fuite.
- Local = `HttpContext.Connection.RemoteIpAddress` de bouclage et aucun en-tête `X-Forwarded-For` ni `Forwarded`. Le serveur n'utilise pas `UseForwardedHeaders` ; ne pas l'ajouter.
- `GameMasterCode.RevealForBanner` devient l'un des deux seuls usages autorisés, avec un nom qui le dit (`Reveal`, documenté).
- Texte d'interface (« Code GM ») dans `fr.ts`. Contraste 7:1 sur la TV, mais petite taille : il ne doit pas attirer l'œil.

**Hors périmètre**
- Masquer le code après la première connexion du GM (écarté, décision 4 du README).
- Changer le code sans redémarrer le serveur.
