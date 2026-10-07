# Accessibilité

Revue faite pour l'US-E20-03 (2026-10-07) sur le thème définitif. Elle couvre les trois pages (TV, joueur, GM), la page de diagnostic et les quatre modes : quiz, buzzer, blind test, question ouverte.

## Exigences

| Exigence | Seuil | Vérification |
|---|---|---|
| Contraste du texte sur la page joueur, la console GM et la page de diagnostic | 4,5:1 (WCAG AA) | `client/src/shared/theme.test.ts` (Vitest) |
| Contraste du texte sur l'écran TV, lu à 3 m | 7:1 | `client/src/shared/theme.test.ts` (Vitest) |
| Aucune information portée par la couleur seule | — | Revue, liste de contrôle ci-dessous |
| Page joueur utilisable avec le texte agrandi à 200 % | — | Revue, à refaire sur de vrais appareils |
| Zones tactiles de la page joueur | 48 px de côté au moins | `client/e2e/touchTargets.spec.ts` (Playwright), pour chaque mode |

Le test de contraste lit les variables de `shared/theme.css` (console GM, diagnostic) et de `shared/pop.css` (TV et joueur), et vérifie chaque couple texte/fond utilisé par les composants. Il nomme le couple fautif et l'endroit où il sert. Un texte détouré à l'encre (`-webkit-text-stroke`) se lit contre son contour et n'y figure pas. Les contrôles désactivés, que WCAG exclut, non plus.

## Résultats et corrections

### Contrastes

L'ancien fond violet `#6a3df5` n'atteignait pas les seuils : crème 5,4:1 et texte atténué 4,3:1 (insuffisants à la TV), jaune 3,7:1 (insuffisant partout).

| Variable (`pop.css`, sauf mention) | Avant | Après | Raison |
|---|---|---|---|
| `--color-bg` | `#6a3df5` | `#4a22cc` | Crème 8,2:1, jaune 5,5:1 |
| `--color-text-muted` | `#e2d9ff` | `#ebe4ff` | 7,1:1 sur le fond |
| `--color-pink`, `--choice-a-color` (`theme.css`) | `#ff5a6e` | `#ff7f8e` | Encre 7,3:1 |
| `--color-blue`, `--choice-b-color` (`theme.css`) | `#4ba3ff` | `#62b0ff` | Encre 7,6:1 |
| `--color-violet-light` | `#8f6cff` | `#b096ff` | Encre 7,2:1 (mauvaises propositions révélées) |
| `--color-correct-text` | `#1a7a50` | `#0f5c38` | 7,5:1 sur crème |

Sur l'écran TV, le jaune reste à 5,5:1 sur le fond violet : tout texte jaune posé sur le fond est désormais sur une pastille encre (titre de manche, compte à rebours, réponse attendue, titre du morceau, « Buzzers ouverts : écoutez bien ! », titre de l'écran d'attente).

Les fondus qui faisaient chuter le contraste ont été remplacés :

- joueur déconnecté dans les classements de la TV : pseudo en `--color-on-surface-muted` au lieu d'une opacité de 45 % ;
- joueur déconnecté dans le lobby de la TV : contour en pointillés au lieu d'une opacité de 50 % ;
- mauvaises propositions d'un quiz révélé : plus d'opacité de 60 %, le fond violet clair suffit à les distinguer.

### Information portée par la couleur

Rien à corriger : chaque information a déjà un second repère.

| Information | Repère autre que la couleur |
|---|---|
| Propositions d'un quiz | Lettre et forme (triangle, losange, rond, carré) |
| Proposition choisie sur le téléphone | Anneau et inclinaison ; anneau en pointillés tant qu'elle n'est pas confirmée |
| Bonne et mauvaise réponse (téléphone) | Icône (coche, croix, tiret) et texte du verdict |
| Bonne réponse (TV, quiz) | Coche et libellé « Bonne réponse », vignette crème avec ombre |
| Réponses justes et fausses (TV, question ouverte) | Coche ou croix devant chaque réponse |
| Joueur qui a répondu (TV, question ouverte) | Coche et temps de réponse ; vignette en pointillés tant qu'il n'a pas répondu |
| Évolution des rangs | Flèche et nombre de places |
| Rang | Texte « 1er », « 2e »… ; hauteur de la marche sur le podium |
| Connexion d'un joueur | Icône Wi-Fi barrée, texte « déconnecté » côté GM |
| Qualité réseau (GM) | Symbole d'avertissement devant la mesure en cause |
| Incidents (GM) | Compteur écrit des incidents non lus |
| Verdict de la page de diagnostic | Texte du verdict et conseils |

### Texte agrandi à 200 %

Sur Android, Chrome applique la taille de texte du système comme un zoom de la page ; sur iPhone, le réglage « Taille du texte » de Safari fait de même. Un texte à 200 % revient donc à une page affichée sur 195 px de large pour un iPhone 15. Chaque écran de la page joueur a été passé en revue à cette largeur, et les défauts trouvés corrigés :

- le logo du formulaire d'inscription débordait : sa taille suit la largeur de l'écran ;
- les propositions du quiz débordaient à droite : la grille ne dépasse plus l'écran et la taille des lettres suit sa largeur ;
- le compte à rebours du quiz sortait de l'écran : l'en-tête passe à la ligne ;
- la pastille de progression masquait le verdict « Raté » : la révélation lui laisse sa place ;
- les points gagnés (« 1 000 ») et la vignette de la bonne réponse débordaient : leur taille suit la largeur de l'écran ;
- le pseudo du lobby se coupait au milieu d'un mot court : sa taille suit la largeur de l'écran.

**À refaire sur de vrais appareils** avant de clore l'épopée : un iPhone sous Safari et un Android sous Chrome, texte du système à 200 %, chaque écran d'une partie.

### Zones tactiles

Toutes les zones mesurées font au moins 48 px de côté : formulaires d'inscription et de reconnexion, pavé du quiz, buzzer du mode buzzer et du blind test, champ et bouton de la question ouverte.

## Liste de contrôle pour un nouveau mode

À reprendre pour chaque nouveau mode, et pour tout nouvel écran.

- [ ] Chaque couple texte/fond nouveau est ajouté à `client/src/shared/theme.test.ts` (7:1 pour la TV, 4,5:1 ailleurs), et le test passe.
- [ ] Sur la TV, aucun texte jaune n'est posé directement sur le fond violet : il est sur une pastille encre.
- [ ] Aucune opacité n'atténue un texte qui doit rester lisible ; seuls les contrôles désactivés peuvent être estompés.
- [ ] Chaque état (bonne ou mauvaise réponse, choix fait, joueur connecté ou non, a répondu ou non) a un repère autre que la couleur : icône, texte, forme ou contour. Vérifié avec le simulateur de daltonisme des outils de développement de Chrome (Rendering › Emulate vision deficiencies).
- [ ] Chaque écran de la vue `player` reste lisible et utilisable à 195 px de large, sans texte coupé ni défilement horizontal : tailles en `min(…px, …vw)` pour les gros textes, grilles en `minmax(0, 1fr)`.
- [ ] Le mode est ajouté à `client/e2e/touchTargets.spec.ts`, dans l'état où ses joueurs agissent, et le test passe.
- [ ] Les icônes décoratives sont en `aria-hidden`, et un texte (au besoin masqué visuellement) dit ce qu'elles montrent.
