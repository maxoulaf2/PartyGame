### US-E20-04 — Sons de jeu

**Statut :** Terminée

**En tant que** public
**je veux** entendre le chrono tourner, la fin des réponses, les buzz, les verdicts du GM et l'arrivée des joueurs
**afin de** suivre le jeu à l'oreille, sans avoir les yeux rivés sur la TV

**Critères d'acceptation**
- Étant donné une question de quiz ou une question ouverte en phase `Answering`, quand son compte à rebours tourne, alors la TV joue un tic-tac discret en boucle (volume 0,35), jusqu'à 3 s de l'échéance ; elle joue alors le décompte final (`finalCountdown`, 3 s), calé sur l'heure serveur. Une page ouverte à moins de 3 s de l'échéance ne joue pas le décompte.
- Étant donné une question qui passe en `Locked`, quand tous les participants ont répondu, alors la TV joue `allAnswered` ; quand le compte à rebours est écoulé, elle joue `timeUp`.
- Étant donné une question buzzer, un top ou un blind test, quand un gagnant est désigné (après la fenêtre d'arbitrage), alors la TV joue `buzz`.
- Étant donné un joueur qui a la main, quand le GM le juge, alors la TV joue `correct` s'il a trouvé quelque chose (réponse, case du top, titre ou artiste), `wrong` sinon, y compris quand le GM révèle la réponse pendant qu'il a la main. Ce son remplace le jingle `reveal` d'une révélation qui suit le jugement : jamais deux sons pour un même changement.
- Étant donné le lobby, quand un nouveau joueur s'inscrit, alors la TV joue `playerJoined` par-dessus la musique d'attente ; une reconnexion ne fait aucun son.
- Étant donné l'ouverture ou le rechargement de la TV, quand elle reçoit son premier snapshot, alors elle ne joue aucun de ces sons.
- Étant donné un extrait de blind test, quand `buzz`, `correct` ou `wrong` joue, alors il peut chevaucher la reprise de l'extrait ; les jingles et les boucles restent coupés pendant un extrait.
- Étant donné la pause, ou la case « Sons » décochée dans la console GM, alors la TV ne joue aucun de ces sons ; à la reprise, tic-tac et décompte se recalculent d'après la nouvelle échéance.
- Étant donné un pack dont la section `sounds` définit l'un de ces sons (`tick`, `finalCountdown`, `timeUp`, `allAnswered`, `buzz`, `correct`, `wrong`, `playerJoined`), quand la TV le joue, alors elle utilise le MP3 du pack, vérifié au chargement comme les autres sons.
- Étant donné les téléphones et la console GM, alors ils restent silencieux ; l'aperçu d'un pack ne joue aucun de ces sons.

**Comportement en cas d'erreur**
Comme US-E20-02 : un son illisible est remonté au serveur et journalisé en `Warning`, la TV continue sans lui.

**Notes techniques**
- Contenu : huit `MediaPath` `[AudioFile]` de plus dans `PackSounds`, autant d'URL dans `DisplaySounds`. Schéma régénéré, guide des packs à jour.
- Client : `display/ambientSound.ts`. `SoundCues` choisit l'effet d'un snapshot d'après le précédent (événements) et l'écran (jingles), un seul à la fois, le jugement d'abord. `AmbientSound` joue sur deux `<audio>` : `data-audio="loop"` (musique du lobby, tic-tac) et `data-audio="effect"` (jingles et effets, le dernier interrompt le précédent). Le décompte final est programmé par un minuteur, recalculé à chaque snapshot.
- Sons embarqués synthétisés par `scripts/sounds/generate.mjs` (Node.js, sans dépendance), WAV PCM 16 bits mono 22 050 Hz, CC0, décrits dans `client/src/assets/sounds/LICENSES.md`.
- La case de la console GM devient « Sons » ; l'intention reste `SetAmbientSound`.

**Hors périmètre**
- Un blip par réponse reçue, un son par proposition affichée au quiz, un roulement pour le classement entre deux manches.
- Un réglage de volume.
