# Mode pointage

**Type d'activité :** `pinpoint`

Une image s'affiche sur la TV et sur les téléphones. Le GM donne une indication (« Où est le bonhomme de neige ? »), et chaque joueur pose un repère sur l'image, sur son téléphone, à l'endroit décrit. Le plus proche de la cible marque le plus de points ; les autres en marquent d'autant moins que leur repère est loin.

## Règles

- **L'image d'abord, l'indication ensuite.** Le GM affiche l'image, laisse les joueurs l'observer, puis affiche l'indication sur la TV : les réponses s'ouvrent et le compte à rebours démarre. Les téléphones n'affichent jamais l'indication, pour laisser toute la place à l'image.
- **Une image sur les téléphones.** C'est le seul mode qui envoie un média aux téléphones ([ADR 0008](../adr/0008-image-sur-les-telephones.md)). Le son, lui, ne sort toujours que de la TV.
- **Poser son repère.** Un doigt pose et déplace le repère, avec une loupe qui montre ce qu'il cache. Deux doigts agrandissent et déplacent l'image, sans jamais bouger le repère ; « Image entière » revient à la vue de départ. L'agrandissement est possible dès l'observation.
- **Valider.** Le repère se déplace librement jusqu'à « Valider », qui est définitif. À la fin du temps, le dernier repère posé compte, validé ou non. Les réponses se ferment plus tôt si tous les participants ont validé.
- **Participants.** Seuls les joueurs inscrits quand l'indication s'affiche participent à la question. Un joueur arrivé après joue à la question suivante.
- **Distance.** Elle va du repère à la cible, en pourcentage du plus grand côté de l'image : la taille du téléphone n'y change rien. Si la cible a un rayon de tolérance, un repère posé dans le cercle est à distance 0, et ailleurs la distance se compte à partir du bord du cercle.
- **Points.** Ils sont relatifs au joueur le plus proche : `points × max(0, 1 − (distance − meilleure distance) ÷ falloff)`, arrondi à l'entier. Le plus proche marque donc toujours le maximum, même s'il est loin, et un joueur seul à répondre aussi. À égalité de distance, les joueurs marquent autant. La vitesse ne rapporte rien.
- **En équipes.** Chacun répond pour soi et marque ses points comme d'habitude. Le score de l'équipe les additionne ; ceux d'une équipe moins nombreuse que la plus grande y sont multipliés pour compenser ([ADR 0009](../adr/0009-jeu-en-equipes.md)). La meilleure distance reste celle du meilleur joueur, toutes équipes confondues.
- **Révélation.** La TV montre la cible et tous les repères, numérotés par rang, avec la liste des joueurs, du plus proche au plus loin, et leurs points. Chaque téléphone montre la cible, le repère de son joueur, ses points et son total.
- **Passer la question.** Avant la révélation, le GM peut passer la question après confirmation : personne ne marque de point, et la question suivante est annoncée.
- **Image qui ne se charge pas.** Sur la TV, le GM en est averti par un incident et peut passer la question. Un téléphone redemande l'image de lui-même, en affichant « Chargement de l'image… ».

Avec les valeurs par défaut (1 000 points, portée de 25 %), si le plus proche est à 3 % de la cible :

| Distance du repère | Points |
|---|---|
| 3 % | 1 000 |
| 8 % | 800 |
| 13 % | 600 |
| 23 % | 200 |
| 28 % et plus | 0 |

## Phases d'une question

| Phase | TV | Téléphones | Console GM |
|---|---|---|---|
| `Presentation` : question annoncée | « Question n » | « Regarde la TV » | Image, cible et indication, bouton « Afficher l'image » |
| `Observing` : image affichée (`pinpoint.showImage`) | Image, « Observez bien l'image… » | Image, que deux doigts agrandissent | Bouton « Afficher l'indication » |
| `Answering` : réponses ouvertes (`pinpoint.showClue`) | Image, indication, compte à rebours, nombre de repères validés, aucun repère | Image, repère du joueur, compte à rebours, « Valider » | Cible et repères des joueurs en direct |
| `Locked` : réponses fermées | Comme `Answering`, « Temps écoulé » ou « Tous les joueurs ont validé » | Image et repère figé | Bouton « Révéler » |
| `Revealed` : cible révélée (`pinpoint.revealTarget`) | Cible, repères numérotés, liste des rangs et des points | Cible, repère du joueur, ses points, son total | « Question suivante », ou « Terminer la manche » après la dernière |

Les intentions du GM nomment la question : `pinpoint.showImage`, `pinpoint.showClue`, `pinpoint.revealTarget`, `pinpoint.nextQuestion` et `pinpoint.skipQuestion`. Envoyées deux fois, ou par deux consoles, elles ne font avancer la partie qu'une fois.

Un joueur envoie `pinpoint.placeMarker` : la question, la position du repère en pourcentage de la largeur et de la hauteur de l'image, et s'il le valide. L'intention est refusée hors de `Answering`, après l'échéance (selon l'heure de réception), après une validation, d'un joueur qui ne participe pas, ou si la position est hors de l'image.

Avant la révélation, la cible et les repères ne figurent que dans la projection du GM, et l'indication n'est envoyée à la TV qu'au moment de s'afficher. Les téléphones ne reçoivent jamais ni l'indication, ni les repères des autres joueurs.

## Format du descripteur

Une manche de pointage est une activité de `rounds` dont le `type` vaut `pinpoint`. Le schéma `schemas/pack.schema.json` décrit chaque propriété dans VS Code et vérifie les bornes pendant la saisie.

### Manche

| Propriété | Obligatoire | Description |
|---|---|---|
| `type` | Oui | `"pinpoint"`. |
| `title` | Oui | Titre de la manche, de 1 à 60 caractères, affiché à tous. |
| `answerSeconds` | Non | Durée de réponse par défaut des questions, de 5 à 120 secondes. 30 si absente. |
| `points` | Non | Points du joueur le plus proche, de 0 à 10 000. 1 000 si absent. |
| `falloff` | Non | Portée : écart avec le plus proche à partir duquel on ne marque plus rien, en pourcentage du plus grand côté de l'image, de 1 à 100. 25 si absente. Plus elle est petite, plus la manche est sévère. |
| `questions` | Oui | Questions de la manche, de 1 à 50, posées dans cet ordre. |

### Question

| Propriété | Obligatoire | Description |
|---|---|---|
| `text` | Oui | Indication, de 1 à 200 caractères, affichée sur la TV seulement. |
| `image` | Oui | Chemin d'une image du pack, relatif au dossier du pack, avec `/` pour séparateur : `.jpg`, `.jpeg`, `.png`, `.webp` ou `.gif`. La casse doit être exactement celle du fichier. |
| `target` | Oui | Endroit à trouver, voir ci-dessous. |
| `answerSeconds` | Non | Durée de réponse de cette question, de 5 à 120 secondes. Remplace celle de la manche. |

Pour poser plusieurs questions sur une même image, répétez son chemin dans chacune.

Chaque téléphone télécharge l'image par le Wi-Fi au moment où elle s'affiche : préférez une image de **moins de 1 Mo**, d'environ 1920 pixels de large, pour qu'elle apparaisse chez tous en même temps. Le serveur ne l'impose pas.

### Cible

| Propriété | Obligatoire | Description |
|---|---|---|
| `x` | Oui | Position horizontale, en pourcentage de la largeur de l'image, de 0 (bord gauche) à 100 (bord droit). Décimales permises. |
| `y` | Oui | Position verticale, en pourcentage de la hauteur de l'image, de 0 (bord haut) à 100 (bord bas). Décimales permises. |
| `radius` | Non | Rayon de tolérance, en pourcentage du plus grand côté de l'image, de 0 à 50. 0 si absent. À régler sur la taille de ce qu'il faut trouver. |

La page [tools/pointage.html](../../tools/pointage.html) relève la cible d'un clic : ouvrez-la d'un double-clic, choisissez l'image, cliquez sur l'endroit, réglez le rayon, puis copiez le résultat dans la question. Elle fonctionne sans serveur ni connexion, et l'image ne quitte pas l'ordinateur. Elle suppose l'image dans le dossier `images/` du pack : corrigez le chemin si ce n'est pas le cas.

### Vérifications au chargement

La structure, les bornes et l'existence des images sont vérifiées comme pour tout pack. Le serveur lit aussi les dimensions de chaque image, dont il a besoin pour mesurer les distances : un fichier dont il ne peut pas les lire est refusé (`PackImageUnreadable`). Ouvrez alors l'image dans un éditeur et enregistrez-la à nouveau.

Un problème rend le pack invalide, et le GM le voit avant le lancement avec le chemin concerné dans le descripteur.

### Exemple complet

Le pack [sample-packs/pinpoint-exemple](../../sample-packs/pinpoint-exemple/pack.json) suit le même modèle, avec trois questions.

```json
{
  "$schema": "../../schemas/pack.schema.json",
  "formatVersion": 1,
  "title": "Soirée pointage",
  "rounds": [
    {
      "type": "pinpoint",
      "title": "Où est-ce ?",
      "answerSeconds": 30,
      "points": 1000,
      "falloff": 25,
      "questions": [
        {
          "text": "Où est le bonhomme de neige ?",
          "image": "images/village.png",
          "target": { "x": 27.5, "y": 86, "radius": 4 }
        },
        {
          "text": "Où est le centre exact de cette image ?",
          "image": "images/village.png",
          "target": { "x": 50, "y": 50 },
          "answerSeconds": 15
        }
      ]
    }
  ]
}
```
