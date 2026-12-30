# Mode questions buzzer

**Type d'activité :** `buzzer`
**Épopée :** [E13](../../UserStories/E13-buzzer/README.md)

Le game master pose une question, qui s'affiche sur l'écran TV pendant que le buzzer s'ouvre sur les téléphones. Le premier joueur qui buzze répond à voix haute, et le GM juge sa réponse depuis sa console. La question se joue jusqu'à ce que quelqu'un trouve, ou que le GM révèle la réponse.

## Règles

- **Question affichée à l'ouverture du buzzer, ou plus tard.** Le GM pose la question : la TV l'affiche, avec son image s'il y en a une, et le buzzer s'ouvre sur tous les téléphones. Le GM peut aussi ouvrir le buzzer sans afficher la question, pour la lire à voix haute pendant que les joueurs peuvent déjà buzzer, puis l'afficher quand il le souhaite (au plus tard, la révélation l'affiche). La réponse attendue n'apparaît que sur la console GM, jusqu'à la révélation.
- **Départage à l'horodatage.** Le gagnant est celui dont le doigt a touché l'écran en premier, d'après l'heure serveur de l'appui, et non d'après l'arrivée de son message. Le serveur attend une fenêtre d'arbitrage après le premier buzz reçu (250 ms par défaut, `Buzzer:ArbitrationMilliseconds`).
- **File d'attente.** Les autres joueurs qui ont buzzé pendant la fenêtre d'arbitrage passent après le gagnant, dans l'ordre de leur appui. Après une mauvaise réponse, le suivant de la file prend la main sans que le buzzer se rouvre ; un joueur déconnecté quand vient son tour est sauté, sans être bloqué. La TV et la console GM affichent la file (« Ensuite : Zoé, puis Max »), et le téléphone d'un joueur de la file son rang (« Tu es 2e »).
- **Réponse orale, jugée par le GM.** Le joueur qui a la main répond à voix haute. Le téléphone ne sert qu'à buzzer.
- **Mauvaise réponse.** Le joueur est bloqué pour la question, sans perdre de points. Le suivant de la file prend la main ; une fois la file vide, le buzzer se rouvre aussitôt aux autres. Quand tous les joueurs connectés sont bloqués, le buzzer reste fermé et le GM ne peut plus que révéler la réponse.
- **En équipes.** Une mauvaise réponse bloque toute l'équipe pour la question et retire ses autres joueurs de la file ; leurs téléphones affichent « Ton équipe ne peut plus buzzer sur cette question ». Un joueur que le GM change d'équipe suit aussitôt les règles de la nouvelle. La TV écrit l'équipe à côté du pseudo de celui qui a la main et de ceux de la file. Aucun multiplicateur d'effectif ici ([ADR 0009](../adr/0009-jeu-en-equipes.md)).
- **Bonne réponse.** Elle rapporte les points de la manche (`points`, 1 000 par défaut) et révèle aussitôt la réponse.
- **Révélation sans points.** À tout moment une fois la question posée, le GM peut révéler la réponse : personne ne marque.
- **Images.** Une question peut avoir une image, affichée sur l'écran TV avec la question. Les téléphones n'affichent aucun média.
- **Plusieurs images.** Une question peut avoir plusieurs images (`images`). La TV en montre une à la fois : la première avec la question, puis celle que le GM choisit avec « Image précédente » et « Image suivante » (`buzzer.showImage`), y compris après la révélation. Changer d'image n'a aucun effet sur le reste de la partie : buzzer, réponses, points. La console montre en miniature l'image en cours et la suivante ; la TV, elle, ne reçoit l'adresse d'une image qu'au moment de l'afficher, pour que personne ne la voie à l'avance.
- **Image en plein écran.** Dès que la TV montre l'image d'une question, le GM peut l'agrandir avec « Plein écran sur la TV », puis revenir à la question avec « Réduire l'image » (`buzzer.showImage`, champ `fullScreen`). L'image est entière, sur fond noir, et le nom du joueur qui a la main reste visible en bas à droite. Changer d'image garde le plein écran, et rien d'autre ne change dans la partie. Un buzz ou une mauvaise réponse le laissent en place ; il se réduit de lui-même à la révélation et à la question suivante. Le GM peut le remettre après la révélation.

## Phases d'une question

| Phase | TV | Téléphones | Console GM |
|---|---|---|---|
| `Ready` : question annoncée | « Question n » | Buzzer fermé | Texte, réponse attendue, boutons « Poser la question » et « Ouvrir le buzzer sans afficher » |
| `Open` : buzzer ouvert (`buzzer.askQuestion`) | Question et image, ou « Question n » et « Buzzers ouverts : écoutez bien ! » tant qu'elle est masquée | Buzzer ouvert | « Buzzer ouvert : en attente d'un buzz » |
| `Arbitrating` : fenêtre d'arbitrage en cours | Comme `Open` | Comme `Open` ; « Buzz envoyé… » pour qui a buzzé | Comme `Open` |
| `Answering` : un gagnant a la main | Question, « Pseudo a la main » et la file éventuelle | « À toi de répondre ! » pour le gagnant, « Tu es ne » pour un joueur de la file, le pseudo du gagnant pour les autres | « Pseudo a la main », la file éventuelle, « Bonne réponse », « Mauvaise réponse », « Révéler la réponse » |
| `Closed` : tous les joueurs connectés sont bloqués | Question | Buzzer bloqué | « Tous les joueurs sont bloqués », « Révéler la réponse » |
| `Revealed` : réponse révélée | Question, réponse et « Pseudo a trouvé ! » (ou « Personne n'a trouvé ») | Points gagnés sur la question et total | « Question suivante », ou « Terminer la manche » après la dernière |

La fenêtre d'arbitrage reste invisible : les projections montrent `Open` tant que le gagnant n'est pas désigné, et aucune ne contient les horodatages des buzz. Un buzz (`buzzer.buzz`) nomme la question et l'ouverture du buzzer : renvoyé après une reconnexion, il ne compte jamais pour une ouverture suivante. Un joueur arrivé pendant la question peut buzzer.

Tant que la question est masquée, la TV n'en reçoit ni le texte ni l'image, quelle que soit la phase, et la console GM propose « Afficher la question » (`buzzer.showQuestion`), refusé une fois la question affichée.

Les intentions du GM nomment la question : `buzzer.askQuestion` (dont `showQuestion` dit si la TV affiche la question dès l'ouverture), `buzzer.showQuestion`, `buzzer.revealAnswer` et `buzzer.nextQuestion`. Le jugement, `buzzer.judge`, nomme en plus l'ouverture du buzzer qu'il juge : envoyé deux fois, ou par deux consoles, il est rejeté une fois le buzzer rouvert ou la main passée au suivant de la file (chaque passage change l'ouverture), si bien qu'un joueur ne gagne jamais deux fois et qu'un refus ne bloque jamais le gagnant suivant. Après la dernière question, `buzzer.nextQuestion` termine la manche et le classement intermédiaire s'affiche.

## Format du descripteur

Une manche de questions buzzer est une activité de `rounds` dont le `type` vaut `buzzer`. Le schéma `schemas/pack.schema.json` décrit chaque propriété dans VS Code et vérifie les bornes pendant la saisie.

### Manche

| Propriété | Obligatoire | Description |
|---|---|---|
| `type` | Oui | `"buzzer"`. |
| `title` | Oui | Titre de la manche, de 1 à 60 caractères, affiché à tous. |
| `points` | Non | Points d'une bonne réponse, de 0 à 10 000. 1 000 si absent. |
| `questions` | Oui | Questions de la manche, de 1 à 50, posées dans cet ordre. |

### Question

| Propriété | Obligatoire | Description |
|---|---|---|
| `text` | Oui | Texte de la question, de 1 à 200 caractères. |
| `answer` | Oui | Réponse attendue, de 1 à 100 caractères : affichée au GM, qui juge les réponses données à voix haute, puis à tous à la révélation. |
| `image` | Non | Chemin d'une image du pack, relatif au dossier du pack, avec `/` pour séparateur : `.jpg`, `.jpeg`, `.png`, `.webp` ou `.gif`. La casse doit être exactement celle du fichier. |
| `images` | Non | Plusieurs images à la place de `image`, 10 au plus, affichées une à la fois : la première avec la question, puis celle que choisit le GM. Mêmes règles de chemin que `image`. Donner `image` et `images` à la fois est refusé. |

### Vérifications au chargement

La structure, les bornes et l'existence des images sont vérifiées comme pour tout pack. Le mode n'ajoute aucune vérification : chaque question est indépendante, et le GM juge les réponses à l'oral. Un problème rend le pack invalide, et le GM le voit avant le lancement avec le chemin concerné dans le descripteur.

### Exemple complet

Le pack [sample-packs/buzzer-exemple](../../sample-packs/buzzer-exemple/pack.json) suit le même modèle, avec dix questions, dont la dernière montre trois images : un détail, puis des plans de plus en plus larges.

```json
{
  "$schema": "../../schemas/pack.schema.json",
  "formatVersion": 1,
  "title": "Soirée buzzer",
  "rounds": [
    {
      "type": "buzzer",
      "title": "Le plus rapide",
      "points": 500,
      "questions": [
        { "text": "Qui a peint La Joconde ?", "answer": "Léonard de Vinci" },
        { "text": "De quel pays est ce drapeau ?", "answer": "L'Italie", "image": "images/drapeau.png" }
      ]
    }
  ]
}
```
