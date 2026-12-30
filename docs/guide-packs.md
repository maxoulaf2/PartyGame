# Guide de rédaction des packs

Ce guide explique comment écrire un pack de contenu, le vérifier, le faire défiler sur la TV et le partager, sans lire le code. Le plus simple est de partir du pack [`sample-packs/soiree-exemple`](../sample-packs/soiree-exemple/pack.json), qui enchaîne une manche de chaque mode : copiez son dossier, renommez-le, puis remplacez les questions par les vôtres.

## Structure d'un pack

Un pack est un dossier qui contient un fichier `pack.json` (nom exact, en minuscules) et ses médias :

```
ma-soiree/
  pack.json
  images/
    tour-eiffel.jpg
  sons/
    hymne-a-la-joie.mp3
  LICENCE.md          facultatif : d'où viennent les médias et à quelles conditions ils sont réutilisables
```

Le nom du dossier est l'identifiant du pack. Le dossier se dépose dans le dossier des packs du serveur (`packs/` du dépôt avec `scripts/start.ps1`, voir [l'installation](installation.md#dossier-des-packs)). Les sous-dossiers des médias sont libres.

`pack.json` décrit le pack puis ses manches, jouées dans l'ordre :

```json
{
  "$schema": "../../schemas/pack.schema.json",
  "formatVersion": 1,
  "title": "Ma soirée",
  "description": "Facultative : quelques mots pour le GM.",
  "rounds": [
    { "type": "quiz", "title": "Échauffement", "description": "Facultative : affichée quand la manche est annoncée.", "questions": [] },
    { "type": "blindtest", "title": "Airs connus", "tracks": [] }
  ]
}
```

| Propriété | Obligatoire | Description |
|---|---|---|
| `$schema` | Non | Chemin du schéma, pour l'aide à la saisie dans VS Code (voir ci-dessous). Ignoré par le serveur. |
| `formatVersion` | Oui | Toujours `1`. |
| `title` | Oui | Titre du pack, de 1 à 60 caractères, affiché au GM au choix du pack, puis à tous pendant la partie. |
| `description` | Non | Présentation du pack pour le GM, 200 caractères au plus. |
| `rounds` | Oui | Les manches, au moins une. Le `type` de chacune désigne son mode de jeu. |

Le fichier est du JSON strict : guillemets droits `"` autour des textes et des noms de propriétés, une virgule entre deux éléments mais jamais après le dernier, pas de commentaire. Une propriété inconnue est refusée, ce qui attrape les fautes de frappe.

## Les modes de jeu

Chaque mode a sa page, avec ses règles, chacune de ses propriétés et un exemple complet de descripteur :

| `type` | Mode | Médias | Page |
|---|---|---|---|
| `quiz` | Quiz à choix multiples : de 2 à 4 propositions, une seule bonne | Image facultative par question | [quiz.md](modes/quiz.md) |
| `openquestion` | Question ouverte : réponse tapée sur le téléphone, validée par le GM | Image facultative par question | [openquestion.md](modes/openquestion.md) |
| `buzzer` | Questions buzzer : réponse orale du plus rapide, jugée par le GM | Image facultative par question | [buzzer.md](modes/buzzer.md) |
| `blindtest` | Blind test : extrait joué sur la TV, titre et artiste donnés à voix haute | Un MP3 par morceau, visuel facultatif | [blindtest.md](modes/blindtest.md) |
| `top` | Top : réponses classées et cachées, proposées à voix haute par le plus rapide au buzzer | Image facultative par question | [top.md](modes/top.md) |
| `pinpoint` | Pointage : un repère à poser sur une image, au plus près de l'endroit décrit | Une image par question, montrée aussi sur les téléphones | [pinpoint.md](modes/pinpoint.md) |

Un pack peut mélanger les modes et répéter un même mode dans plusieurs manches.

Une question de `quiz`, `openquestion`, `buzzer` ou `top` accepte aussi plusieurs images, 10 au plus, avec `images` à la place de `image` :

```json
{ "text": "Quel est ce monument ?", "answer": "La tour Eiffel", "images": ["images/indice-1.jpg", "images/indice-2.jpg", "images/indice-3.jpg"] }
```

La TV montre la première avec la question, et le GM passe de l'une à l'autre depuis sa console, dans les deux sens. Il voit d'avance l'image suivante ; la TV et les téléphones ne la reçoivent pas.

Le GM peut aussi mettre l'image en cours en plein écran sur la TV pendant la question, même s'il n'y en a qu'une : rien à préparer dans le pack, mais une image d'au moins 1920 × 1080 sera plus nette.

Chaque manche s'ouvre sur un écran d'introduction : la TV affiche son numéro (« Manche 2/4 »), son titre, le nom du mode et sa règle en deux ou trois lignes, et le GM la démarre quand il a fini de l'expliquer. Trois propriétés valent pour toutes les manches, quel que soit leur mode :

| Propriété | Obligatoire | Description |
|---|---|---|
| `title` | Oui | Titre de la manche, de 1 à 60 caractères, affiché à tous à partir de son introduction. |
| `description` | Non | Présentation de la manche, de 1 à 300 caractères, affichée sur la TV et la console GM sous la règle du mode pendant l'introduction. Sans elle, seule la règle est affichée. La règle elle-même n'est pas à écrire : elle est la même pour toutes les manches d'un mode. |
| `slides` | Non | Slides affichées en plein écran sur la TV avant l'introduction de la manche, de 0 à 20 (voir ci-dessous). |

### Slides entre les manches

Une blague visuelle, une vidéo, une annonce : les `slides` d'une manche passent sur la TV avant son introduction, donc après le classement de la manche précédente (ou dès le lancement de la partie pour la première). Chacune occupe tout l'écran, sans le titre ni le QR code. Le GM passe de l'une à l'autre depuis sa console, au moment qu'il choisit, ou les saute toutes d'un coup ; les téléphones attendent sans rien afficher. Si le GM déplace ou retire la manche dans le programme, ses slides la suivent.

```json
{
  "type": "buzzer",
  "title": "Le plus rapide",
  "slides": [
    { "image": "gags/chat-qui-tombe.gif", "text": "Quand on répond trop vite" },
    { "video": "gags/chute.mp4" },
    { "text": "Prêts pour la suite ?" }
  ],
  "questions": [ … ]
}
```

| Propriété | Description |
|---|---|
| `image` | Image, animée ou non, affichée en plein écran sans être rognée (bandes noires si son format n'est pas 16:9). |
| `video` | Vidéo affichée de la même façon, jouée une fois avec son son dès que la slide paraît, puis figée sur sa dernière image. Le son joue même si le GM a coupé la musique et les jingles. |
| `text` | Texte de 1 à 200 caractères, retours à la ligne permis (`\n`) : en grand au centre s'il est seul, en bandeau en bas sur l'image ou la vidéo. |

Une slide a au moins l'un des trois, et jamais une image et une vidéo à la fois. Une image ou une vidéo que la TV n'arrive pas à lire est signalée dans les incidents de la console ; la TV affiche alors le texte seul, ou un écran d'attente.

## Aide à la saisie dans VS Code

Le schéma [`schemas/pack.schema.json`](../schemas/pack.schema.json) décrit chaque propriété et ses limites. VS Code s'en sert pour compléter les noms de propriétés, afficher leur description au survol et souligner une erreur pendant la saisie.

- **Pack dans le dossier `packs/` du dépôt :** rien à faire, le dépôt associe déjà le schéma à chaque `packs/*/pack.json` (et `sample-packs/*/pack.json`).
- **Pack ailleurs :** indiquez le chemin du schéma dans la propriété `$schema`, relatif au fichier `pack.json`, par exemple `"$schema": "../PartyGame/schemas/pack.schema.json"`. Pour un pack à partager, une copie de `pack.schema.json` à côté de `pack.json` (`"$schema": "pack.schema.json"`) fonctionne partout.

Le schéma ne voit pas tout : l'existence des médias et la cohérence des données (une seule bonne réponse, par exemple) ne sont vérifiées que par `validate` et par le serveur.

## Médias

| Usage | Formats acceptés |
|---|---|
| Images (questions, visuels du blind test, slides) | `.jpg`, `.jpeg`, `.png`, `.webp`, `.gif` (animé ou non) |
| Sons (extraits du blind test, musique d'attente, jingles et sons de jeu) | `.mp3` |
| Vidéos (slides) | `.mp4`, `.webm` |

- **Chemins relatifs au dossier du pack,** avec `/` pour séparer les dossiers, même sous Windows : `"images/tour-eiffel.jpg"`. Un média hors du dossier du pack est refusé.
- **Casse exacte.** Majuscules et minuscules doivent être exactement celles du fichier : `images/Drapeau.png` et `images/drapeau.png` sont deux fichiers différents. Windows ne fait pas la différence, mais le Raspberry Pi si : le serveur la vérifie partout, pour qu'un pack préparé sur un PC marche aussi sur le Pi. Le plus sûr est de nommer ses fichiers en minuscules, sans espace ni accent.
- **Images, sons et vidéos ne passent que sur la TV.** Seule exception : l'image d'une question de pointage s'affiche aussi sur les téléphones. Préférez-la de moins de 1 Mo, car tous la téléchargent en même temps par le Wi-Fi. La page [`tools/pointage.html`](../tools/pointage.html), à ouvrir d'un double-clic, donne la position de sa cible.
- **Vidéos en MP4 H.264 et AAC, 1080p au plus.** C'est le format le plus largement lu par les navigateurs, et 1080p suffit pour une TV sans trop charger un Raspberry Pi. Le WebM (VP9) est accepté aussi. Ni `validate` ni le serveur ne vérifient le codec : une vidéo en H.265 (HEVC), courante sur les téléphones récents, passe la validation mais ne se lit pas sur la TV. Convertissez-la avec HandBrake (préréglage « Fast 1080p30 ») ou VLC, et vérifiez-la dans l'aperçu sur la TV qui servira le soir même.
- **Droits.** Pour un pack partagé, indiquez l'origine et la licence de chaque média dans un `LICENCE.md`, comme dans les packs d'exemple.

### Préparer un extrait audio

Un morceau de blind test n'a pas besoin d'être découpé : le descripteur indique où commence l'extrait et combien de temps il dure.

```json
{ "excerpt": { "file": "sons/hymne-a-la-joie.mp3", "start": 42.5, "duration": 20 }, "title": "L'Hymne à la joie" }
```

1. Convertissez le morceau en MP3 s'il ne l'est pas (Audacity, VLC ou tout logiciel de conversion). Un MP3 à débit constant (128 ou 192 kbit/s) démarre le plus précisément à la position demandée.
2. Écoutez-le dans un lecteur qui affiche la position (Audacity, VLC…) et notez la seconde où l'extrait doit commencer : `start`, décimales permises, 0 si absent.
3. Choisissez la durée de l'extrait : `duration`, de 5 à 120 secondes. Un extrait qui dépasse la fin du morceau s'arrête avec lui.
4. Inutile de retirer les étiquettes du fichier (titre, artiste, pochette) : le serveur les supprime quand il sert le MP3, elles ne dévoilent pas la réponse.

Pour vérifier que l'extrait commence au bon endroit, écoutez-le dans l'aperçu sur la TV (voir plus bas).

### Musique d'attente, jingles et sons de jeu

L'écran TV joue une musique d'attente en boucle dans le lobby, un jingle à chaque révélation d'une réponse et au podium final, et des sons de jeu : le décompte des dernières secondes, la fin des réponses, les buzz, les verdicts du GM et l'arrivée des joueurs. Le serveur embarque des sons par défaut ; la section facultative `sounds` du descripteur remplace ceux de votre choix par des MP3 du pack :

```json
"sounds": {
  "lobby": "sons/attente.mp3",
  "reveal": "sons/revelation.mp3",
  "podium": "sons/podium.mp3",
  "finalCountdown": "sons/decompte.mp3",
  "timeUp": "sons/temps-ecoule.mp3",
  "allAnswered": "sons/tout-le-monde.mp3",
  "buzz": "sons/buzz.mp3",
  "correct": "sons/bonne-reponse.mp3",
  "wrong": "sons/mauvaise-reponse.mp3",
  "playerJoined": "sons/arrivee.mp3"
}
```

| Son | Joué |
|---|---|
| `lobby` | En boucle dans le lobby. |
| `reveal`, `podium` | À la révélation d'une réponse, au podium final. |
| `finalCountdown` | Pendant les 3 dernières secondes du compte à rebours d'une question (quiz, question ouverte) : il doit durer 3 s. Le reste du compte à rebours est silencieux. |
| `timeUp` | Quand le compte à rebours verrouille les réponses. |
| `allAnswered` | Quand les réponses se verrouillent parce que tous les joueurs ont répondu. |
| `buzz` | Quand un joueur remporte le buzzer (questions buzzer, top, blind test). |
| `correct`, `wrong` | Quand le GM juge le joueur qui a la main, à la place du jingle de révélation qui suivrait. |
| `playerJoined` | Quand un joueur s'inscrit dans le lobby. |

- Chaque son est facultatif : un son absent reste celui embarqué.
- La musique d'attente tourne en boucle : préférez un son dont la fin s'enchaîne avec le début. Les autres doivent être courts (quelques secondes).
- Aucun jingle ne joue pendant un extrait de blind test ; seuls `buzz`, `correct` et `wrong` peuvent chevaucher la reprise d'un extrait. La pause de la partie coupe le son en cours.
- Le game master peut couper tous ces sons depuis sa console (« Sons ») ; les extraits du blind test restent joués.

## Réglages globaux : `global.json`

Un fichier facultatif `global.json`, à la racine du dossier des packs (à côté des dossiers de packs, pas dedans), règle ce qui vaut pour toute la soirée, quel que soit le pack joué :

```json
{
  "$schema": "../schemas/global.schema.json",
  "formatVersion": 1,
  "title": "Soirée du Nouvel An",
  "sounds": {
    "lobby": "sons-communs/attente.mp3",
    "podium": "sons-communs/podium.mp3"
  },
  "intro": [
    { "image": "intro/affiche.png" },
    { "video": "intro/bande-annonce.mp4" },
    { "text": "Prêts à jouer ?" }
  ]
}
```

| Propriété | Obligatoire | Description |
|---|---|---|
| `formatVersion` | Oui | Toujours `1`. |
| `title` | Non | Titre affiché à la place de « PartyGame », de 1 à 40 caractères : logo de la TV, inscription et lobby des téléphones, écrans d'attente et onglet du navigateur. |
| `sounds` | Non | Les mêmes sons que la section `sounds` d'un pack (tableau ci-dessus), avec des chemins **relatifs au dossier des packs**. |
| `intro` | Non | Slides d'introduction affichées avant le lobby, de 0 à 20, au même format que [celles d'une manche](#slides-entre-les-manches), avec des chemins **relatifs au dossier des packs**. |

- **Priorité des sons :** un son défini par le pack joué l'emporte sur celui de `global.json`, qui l'emporte sur le son embarqué. La musique d'attente de `global.json` joue donc dans le lobby avant même le choix d'un pack.
- **Introduction :** la TV affiche la première slide dès le démarrage du serveur, sans le QR code. Depuis sa console, le GM passe à la suivante ou passe toute l'introduction ; le lobby et son QR code viennent après la dernière. Il peut déjà choisir le pack et l'adresse, mais ni lancer la partie ni ouvrir un aperçu. Les téléphones qui connaissent l'adresse s'inscrivent normalement et ne voient rien des slides.
  - Elle ne passe qu'une fois : un retour au lobby après une partie ne la relance pas. « Rejouer l'introduction », dans le lobby de la console, la relance, pour la vérifier avant la soirée par exemple.
  - Commencez par une image ou un texte, qui servira d'écran d'accueil pendant l'arrivée des invités : une vidéo en première position se lance dès l'ouverture de l'écran TV (après le clic sur « Démarrer » si le navigateur bloque le son).
  - La musique du lobby se tait pendant l'introduction. Sur le kiosque du Raspberry Pi, l'adresse et le code GM restent affichés en petit en bas de l'écran.
  - Si une partie enregistrée est trouvée au démarrage, la console propose d'abord de la reprendre ; l'introduction passe si le GM choisit une nouvelle partie.
- Rangez les MP3 communs dans un sous-dossier sans `pack.json` (par exemple `packs/sons-communs/`) : le serveur ne le prend pas pour un pack.
- Un `global.json` invalide n'empêche pas de jouer : la console GM affiche ses problèmes au-dessus de la liste des packs, et la partie garde le titre et les sons embarqués, sans introduction. `validate` sur le dossier des packs le vérifie aussi.
- Comme les packs, il est relu par « Actualiser les packs », dans le lobby. Une introduction en cours reprend alors à sa première slide.
- VS Code l'associe au schéma [`schemas/global.schema.json`](../schemas/global.schema.json) dans `packs/` et `sample-packs/`.

## Vérifier le pack avec `validate`

La commande `validate` vérifie un pack exactement comme le serveur le charge (structure, limites, médias, cohérence), sans lancer de partie. Depuis la racine du dépôt, dans PowerShell :

```powershell
dotnet run --project src/PartyGame.Server -- validate "$PWD\packs\ma-soiree"   # un pack (dossier, pack.json ou zip)
dotnet run --project src/PartyGame.Server -- validate "$PWD\packs"             # tous les packs d'un dossier
```

Donnez un chemin complet (ici avec `$PWD`) : sous `dotnet run`, un chemin relatif serait lu depuis le dossier du projet serveur. Avec l'exécutable publié, un chemin relatif au dossier courant suffit (`./PartyGame.Server validate ma-soiree`).

Un pack valide affiche ses manches :

```
Pack « Soirée d'exemple » (C:\…\packs\soiree-exemple)
  Manche 1 : Échauffement (quiz)
  Manche 2 : Réponses libres (openquestion)
  Manche 3 : Le plus rapide (buzzer)
  Manche 4 : Le grand classement (top)
  Manche 5 : Où est-ce ? (pinpoint)
  Manche 6 : Airs connus (blindtest)
  Pack valide
```

Un pack invalide affiche chaque problème : le fichier, le chemin dans le descripteur, le message, puis le code entre crochets. Le chemin se lit depuis la racine du fichier : `$.rounds[1].questions[2].image` est l'image de la troisième question de la deuxième manche (la numérotation commence à 0). La commande se termine avec le code 0 si tout est valide, 1 si un pack est invalide, 2 si le chemin est introuvable.

Le serveur fait les mêmes vérifications au démarrage : un pack invalide ne peut pas être choisi, et la console GM détaille ses problèmes avec « Voir les problèmes ». Après une correction, « Actualiser les packs » dans la console GM recharge les packs sans redémarrer le serveur.

## Erreurs courantes

Chaque exemple montre la ligne affichée par `validate`, puis la correction.

**Virgule en trop ou guillemet manquant**

```
pack.json, $ : JSON mal formé, ligne 5, colonne 106 : vérifiez les virgules, guillemets et accolades autour. [PackJsonInvalid]
```

Regardez la ligne indiquée et celle d'avant : une virgule après le dernier élément d'une liste (`{ … }, ]`), une virgule oubliée entre deux éléments, un guillemet typographique (`“` ou `«`) au lieu de `"`, une accolade non fermée. Le JSON mal formé masque tous les autres problèmes : corrigez-le d'abord, puis relancez `validate`.

**Faute de frappe dans un nom de propriété**

```
pack.json, $.rounds[2].questions[0].anwser : Propriété inconnue : anwser (faute de frappe ?) [PackPropertyUnknown]
pack.json, $.rounds[2].questions[0] : Propriété obligatoire absente : answer [PackPropertyMissing]
```

Corrigez le nom (`answer`). Les noms sont en anglais, sensibles à la casse, et listés dans la page de chaque mode.

**Type de manche inconnu**

```
pack.json, $.rounds[0].type : Type d'activité inconnu : « quizz » [PackRoundTypeUnknown]
```

Le `type` vaut exactement `quiz`, `openquestion`, `buzzer`, `blindtest`, `top` ou `pinpoint`.

**Valeur du mauvais type**

```
pack.json, $.rounds[1].questions[1].choices[0].correct : Valeur incorrecte : il faut true ou false. [PackValueTypeInvalid]
```

`"correct": "true"` est un texte : écrivez `"correct": true`, sans guillemets. De même, un nombre s'écrit sans guillemets (`"duration": 20`).

**Valeur hors limites**

```
pack.json, $.rounds[3].tracks[2].excerpt.duration : Valeur hors limites : de 5 à 120 [PackValueOutOfRange]
```

Ramenez la valeur dans les limites indiquées. Les textes et les listes ont aussi les leurs (« Texte trop long : longueur maximale 100 », « Nombre d'éléments incorrect : de 2 à 4 »).

**Question de quiz sans bonne réponse**

```
pack.json, $.rounds[0].questions[0] : Question sans bonne réponse : marquez une proposition avec "correct": true [QuizCorrectChoiceMissing]
```

Ajoutez `"correct": true` à la bonne proposition, et à une seule.

**Média introuvable**

```
pack.json, $.rounds[1].questions[2].image : Média introuvable : images/tour-eiffel.jpg [PackMediaMissing]
```

Vérifiez que le fichier est bien dans le dossier du pack, au chemin indiqué, avec la bonne extension (`.jpg` et `.jpeg` ne sont pas interchangeables).

**Majuscules et minuscules différentes**

```
pack.json, $.rounds[1].questions[1].image : Majuscules et minuscules différentes du fichier : images/drapeau.png au lieu de images/Drapeau.png [PackMediaCaseMismatch]
```

Écrivez le chemin avec la casse du fichier, ou renommez le fichier. Sous Windows, renommer un fichier sans changer que sa casse demande deux étapes (`Drapeau.png` → `x.png` → `drapeau.png`).

**Format de média non pris en charge**

```
pack.json, $.rounds[3].tracks[2].excerpt.file : Format de média non pris en charge : sons/air.wav (il faut un fichier .mp3) [PackMediaTypeUnsupported]
```

Convertissez le fichier dans un format accepté (voir « Médias »).

**MP3 illisible**

```
pack.json, $.rounds[3].tracks[1].excerpt.file : Fichier MP3 illisible : sons/vide.mp3 [PackMediaUnreadable]
```

Le fichier est vide, tronqué, ou n'est pas un vrai MP3 (un autre format renommé en `.mp3`). Reconvertissez-le depuis l'original.

**Extrait qui commence après la fin du morceau**

```
pack.json, $.rounds[3].tracks[0].excerpt.start : L'extrait commence à 600 s, après la fin du morceau (35.9 s) [PackAudioExcerptStartBeyondEnd]
```

`start` est en secondes : 2 min 30 s s'écrit `150`. Vérifiez aussi que `file` désigne le bon morceau.

## Aperçu sur la TV

Avant la soirée, faites défiler le pack sur l'écran TV pour relire chaque question telle que le public la verra, réponse comprise, et écouter chaque extrait : dans le lobby de la console GM, « Aperçu » à côté du pack. Chaque image d'une question a son étape ; en `quiz` et `openquestion`, où la révélation retire l'image, la réponse vient dans une étape de plus. La console avance et recule d'une étape, choisit une manche et joue l'extrait d'un blind test sur la TV. Les slides d'une manche en sont les premières étapes : c'est le moment de vérifier qu'une vidéo se lit bien sur la TV, en particulier sur le Raspberry Pi. Les téléphones restent sur le lobby et ne voient rien. Une image ou un extrait que la TV n'arrive pas à charger apparaît dans les incidents de la console. Le détail est dans [l'installation](installation.md#aperçu-dun-pack-sur-la-tv).

Après une modification du pack : « Actualiser les packs », puis relancer l'aperçu.

## Partager le pack en zip

Un pack se partage en un seul fichier : compressez son dossier (clic droit, « Compresser » sous Windows ou macOS), puis déposez le `.zip` tel quel dans le dossier des packs du serveur, sans le décompresser. Le `pack.json` doit se trouver à la racine du zip, ou dans un unique dossier à sa racine, ce que produit « Compresser ». L'identifiant du pack est le nom du zip sans `.zip` : un dossier et un zip du même nom dans le dossier des packs sont signalés en conflit, retirez l'un des deux.

`validate` vérifie aussi un zip : vérifiez le zip lui-même avant de l'envoyer, pour vous assurer qu'il contient tous les médias.

```powershell
dotnet run --project src/PartyGame.Server -- validate "$PWD\ma-soiree.zip"
```
