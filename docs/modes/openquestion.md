# Mode question ouverte

**Type d'activité :** `openquestion`
**Épopée :** [E16](../../UserStories/E16-mode-question-ouverte/README.md)

Le game master affiche une question sur l'écran TV. Chaque joueur tape sa réponse sur son téléphone avant la fin d'un compte à rebours. Le serveur pré-classe les réponses, le GM valide le lot d'un coup d'œil, puis la TV révèle la bonne réponse avec tout ce que les joueurs ont proposé.

## Règles

- **Compte à rebours et réponse définitive.** Chaque question a une durée de réponse (`answerSeconds`). Un joueur n'envoie qu'une réponse, qu'il ne peut plus corriger.
- **Comparaison tolérante.** Avant d'être comparée à la réponse attendue et à ses variantes, une réponse est normalisée : minuscules, sans accents, ponctuation et symboles remplacés par des espaces, espaces superflus retirés, et article initial ôté (le, la, les, l', un, une, des, the). « L'Italie ! » et « italie » sont donc la même réponse. Les fautes de frappe sont tolérées selon la longueur de la réponse attendue normalisée (distance de Levenshtein à la réponse attendue ou à la variante la plus proche) : aucune jusqu'à 3 caractères, 1 de 4 à 7, 2 au-delà. Une question numérique n'a aucune tolérance. Une réponse tolérée n'est qu'une suggestion « À vérifier » : c'est le GM qui tranche.
- **Points.** Une réponse acceptée par le GM rapporte les points de la manche (`points`), plus un bonus de rapidité facultatif (`speedBonus`) en proportion du temps restant à la réception de la réponse, arrondi à l'entier. Une réponse refusée ou absente rapporte 0. Les points sont attribués à la révélation, jamais avant.
- **En équipes.** Chacun répond pour soi et marque ses points comme d'habitude. Le score de l'équipe les additionne ; ceux d'une équipe moins nombreuse que la plus grande y sont multipliés pour compenser ([ADR 0009](../adr/0009-jeu-en-equipes.md)).
- **Plusieurs images.** Une question peut avoir plusieurs images (`images`). La TV en montre une à la fois : la première avec la question, puis celle que le GM choisit avec « Image précédente » et « Image suivante » (`openquestion.showImage`), jusqu'à la révélation, qui retire l'image. Changer d'image n'a aucun effet sur le reste de la partie : compte à rebours, réponses, points. La console montre en miniature l'image en cours et la suivante ; la TV, elle, ne reçoit l'adresse d'une image qu'au moment de l'afficher, pour que personne ne la voie à l'avance.
- **Image en plein écran.** Dès que la TV montre l'image d'une question, le GM peut l'agrandir avec « Plein écran sur la TV », puis revenir à la question avec « Réduire l'image » (`openquestion.showImage`, champ `fullScreen`). L'image est entière, sur fond noir, et le compte à rebours, puis « Temps écoulé » ou « Tous les joueurs ont répondu », reste visible en bas à droite. Changer d'image garde le plein écran, et rien d'autre ne change dans la partie. Il se réduit de lui-même à la révélation et à la question suivante.

## Phases d'une question

| Phase | Ce qui se passe | Passage à la suivante |
|---|---|---|
| `Presentation` | La TV montre le titre de la manche, le numéro de la question (« Question 3/5 ») et, en grand, « Question 3 ». La console GM affiche le texte de la question, avec la mention « Pas encore affichée sur la TV », sa réponse attendue et ses variantes. Les téléphones montrent déjà le champ de saisie, actif et sans compte à rebours : un joueur qui a reconnu la question pendant sa lecture peut répondre tout de suite (sa réponse compte comme reçue avec tout le temps restant). La TV ne compte pas encore ces réponses. | Le GM lit la question puis appuie sur « Afficher la question ». Si tous les joueurs inscrits ont déjà répondu, la question passe directement à `Locked`. |
| `Answering` | La TV affiche le texte et l'image de la question. Les joueurs inscrits à cet instant participent, en gardant une réponse déjà envoyée pendant la présentation. Leur champ de saisie utilise le clavier demandé par la question (texte ou chiffres), sans correction automatique ni majuscule forcée, limité à `maxLength` caractères. Le compte à rebours tourne sur la TV, les téléphones et la console GM. Un joueur envoie sa réponse avec « Envoyer » ou la touche Entrée : elle s'affiche aussitôt « en attente », puis « Réponse enregistrée », et ne peut plus être modifiée. La TV ne montre pas ce que les joueurs répondent : le nombre de réponses (« Réponses : 7 / 9 ») et, sous la question, un cartouche par participant avec son pseudo, en pointillés tant qu'il n'a pas répondu, puis changé en sticker crème incliné, avec une coche et le temps mis à répondre depuis l'affichage de la question (« 4,3 s », « 0,0 s » pour une réponse envoyée pendant la présentation). Les cartouches restent jusqu'à la révélation, la console GM chaque réponse au fil de l'eau, et un téléphone seulement celle de son joueur. Un joueur arrivé après l'ouverture jouera à la question suivante. Le texte tapé et pas encore envoyé survit à une mise en veille ou à un rechargement ; une réponse envoyée pendant une coupure reste « en attente » et est renvoyée au retour de la connexion, et elle ne compte que si les réponses sont encore ouvertes. | Réponse du dernier participant, ou fin du compte à rebours. Une seconde réponse, une réponse vide une fois normalisée, plus longue que `maxLength` (le serveur ne la tronque jamais) ou reçue après l'échéance est refusée. |
| `Locked` | Plus aucune réponse n'est acceptée. La TV affiche « Tous les joueurs ont répondu » ou « Temps écoulé », puis « Le game master vérifie les réponses ». Un téléphone dont le joueur a répondu garde sa réponse et « Réponse enregistrée », les autres affichent « Temps écoulé ». La console GM regroupe les réponses identiques une fois normalisées (une ligne par groupe, avec le texte le plus souvent saisi et les pseudos de ses auteurs) et les pré-classe : « Acceptée » (égale à la réponse attendue ou à une variante), « À vérifier » (proche, voir la tolérance ci-dessous) ou « Refusée ». Les groupes s'affichent dans cet ordre, les acceptés cochés. Le GM coche ou décoche ce qu'il veut, puis appuie sur « Valider ». | « Valider » envoie le jugement de tout le lot en une fois. Sans aucune réponse reçue, la question passe directement à `Judged`. |
| `Judged` | La console GM montre le verdict de chaque groupe (« Bonne réponse » ou « Mauvaise réponse »). La TV et les téléphones ne voient ni verdict, ni catégorie, ni réponse : rien ne change pour eux. Un second jugement (double appui, seconde console) est rejeté : le premier l'emporte. | Le GM appuie sur « Révéler ». |
| `Revealed` | Les points de la question sont attribués. La TV affiche la bonne réponse, puis toutes les réponses reçues sur une grille de quatre colonnes : les bonnes d'abord, puis les mauvaises, chacune marquée d'une icône (coche ou croix) et suivie des pseudos de ses auteurs, puis les participants sans réponse. L'image de la question laisse sa place aux réponses. Chaque téléphone montre son verdict (« Bonne réponse ! », « Raté » ou « Pas de réponse »), la bonne réponse, les points gagnés et le nouveau total, mais jamais la réponse d'un autre joueur. La console GM montre les points de chacun à côté de son pseudo. Une seconde révélation est rejetée : les points ne sont comptés qu'une fois. | « Question suivante », ou « Terminer la manche » après la dernière question. |

Le GM peut passer la question dans chaque phase avant la révélation, après confirmation : les réponses reçues sont ignorées et personne ne marque de point, le compte à rebours s'arrête, et la question suivante est présentée, ou la manche se termine si c'était la dernière.

Après un redémarrage du serveur, une partie reprise retrouve la question dans sa phase, avec les réponses déjà reçues ; un compte à rebours en cours repart avec le temps qui lui restait.

## Format du descripteur

Une manche de questions ouvertes est une activité de `rounds` dont le `type` vaut `openquestion`. Le schéma `schemas/pack.schema.json` décrit chaque propriété dans VS Code et vérifie les bornes pendant la saisie.

### Manche

| Propriété | Obligatoire | Description |
|---|---|---|
| `type` | Oui | `"openquestion"`. |
| `title` | Oui | Titre de la manche, de 1 à 60 caractères, affiché à tous. |
| `answerSeconds` | Non | Durée de réponse par défaut des questions, en secondes, de 5 à 120. 30 si absente. |
| `points` | Non | Points d'une bonne réponse, de 0 à 10 000. 1 000 si absent. |
| `speedBonus` | Non | Bonus de rapidité maximal, de 0 à 10 000, ajouté en proportion du temps restant. 0 si absent. |
| `maxLength` | Non | Longueur maximale d'une réponse tapée, en caractères, de 5 à 100. 40 si absente. |
| `questions` | Oui | Questions de la manche, de 1 à 50, posées dans cet ordre. |

### Question

| Propriété | Obligatoire | Description |
|---|---|---|
| `text` | Oui | Texte de la question, de 1 à 200 caractères. |
| `answer` | Oui | Réponse attendue, de 1 caractère à `maxLength`, affichée à la révélation. |
| `acceptedAnswers` | Non | Autres réponses acceptées, de 0 à 20, chacune de 1 caractère à `maxLength`. Inutile d'y répéter une variante de casse, d'accents ou d'article : la normalisation s'en charge. |
| `inputMode` | Non | Clavier des téléphones : `"text"` (par défaut) ou `"numeric"`, pour un nombre entier écrit en chiffres, comparé sans tolérance. |
| `answerSeconds` | Non | Durée de réponse de cette question, de 5 à 120 secondes, à la place de celle de la manche. |
| `image` | Non | Chemin d'une image du pack, relatif au dossier du pack, avec `/` pour séparateur : `.jpg`, `.jpeg`, `.png`, `.webp` ou `.gif`. Affichée sur la TV avec la question. |
| `images` | Non | Plusieurs images à la place de `image`, 10 au plus, affichées une à la fois : la première avec la question, puis celle que choisit le GM. Mêmes règles de chemin que `image`. Donner `image` et `images` à la fois est refusé. |

### Vérifications au chargement

La structure, les bornes et l'existence des images sont vérifiées comme pour tout pack. Le mode vérifie en plus, pour chaque question :

- que la réponse attendue et chaque variante tiennent dans `maxLength`, et qu'aucune variante n'est vide ;
- qu'aucune n'est vide une fois normalisée (« ! », « Les ») : aucune réponse ne pourrait lui correspondre ;
- qu'aucune variante ne revient, une fois normalisée, à la réponse attendue ou à une autre variante ;
- pour une question `numeric`, que la réponse attendue et ses variantes ne contiennent que des chiffres.

Un problème rend le pack invalide, et le GM le voit avant le lancement avec le chemin concerné dans le descripteur.

### Exemple complet

Le pack [sample-packs/openquestion-exemple](../../sample-packs/openquestion-exemple/pack.json) suit le même modèle, avec dix questions.

```json
{
  "$schema": "../../schemas/pack.schema.json",
  "formatVersion": 1,
  "title": "Soirée questions ouvertes",
  "rounds": [
    {
      "type": "openquestion",
      "title": "Réponses libres",
      "answerSeconds": 30,
      "points": 1000,
      "speedBonus": 500,
      "maxLength": 40,
      "questions": [
        { "text": "Qui a peint La Joconde ?", "answer": "Léonard de Vinci", "acceptedAnswers": ["De Vinci", "Leonardo da Vinci"] },
        { "text": "De quel pays est ce drapeau ?", "answer": "L'Italie", "image": "images/drapeau.png" },
        { "text": "En quelle année l'homme a-t-il marché sur la Lune ?", "answer": "1969", "inputMode": "numeric", "answerSeconds": 15 }
      ]
    }
  ]
}
```
