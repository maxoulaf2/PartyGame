# Mode top

**Type d'activité :** `top`

Chaque question est un classement caché : un thème (« Les planètes, de la plus grande à la plus petite ») et ses réponses dans l'ordre. Les joueurs buzzent pour proposer une réponse à voix haute. Si elle figure dans le classement, le GM la dévoile et le joueur marque ses points. Sinon, le joueur est bloqué quelques secondes. La question se joue jusqu'à ce que tout le classement soit trouvé, ou que le GM révèle le reste.

## Règles

- **Question affichée à l'ouverture du buzzer.** Le GM pose la question : la TV affiche le thème, son image s'il y en a une, et une case numérotée par réponse, vide (« ??? »), sans longueur ni initiale. Le buzzer s'ouvre sur tous les téléphones. Seule la console GM voit les réponses avant leur révélation.
- **Départage à l'horodatage.** Comme pour les questions buzzer : le premier doigt posé sur l'écran gagne, d'après l'heure serveur de l'appui, après une fenêtre d'arbitrage (250 ms par défaut, `Buzzer:ArbitrationMilliseconds`), et les autres joueurs qui ont buzzé pendant la fenêtre forment une [file d'attente](buzzer.md).
- **Réponse orale, jugée par le GM.** Le joueur qui a la main répond à voix haute. Le GM touche la ligne du classement qui correspond, ou « Pas dans la liste ».
- **Bonne réponse.** Elle se dévoile sur la TV avec ses points et le pseudo du joueur, qui marque aussitôt `points + arrondi(rankBonus × (X − r) / (X − 1))`, r étant son rang et X le nombre de réponses : la n° 1 rapporte tout le bonus, la dernière aucun. Le suivant de la file prend la main ; une fois la file vide, le buzzer se rouvre à tous.
- **Mauvaise réponse.** Le joueur ne perd aucun point, mais il ne peut plus buzzer pendant `penaltySeconds` secondes. Le suivant de la file prend la main ; une fois la file vide, le buzzer se rouvre aussitôt aux autres. Une réponse déjà dévoilée compte comme une mauvaise réponse : le GM touche « Pas dans la liste ».
- **En équipes.** Une réponse absente du classement bloque toute l'équipe pendant la même durée et retire ses autres joueurs de la file. Aucun multiplicateur d'effectif ici ([ADR 0009](../adr/0009-jeu-en-equipes.md)).
- **Révélation du reste.** À tout moment une fois la question posée, le GM peut révéler les réponses que personne n'a trouvées : elles s'affichent grisées, sans points ni pseudo.
- **Passer la question.** Avant la révélation, le GM peut passer la question après confirmation : les points déjà gagnés restent acquis, les réponses cachées le restent, et la question suivante est annoncée.
- **Téléphones.** Ils n'affichent que le buzzer : ni question, ni réponses, ni points. Un joueur bloqué voit le compte à rebours de son blocage, calculé à partir de son échéance en heure serveur. Les téléphones n'affichent aucun média.
- **Son.** La TV joue le jingle de révélation (`sounds.reveal` du pack, ou celui embarqué) à chaque réponse dévoilée, et à la révélation du reste.
- **Plusieurs images.** Une question peut avoir plusieurs images (`images`). La TV en montre une à la fois : la première avec la question, puis celle que le GM choisit avec « Image précédente » et « Image suivante » (`top.showImage`), y compris après la révélation. Changer d'image n'a aucun effet sur le reste de la partie : buzzer, réponses, points. La console montre en miniature l'image en cours et la suivante ; la TV, elle, ne reçoit l'adresse d'une image qu'au moment de l'afficher, pour que personne ne la voie à l'avance.
- **Image en plein écran.** Dès que la TV montre l'image d'une question, le GM peut l'agrandir avec « Plein écran sur la TV », puis revenir à la question avec « Réduire l'image » (`top.showImage`, champ `fullScreen`). L'image est entière, sur fond noir, et le nom du joueur qui a la main reste visible en bas à droite. Changer d'image garde le plein écran, et rien d'autre ne change dans la partie. Un buzz ou une mauvaise réponse le laissent en place ; il se réduit de lui-même dès qu'une réponse du classement est dévoilée, et à la question suivante. Le GM peut le remettre ensuite, y compris après la révélation.

## Phases d'une question

| Phase | TV | Téléphones | Console GM |
|---|---|---|---|
| `Ready` : question annoncée | Les cases vides du classement, et « Question n » | Buzzer fermé | Texte, classement complet, bouton « Poser la question » |
| `Open` : buzzer ouvert (`top.askQuestion`) | Question, image et classement, les réponses trouvées dévoilées | Buzzer ouvert, ou bloqué avec son compte à rebours | « Buzzer ouvert : en attente d'un buzz », « Révéler le reste », « Passer la question » |
| `Answering` : un gagnant a la main | Comme `Open`, « Pseudo a la main » et la file éventuelle | « À toi de répondre ! » pour le gagnant, « Tu es ne » pour un joueur de la file, le pseudo du gagnant pour les autres | « Pseudo a la main », la file éventuelle, une ligne à toucher par réponse cachée, « Pas dans la liste », « Révéler le reste », « Passer la question » |
| `Revealed` : tout le classement est dévoilé | Classement complet | Buzzer fermé | « Question suivante », ou « Terminer la manche » après la dernière |

La fenêtre d'arbitrage reste invisible : les projections montrent `Open` tant que le gagnant n'est pas désigné, et aucune ne contient les horodatages des buzz. Un buzz (`top.buzz`) nomme la question et l'ouverture du buzzer : renvoyé après une reconnexion, il ne compte jamais pour une ouverture suivante. Un buzz reçu avant la fin du blocage de son joueur est refusé. Un joueur arrivé pendant la question peut buzzer.

Les intentions du GM nomment la question : `top.askQuestion`, `top.revealAnswers`, `top.nextQuestion` et `top.skipQuestion`. Le jugement, `top.judge`, nomme en plus l'ouverture du buzzer qu'il juge et le rang de la réponse (absent pour « Pas dans la liste ») : envoyé deux fois, ou par deux consoles, il est rejeté une fois le buzzer rouvert ou la main passée au suivant de la file. Il n'y a pas d'annulation : une ligne touchée par erreur reste dévoilée.

L'échéance d'un blocage est enregistrée en heure serveur : une pause ou un redémarrage ne la décale pas.

## Format du descripteur

Une manche de tops est une activité de `rounds` dont le `type` vaut `top`. Le schéma `schemas/pack.schema.json` décrit chaque propriété dans VS Code et vérifie les bornes pendant la saisie.

### Manche

| Propriété | Obligatoire | Description |
|---|---|---|
| `type` | Oui | `"top"`. |
| `title` | Oui | Titre de la manche, de 1 à 60 caractères, affiché à tous. |
| `points` | Non | Points de toute réponse trouvée, quel que soit son rang, de 0 à 10 000. 200 si absent. |
| `rankBonus` | Non | Bonus de la réponse n° 1, ajouté aux points et décroissant jusqu'à 0 pour la dernière, de 0 à 10 000. 300 si absent ; 0 donne le même nombre de points à chaque réponse. |
| `penaltySeconds` | Non | Durée du blocage après une mauvaise réponse, de 0 à 60 secondes. 10 si absente. |
| `questions` | Oui | Questions de la manche, de 1 à 50, posées dans cet ordre. |

Avec les valeurs par défaut, une question de 4 réponses rapporte 500, 400, 300 et 200 points.

### Question

| Propriété | Obligatoire | Description |
|---|---|---|
| `text` | Oui | Texte de la question ou thème du top, de 1 à 200 caractères. |
| `answers` | Oui | Réponses, de la n° 1 à la dernière du classement : de 2 à 10, chacune de 1 à 60 caractères. |
| `image` | Non | Chemin d'une image du pack, relatif au dossier du pack, avec `/` pour séparateur : `.jpg`, `.jpeg`, `.png`, `.webp` ou `.gif`. La casse doit être exactement celle du fichier. |
| `images` | Non | Plusieurs images à la place de `image`, 10 au plus, affichées une à la fois : la première avec la question, puis celle que choisit le GM. Mêmes règles de chemin que `image`. Donner `image` et `images` à la fois est refusé. |

### Vérifications au chargement

La structure, les bornes et l'existence des images sont vérifiées comme pour tout pack. Le mode vérifie en plus, pour chaque question :

- que chaque réponse fait de 1 à 60 caractères ;
- qu'aucune réponse n'en répète une autre une fois la casse, les accents, la ponctuation et l'article initial ignorés (« L'Inde » et « inde »).

Un problème rend le pack invalide, et le GM le voit avant le lancement avec le chemin concerné dans le descripteur.

### Exemple complet

Le pack [sample-packs/top-exemple](../../sample-packs/top-exemple/pack.json) suit le même modèle, avec cinq questions.

```json
{
  "$schema": "../../schemas/pack.schema.json",
  "formatVersion": 1,
  "title": "Soirée top",
  "rounds": [
    {
      "type": "top",
      "title": "Le grand classement",
      "points": 200,
      "rankBonus": 300,
      "penaltySeconds": 8,
      "questions": [
        { "text": "Les océans, du plus grand au plus petit", "answers": ["Pacifique", "Atlantique", "Indien", "Austral", "Arctique"] },
        { "text": "Les pays les plus peuplés du monde", "answers": ["Inde", "Chine", "États-Unis", "Indonésie", "Pakistan"] }
      ]
    }
  ]
}
```
