# Sons embarqués

Sons joués par l'écran TV quand le pack ne fournit pas les siens (section `sounds` de `pack.json`, voir [le guide des packs](../../../../docs/guide-packs.md)).

| Fichier               | Rôle                                             |
| --------------------- | ------------------------------------------------ |
| `lobby.wav`           | Musique d'attente du lobby, 8 s, jouée en boucle |
| `round-intro.wav`     | Jingle de l'introduction d'une manche            |
| `reveal.wav`          | Jingle de la révélation d'une réponse            |
| `podium.wav`          | Jingle du podium final                           |
| `tick.wav`            | Tic-tac du compte à rebours, 1 s, joué en boucle |
| `final-countdown.wav` | Décompte des 3 dernières secondes                |
| `time-up.wav`         | Fin du compte à rebours                          |
| `all-answered.wav`    | Tous les joueurs ont répondu                     |
| `buzz.wav`            | Un joueur remporte le buzzer                     |
| `correct.wav`         | Bonne réponse                                    |
| `wrong.wav`           | Mauvaise réponse                                 |
| `player-joined.wav`   | Arrivée d'un joueur dans le lobby                |

## Provenance

Ces sons ont été créés pour PartyGame, par synthèse : des notes à quelques harmoniques avec une enveloppe exponentielle, calculées par un court script Node.js (celui des sons de jeu, de `tick.wav` à `player-joined.wav`, est versionné : [`scripts/sounds/generate.mjs`](../../../../scripts/sounds/generate.mjs)) et écrites en WAV PCM 16 bits mono à 22 050 Hz. Ils ne reprennent aucun enregistrement ni aucune œuvre existante.

## Licence

[CC0 1.0 Universel](https://creativecommons.org/publicdomain/zero/1.0/deed.fr) : versés dans le domaine public, utilisables et modifiables sans condition.
