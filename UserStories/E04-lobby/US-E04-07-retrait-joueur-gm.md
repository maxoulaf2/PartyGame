### US-E04-07 — Retrait d'un joueur par le GM, dans le lobby

**Statut :** Terminée

**En tant que** game master
**je veux** retirer un joueur de la liste tant que la partie n'est pas lancée
**afin de** nettoyer une inscription en double, un pseudo de test ou un invité parti avant de lancer

**Critères d'acceptation**
- Étant donné le GM authentifié dans le lobby, quand il choisit « Retirer » sur un joueur puis confirme, alors le joueur disparaît de la liste du GM et de la TV.
- Étant donné un joueur retiré dont le téléphone est connecté, alors son téléphone revient au formulaire d'inscription, pseudo prérempli, et peut rejoindre de nouveau comme un nouveau joueur, sur la même connexion.
- Étant donné un joueur retiré, quand un téléphone présente son ancien jeton ou son ancien code de reconnexion, alors il est refusé comme inconnu.
- Étant donné une partie lancée ou terminée, quand le GM demande un retrait, alors il est rejeté (`GameAlreadyStarted`, même instance d'état) ; la console ne propose le bouton que dans le lobby.
- Étant donné un `PlayerId` inconnu, une connexion non authentifiée comme GM ou un message malformé, alors rien ne change (log `Debug`, ou `Warning` pour le message malformé).

**Comportement en cas d'erreur**
GM : une demande perdue avec la connexion affiche « Le retrait n'a pas pu être demandé : réessayez. ». Joueur retiré : il voit le formulaire d'inscription, sans message. Public : rien.

**Notes techniques**
- Réalisation : contrat `RemovePlayerRequest(playerId)`, sans réponse (les snapshots montrent la liste), et message serveur `IGameClient.ReceivePlayerRemoved()`, envoyé au groupe du joueur. Intention moteur `RemovePlayer`, traitée par `Players/Removal` : retire le joueur, son jeton et son code de reconnexion, dans le lobby seulement.
- Réalisation : le hub expose `RemovePlayer`, marqué `[GameMasterOnly]`. Une fois le retrait accepté, il oublie les connexions du joueur (`PlayerConnections.Forget`) et sa qualité réseau, journalise en `Information` et prévient le téléphone. Une connexion dont le joueur a été retiré redevient anonyme : `JoinGame` et `ResumeSession` l'acceptent de nouveau.
- Réalisation : côté client, `PlayerSession` traite `ReceivePlayerRemoved` comme un jeton inconnu (`SessionUnknown`) ; `GameMasterSession.removePlayer` envoie l'intention ; `gm/GameConsole.svelte` affiche « Retirer » dans le lobby et demande confirmation par `ConfirmDialog`.
- Réalisation : tests du moteur (`RemovalTests`), d'intégration du hub (`RemovePlayerTests`) et Vitest (`playerSession.test.ts`, `gameMasterSession.test.ts`).

**Hors périmètre**
- Retrait en cours de partie (décision 4 du README).
- Bannissement : un joueur retiré peut rejoindre de nouveau.
