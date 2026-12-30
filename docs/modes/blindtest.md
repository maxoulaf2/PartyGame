# Mode blind test

**Type d'activité :** `blindtest`
**Épopée :** [E15](../../UserStories/E15-mode-blind-test/README.md)

L'écran TV joue un extrait de chaque morceau. Le premier joueur qui buzze donne le titre et l'artiste à voix haute, et le game master juge chacun des deux depuis sa console. Le mode assemble le buzzer (E13) et l'audio de l'écran TV (E14).

## Règles

- **Le son ne sort que de la TV.** Les téléphones ne servent qu'à buzzer et ne reçoivent aucun média.
- **Départage à l'horodatage,** comme pour les [questions buzzer](buzzer.md) : le gagnant est celui dont le doigt a touché l'écran en premier, d'après l'heure serveur de l'appui.
- **Musique en pause pendant la réponse.** Au buzz, la musique s'arrête. Après le jugement, si quelque chose reste à trouver, le suivant de la [file d'attente](buzzer.md) prend la main, la musique toujours en pause. Une fois la file vide, si un joueur peut encore buzzer, elle reprend où elle s'était arrêtée et le buzzer se rouvre. Le temps passé en pause ne raccourcit pas l'extrait.
- **Titre et artiste jugés séparément.** Chacun rapporte ses points (`titlePoints` et `artistPoints`, 500 par défaut). Un élément trouvé n'est plus à prendre : celui qui reste se joue entre les autres joueurs. Un morceau sans artiste ne se joue que sur le titre.
- **Un buzz par joueur et par extrait.** Un joueur qui a buzzé ne rebuzze pas sur le même extrait, qu'il ait trouvé un élément ou rien, et ne perd jamais de points.
- **En équipes.** Un buzz par équipe et par extrait : dès qu'un joueur a répondu, son équipe est bloquée pour l'extrait et ses coéquipiers quittent la file. L'élément qui reste se joue donc entre les autres équipes. Aucun multiplicateur d'effectif ici ([ADR 0009](../adr/0009-jeu-en-equipes.md)).
- **Fin de l'extrait.** La musique s'arrête, mais le buzzer reste ouvert jusqu'à ce que le GM révèle la réponse : titre, artiste et visuel s'il y en a un.
- **Réécoute à la révélation.** Dès que la réponse est révélée, la TV rejoue l'extrait depuis son début, une fois et en entier : trouver vite ne prive personne du plaisir d'écouter le morceau. « Extrait suivant » ou « Terminer la manche » la coupent.

## Phases

Chaque morceau de la manche passe par les phases suivantes.

| Phase | TV | Téléphones | Console GM |
|---|---|---|---|
| `Ready` | « Extrait n / N », l'extrait préchargé et positionné sur son point de départ | Buzzer fermé | Titre, artiste, « Lancer l'extrait » |
| `Listening` | La musique joue, « Buzzers ouverts : écoutez bien ! » | Buzzer ouvert | « En attente d'un buzz » |
| `Answering` | Musique en pause, « Pseudo a la main » et la file éventuelle | « À toi de répondre ! », « Tu es ne » pour un joueur de la file, ou le pseudo du gagnant | Le gagnant, « Titre trouvé », « Artiste trouvé », « Rien de bon », « Valider » |
| `Revealed` | L'extrait rejoué depuis son début, titre, « par Artiste », visuel s'il existe, qui a trouvé quoi ou « Personne n'a trouvé » | Buzzer fermé, points gagnés sur l'extrait (« +500 ») et total | « Extrait suivant », ou « Terminer la manche » après le dernier |

Dès qu'un élément est trouvé, la TV et la console affichent « Titre trouvé par Pseudo » ou « Artiste trouvé par Pseudo », sans jamais dévoiler le titre ni l'artiste. Le téléphone du joueur affiche ce qu'il a trouvé, sans les points tant que l'extrait n'est pas révélé. Le titre, l'artiste et le visuel n'apparaissent sur la TV qu'à la révélation, et jamais sur les téléphones.

- **Lancer l'extrait** (`blindtest.play`, qui nomme le morceau) : le serveur fixe le départ de la musique 500 ms plus tard, en heure serveur, le temps que la TV reçoive le snapshot. Le buzzer s'ouvre sur les téléphones au même instant. Un second envoi est rejeté comme obsolète.
- **Buzz** (`blindtest.buzz`) : départagé comme pour les [questions buzzer](buzzer.md). La fenêtre d'arbitrage reste invisible (phase `Listening` pour les écrans) ; une fois le gagnant désigné, la musique s'arrête là où elle en est.
- **Juger** (`blindtest.judge`, qui nomme le morceau, l'ouverture du buzzer et les éléments trouvés) : le GM coche ce que le joueur a trouvé (« Titre trouvé », « Artiste trouvé » si le morceau a un artiste encore à trouver, ou « Rien de bon ») puis valide. Chaque élément trouvé est attribué au joueur, qui est bloqué pour l'extrait. S'il reste quelque chose à trouver, le suivant de la file prend la main, la musique toujours en pause ; une fois la file vide, si un joueur connecté peut encore buzzer, la musique reprend où elle s'était arrêtée, 500 ms plus tard, et le buzzer se rouvre au même instant ; sinon le morceau est révélé. Sont rejetés : un jugement sans gagnant, un jugement obsolète (envoyé deux fois ou par deux consoles : l'ouverture ne correspond plus), un élément déjà trouvé et l'artiste d'un morceau qui n'en a pas.
- **Fin de l'extrait** : la TV s'arrête d'elle-même à la fin de l'extrait, le buzzer reste ouvert.
- **Révélation** : quand plus rien n'est à trouver, quand plus aucun joueur connecté ne peut buzzer, ou quand le GM choisit « Révéler la réponse » (`blindtest.revealAnswer`, qui nomme le morceau) pendant l'écoute ou pendant qu'un joueur a la main. Le buzzer se ferme (une fenêtre d'arbitrage en cours est abandonnée), chaque élément trouvé rapporte ses points à qui l'a trouvé, et l'extrait repart de son début, 500 ms plus tard, pour toute sa durée. Sont rejetées : une révélation avant le lancement de l'extrait, et une seconde révélation du même morceau.
- **Extrait suivant** (`blindtest.nextTrack`, qui nomme le morceau révélé) : le morceau suivant s'annonce ; après le dernier, la manche se termine et le classement s'affiche. Rejeté avant la révélation, et comme obsolète une fois la manche passée au morceau suivant.
- **Passer l'extrait** (`blindtest.skipTrack`, avec confirmation) : avant la révélation, le morceau suivant s'annonce sans points, même pour les éléments déjà trouvés ; après le dernier, la manche se termine.

### Lecture sur l'écran TV

La projection `Display` décrit la lecture en cours (`AudioPlayback`) : l'URL opaque du MP3, la position dans le fichier, la fin de l'extrait et l'instant de départ en heure serveur, absent tant que la musique est arrêtée. La TV en déduit à tout moment la position à jouer avec son horloge synchronisée : rechargée en pleine écoute, elle reprend là où en est la musique, et après une reprise sur crash, là où elle en était au dernier enregistrement. Un seul élément `<audio>` lit le fichier en streaming, avec des requêtes partielles. Les téléphones ne reçoivent jamais l'URL de l'extrait.

Un extrait que la TV ne peut pas charger, ou qui n'a pas démarré 3 s après l'instant prévu, ne change rien à l'écran : la TV le signale et la console GM affiche l’incident sur le morceau concerné. Le GM peut alors passer l'extrait. De même, un visuel introuvable laisse la révélation sans visuel, avec l'incident côté GM.

## Format du descripteur

Une manche de blind test est une activité de `rounds` dont le `type` vaut `blindtest`. Le schéma `schemas/pack.schema.json` décrit chaque propriété dans VS Code et vérifie les bornes pendant la saisie.

### Manche

| Propriété | Obligatoire | Description |
|---|---|---|
| `type` | Oui | `"blindtest"`. |
| `title` | Oui | Titre de la manche, de 1 à 60 caractères, affiché à tous. |
| `titlePoints` | Non | Points de qui trouve le titre d'un morceau, de 0 à 10 000. 500 si absent. |
| `artistPoints` | Non | Points de qui trouve l'artiste d'un morceau, de 0 à 10 000. 500 si absent. |
| `tracks` | Oui | Morceaux de la manche, de 1 à 50, joués dans cet ordre. |

### Morceau

| Propriété | Obligatoire | Description |
|---|---|---|
| `excerpt` | Oui | Extrait joué sur l'écran TV (voir ci-dessous). |
| `title` | Oui | Titre du morceau, de 1 à 100 caractères : affiché au GM, qui juge les réponses données à voix haute, puis à tous à la révélation. |
| `artist` | Non | Artiste du morceau, de 1 à 100 caractères, affiché comme le titre. Sans artiste, le morceau ne se joue que sur le titre. |
| `image` | Non | Visuel montré sur la TV à la révélation, comme la pochette de l'album : chemin d'une image du pack (`.jpg`, `.jpeg`, `.png`, `.webp` ou `.gif`). |

### Extrait

| Propriété | Obligatoire | Description |
|---|---|---|
| `file` | Oui | Chemin d'un fichier `.mp3` du pack. Ses étiquettes ID3 (titre, artiste, pochette) sont retirées quand le serveur le sert : elles ne dévoilent pas la réponse. |
| `start` | Non | Point de départ dans le morceau, en secondes, décimales permises, avant la fin du morceau. 0 si absent. |
| `duration` | Oui | Durée de l'extrait, en secondes, de 5 à 120. Un extrait qui dépasse la fin du morceau s'arrête avec lui. |

Les chemins sont relatifs au dossier du pack, avec `/` pour séparateur, et leur casse doit être exactement celle du fichier.

### Vérifications au chargement

La structure, les bornes et l'existence des médias sont vérifiées comme pour tout pack. Chaque MP3 est lu : un fichier sans trame MP3 valide est refusé, et un extrait qui commence au-delà de la fin du morceau aussi. Le mode ajoute une vérification :

| Code | Problème | Chemin |
|---|---|---|
| `BlindTestPointsMissing` | Aucun morceau ne rapporte de points : `titlePoints` vaut 0, et `artistPoints` vaut 0 ou aucun morceau n'a d'artiste. La manche ne départagerait personne. | La manche, par exemple `$.rounds[1]`. |

Un problème rend le pack invalide, et le GM le voit avant le lancement avec le chemin concerné dans le descripteur.

### Exemple complet

Le pack [sample-packs/blindtest-exemple](../../sample-packs/blindtest-exemple/pack.json) suit le même modèle, avec dix airs du domaine public dont la licence est indiquée dans [LICENCE.md](../../sample-packs/blindtest-exemple/LICENCE.md).

```json
{
  "$schema": "../../schemas/pack.schema.json",
  "formatVersion": 1,
  "title": "Blind test des classiques",
  "rounds": [
    {
      "type": "blindtest",
      "title": "Airs connus",
      "titlePoints": 500,
      "artistPoints": 300,
      "tracks": [
        {
          "excerpt": { "file": "sons/hymne-a-la-joie.mp3", "duration": 20 },
          "title": "L'Hymne à la joie",
          "artist": "Ludwig van Beethoven"
        },
        {
          "excerpt": { "file": "sons/au-clair-de-la-lune.mp3", "start": 9.6, "duration": 20 },
          "title": "Au clair de la lune"
        },
        {
          "excerpt": { "file": "sons/la-marseillaise.mp3", "duration": 20 },
          "title": "La Marseillaise",
          "artist": "Claude Joseph Rouget de Lisle",
          "image": "images/drapeau-france.png"
        }
      ]
    }
  ]
}
```
