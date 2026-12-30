# PartyGame

Party game multijoueur pour animer des soirées : une succession d'activités (quiz à choix multiples, questions ouvertes, blind test, buzzer…) jouées en local. Chaque joueur utilise le navigateur de son téléphone, une TV affiche l'état du jeu, et un game master (GM) pilote la partie depuis sa propre interface.

## Contraintes fondamentales

Ces règles priment sur tout le reste. Si une demande entre en conflit avec l'une d'elles, le signaler avant d'agir.

1. **100 % local à l'exécution.** Une fois le serveur lancé, aucune requête ne sort du réseau local : pas de CDN, pas de Google Fonts, pas d'API externe, pas de télémétrie. Polices, icônes, bibliothèques et médias sont embarqués dans le build ou dans les packs.
2. **Navigateur uniquement côté joueurs.** Aucune installation. Les joueurs rejoignent en scannant un QR code affiché sur la TV.
3. **HTTP simple sur le réseau local (pour l'instant).** La page n'est pas un « secure context » : Wake Lock, `crypto.randomUUID`, `crypto.subtle`, Clipboard API, service workers, caméra, micro et capteurs sont indisponibles. Ne pas les utiliser, ou seulement derrière une détection de fonctionnalité avec repli.
4. **Cibles mobiles : Safari iOS et Chrome Android récents.** Toute interface joueur doit fonctionner sur les deux.

## Architecture

Un serveur ASP.NET Core sert à la fois le front (fichiers statiques) et un hub SignalR temps réel. Il tourne sur un PC (cible principale) ou un Raspberry Pi connecté au Wi-Fi du lieu.

- **Serveur autoritaire.** Le moteur de jeu détient seul l'état de la partie, calcule les scores et tranche (buzzer, validation des réponses). Les clients n'envoient que des intentions (`SubmitAnswer`, `Buzz`, `NextStep`…) et ne contiennent aucune logique de jeu.
- **Snapshots projetés par rôle.** À chaque changement, le serveur envoie l'état complet, versionné par un numéro croissant, filtré selon le rôle du client : `Player`, `Display` ou `GameMaster`. Pas de diffs. Un client affiche le dernier snapshot reçu et ignore toute version plus ancienne.
- **Aucune fuite d'information.** Seule la projection `GameMaster` contient les bonnes réponses avant la révélation : n'importe qui sur le réseau peut ouvrir l'écran TV ou les outils de développement de son téléphone. Une projection `Player` ne contient jamais les réponses des autres joueurs avant la révélation. Chaque projection est couverte par un test qui le vérifie, écrit avec l'outil commun de `tests/Shared/Leaks/`.
- **Reconnexion transparente.** Un joueur est identifié par un jeton généré par le serveur et stocké dans le `localStorage` de son téléphone. Après une veille ou un rechargement, il rejoint avec ce jeton et reçoit le snapshot courant. Sur un autre téléphone ou navigateur, ou si le `localStorage` a été vidé, il se reconnecte avec son code de reconnexion (6 caractères tirés à l'inscription, visibles dans la seule console GM) : `RecoverSession` échange ce code contre son jeton et son dernier `ClientSeq`. Ne jamais lier l'identité d'un joueur à un `ConnectionId` SignalR.
- **Interface GM protégée.** Les intentions GM sont refusées sans le code GM : 6 chiffres régénérés à chaque démarrage, affichés dans la bannière de la console et jamais dans les logs ni dans une réponse HTTP, avec une seule exception : l'écran TV du kiosque sur le Pi, connecté en local, le reçoit quand `GameMaster:ShowCodeOnLocalDisplay` est activé ([ADR 0006](docs/adr/0006-code-gm-sur-le-kiosque.md)). `GameMaster:Code` le fixe, pour les soirées comme pour le développement et les tests E2E ([ADR 0007](docs/adr/0007-code-gm-fixe.md)).
- **Modes de jeu modulaires.** Chaque activité est un module : une machine à états côté serveur (implémente `IGameMode`) et trois vues côté client (`player`, `display`, `gm`) dans `client/src/modes/<mode>/`. Ajouter un mode ne doit nécessiter aucune modification du moteur en dehors de son enregistrement. Un mode fournit aussi les étapes de l'aperçu d'un pack (`CountPreviewSteps`, `Preview`) : des manches révélées, sans joueur, que la TV affiche avec sa vue `display` quand le GM fait défiler un pack depuis le lobby ; seuls la TV et le GM reçoivent cet aperçu. Côté client, ses vues sont déclarées dans `client/src/modes/registry.ts`, dont l'exhaustivité est vérifiée à la compilation, et la règle ESLint `partygame/mode-boundaries` limite les imports d'un mode à `src/shared/` et à son propre dossier.
- **Équipes facultatives.** La partie se joue en équipes dès que le GM en crée une dans le lobby ; sans équipe, chacun joue pour soi. Le moteur s'en charge (`Players/Teams.cs`, `Scores/Ranking.cs`) : un mode déclare seulement s'il compense les effectifs (`CompensatesTeamSize`), et les modes à buzzer bloquent toute l'équipe ([ADR 0009](docs/adr/0009-jeu-en-equipes.md)).
- **Le son ne sort que de l'écran TV.** Les téléphones ne jouent jamais d'audio. Ils ne reçoivent aucun média du pack, sauf l'image d'une question du mode pointage, que chaque joueur doit toucher ([ADR 0008](docs/adr/0008-image-sur-les-telephones.md)).

## Temps et buzzer

- Côté serveur, le temps passe exclusivement par un `TimeProvider` injecté, jamais par `DateTime.Now` ou `DateTime.UtcNow`, afin de tester de façon déterministe avec `FakeTimeProvider`.
- Chaque client synchronise son horloge avec le serveur façon NTP : salve d'allers-retours, conservation des échantillons au RTT minimal, resynchronisation périodique et à chaque reconnexion.
- Un buzz est capturé sur `pointerdown` (jamais `click`), horodaté avec `performance.now()`, puis converti en heure serveur avant envoi.
- Après le premier buzz reçu, le serveur attend une fenêtre d'arbitrage configurable (250 ms par défaut) et désigne le gagnant selon l'horodatage, pas selon l'ordre d'arrivée.
- Les ordres de lecture audio envoyés à l'écran TV portent un instant de déclenchement en heure serveur. L'écran précharge le média avant cet instant.

## Packs de contenu

Un pack est un dossier, ou un zip de ce dossier, contenant un descripteur `pack.json` et ses médias (MP3, images, vidéos). Un zip est extrait dans `packs-cache` sous `Persistence:Directory`, puis chargé comme un dossier. Le serveur joue les packs de `packs/` (vide dans le dépôt, contenu non versionné) ; les exemples, utilisés par les tests, sont à part dans `sample-packs/`. Le guide de rédaction est [docs/guide-packs.md](docs/guide-packs.md). Un `global.json` facultatif à la racine du dossier des packs règle le titre affiché à la place de « PartyGame », des sons par défaut (le pack joué l'emporte) et des slides d'introduction (`intro`), que la TV affiche dès le démarrage, avant le lobby, et que le GM fait défiler ou rejoue ; invalide, il est signalé au GM sans rien bloquer.

- Chaque activité du descripteur a un champ `type` qui désigne son mode de jeu (désérialisation polymorphe avec System.Text.Json).
- Toute activité peut être précédée de `slides` (image, GIF, vidéo ou texte en plein écran sur la TV, que le GM fait défiler) : le moteur les joue lui-même dans la phase d'annonce de la manche, projetée `Slide`, sans passer par son mode.
- Le schéma de référence est `schemas/pack.schema.json`, et `schemas/global.schema.json` pour `global.json`. Ils sont générés depuis les types C# du descripteur (`PartyGame.Contracts.Packs`) par `npm run generate:contracts`, à chaque évolution de leur format. `.vscode/settings.json` les associe aux fichiers `packs/*/pack.json`, `sample-packs/*/pack.json`, `packs/global.json` et `sample-packs/global.json`.
- Un pack est entièrement validé au chargement : structure, existence des médias référencés, cohérence des données. Une partie ne doit jamais échouer en cours de route à cause du contenu. Les erreurs sont remontées au GM avant le lancement, avec un message précis (fichier, chemin dans le descripteur, problème).
- Une image dont le moteur a besoin des proportions (mode pointage, pour mesurer les distances) porte `[MeasuredImage]` dans le descripteur : `PartyGame.Content` les lit dans l'en-tête du fichier au chargement et le moteur les trouve dans `PackMedia.ImageRatios`.
- Les médias sont servis avec prise en charge des requêtes partielles (Range), pour pouvoir démarrer un extrait au milieu d'un morceau. Ils le sont sous `/media/<identifiant>`, un identifiant tiré au hasard au lancement de la partie : le chemin d'un média n'apparaît jamais dans une URL ni dans une projection.

## Stack

| Couche | Choix |
|---|---|
| Serveur | .NET 10, ASP.NET Core, SignalR |
| Front | TypeScript, Vite, Svelte 5 : une application multi-entrées (`player`, `display`, `gm`, et la page `diagnostic`) |
| Client temps réel | `@microsoft/signalr` avec `withAutomaticReconnect` |
| Tests .NET | xUnit, `FakeTimeProvider` |
| Tests front et E2E | Vitest, Playwright (émulation mobile, un contexte de navigateur par joueur simulé) |

## Arborescence

```
src/
  PartyGame.Server/      Hôte ASP.NET Core : hub SignalR, endpoints, fichiers statiques, QR code, détection de l'IP locale
  PartyGame.Engine/      Moteur de jeu pur (aucune dépendance ASP.NET) : état, modes, scores, arbitrage
  PartyGame.Content/     Chargement et validation des packs
  PartyGame.Contracts/   Messages et DTO échangés avec les clients, source des types TypeScript
client/
  src/player/            Point d'entrée de l'interface joueur
  src/display/           Point d'entrée de l'écran TV
  src/gm/                Point d'entrée de l'interface game master
  src/diagnostic/        Page de diagnostic réseau, ouverte sur un téléphone sans s'inscrire
  src/shared/            Connexion SignalR, synchro d'horloge, store du snapshot, composants communs
  src/shared/contracts/  Types TypeScript générés depuis PartyGame.Contracts (versionnés, jamais modifiés à la main)
  src/modes/<mode>/      Vues player, display et gm de chaque mode de jeu
tools/
  PartyGame.TypeGen/     Générateur des types TypeScript, par réflexion sur PartyGame.Contracts
  PartyGame.Bots/        Simulateur de joueurs (bots clients SignalR) et bot GM, outil console et bibliothèque des tests
  pointage.html          Page autonome qui relève d'un clic la cible d'une question de pointage, pour l'auteur d'un pack
tests/                   Un projet de test par projet de src/ et de tools/
packs/                   Packs joués par le serveur en développement (vide, contenu non versionné)
sample-packs/            Packs d'exemple, utilisés dans les tests et à copier dans packs/ pour les jouer
schemas/                 JSON Schema des descripteurs de packs
docs/                    Documentation et décisions d'architecture
```

Sens des dépendances : `Contracts` ne dépend de rien, `Engine` et `Content` ne dépendent que de `Contracts`, `Server` dépend de tous. Les outils `TypeGen` et `Bots` ne dépendent que de `Contracts`. `Engine` ne référence jamais ASP.NET Core ni SignalR.

## Commandes

Cette section décrit les commandes de référence. La mettre à jour dès qu'un script change.

```bash
# Lancement complet (PowerShell) : prérequis, npm ci, contrats, build du front si besoin, port libre, puis serveur
.\scripts\start.ps1            # -Port 5001, -GameMasterCode 123456, -Rebuild, -BuildOnly (s'arrête après le front) ; charge les packs de packs/
# Test sur un seul PC (serveur déjà lancé) : écran TV, GM et N joueurs en fenêtres privées isolées
.\scripts\open-browsers.ps1 3  # -BaseUrl http://localhost:5173 (Vite), -Port 5001, -Browser chrome|edge

# Serveur
dotnet build
dotnet test
dotnet run --project src/PartyGame.Server   # port 5000 sur 0.0.0.0 ; sert le front construit dans wwwroot
                                            # Network:Port change le port (Network__Port=5001 ou -- --Network:Port=5001)
                                            # Packs:Directory désigne le dossier des packs (défaut : packs à côté de l'exécutable)
dotnet run --project src/PartyGame.Server -- validate "$PWD/packs"   # vérifie un pack (dossier ou zip) ou un dossier de packs, sans lancer le serveur
                                            # chemin complet : dotnet run lance le serveur depuis src/PartyGame.Server
                                            # code de sortie : 0 valide, 1 invalide, 2 chemin introuvable, 3 erreur inattendue
                                            # Persistence:Directory désigne le dossier où la partie est enregistrée (défaut : data à côté de l'exécutable)
                                            # Buzzer:ArbitrationMilliseconds règle la fenêtre d'arbitrage du buzzer (0 à 1 000, défaut 250)
                                            # FaultInjection:FailOnInput (type d'entrée, ex. PlayerRoundInput) et FaultInjection:FailCount (défaut 1) font
                                            # échouer le moteur exprès, hors environnement Production seulement (dotnet run est en Production sans
                                            # --environment Development) : vérification à la main du critère de sortie de la phase 3, tests E2E de chaos

# Front (depuis client/)
npm install
npx playwright install chromium webkit   # une fois : navigateurs des tests E2E
npm run dev        # port 5173 sur toutes les interfaces : pages /, /display/, /gm/, /diagnostic/ ; /api, /hub et /media relayés au serveur .NET
                   # PARTYGAME_SERVER_URL change la cible du proxy (défaut http://localhost:5000)
npm run build      # sortie dans src/PartyGame.Server/wwwroot (non versionné), servie par le serveur .NET
npm run check      # types générés à jour (si dotnet est présent) + svelte-check + tsc + ESLint + Prettier
npm run generate:contracts   # régénère src/shared/contracts, schemas/pack.schema.json et schemas/global.schema.json depuis PartyGame.Contracts (SDK .NET requis)
npm run format     # reformatage Prettier
npm run test       # Vitest
npm run e2e        # Playwright sur le build : iPhone (WebKit), Pixel (Chromium), desktop
                   # démarre aussi le serveur .NET (port 5199, GameMaster:Code=246810, packs de e2e/packs) derrière le proxy
                   # un test qui touche à tout le serveur (partie complète, adresse, redémarrage) a son serveur dédié : fixture e2e/fixtures/table.ts
                   # (dedicatedServer : port libre, dossier de données neuf, copie des packs, kill/start ; table : TV, console GM, iPhone WebKit
                   # et deux Pixel dont les WebSockets passent par e2e/network.ts pour les couper) ; options serverSettings et serverPacks

# Simulateur de joueurs (serveur déjà lancé) : N bots rejoignent la partie et jouent comme des téléphones
dotnet run --project tools/PartyGame.Bots -- --url http://192.168.1.10:5000 --count 10
                   # --behavior random|fast|slow|silent|flaky, ou un mélange : random:6,flaky:2,silent:2
                   # --gm-code 123456 : un bot GM mène la partie seul (--pack <id> choisit le pack, sinon le premier valide)
                   # résumé toutes les 5 s (connectés, intentions envoyées et rejetées, reconnexions, délai de diffusion,
                   # buzzers arbitrés et ceux gagnés par un buzz plus tardif que celui d'un bot fast)

# Publication pour Raspberry Pi (PowerShell, sur le PC) : build du front via start.ps1 -BuildOnly, dotnet publish linux-arm64
# autonome, puis archive artifacts/partygame-linux-arm64-<date>-<commit>.tar.gz (serveur, front, install.sh, kiosk.sh, packs/)
# install.sh fait du dossier packs du Pi une copie exacte de celui de l'archive (un pack retiré du PC est supprimé)
.\scripts\publish-pi.ps1     # -Rebuild ; -PiHost <ip> -User <user> [-Password <mdp>] : copie, installe et nettoie sur le Pi ; l'archive est faite par scripts/pi/CreateTarball.cs (droits Unix, que le tar de Windows perd)
# Sur le Pi, depuis le dossier extrait : installe ou met à jour /opt/partygame, le compte partygame et le service systemd
sudo ./install.sh            # source : scripts/pi/install.sh ; réglages locaux dans /etc/partygame/partygame.env, conservés
sudo ./install.sh --kiosk    # en plus : écran TV en plein écran sur la sortie HDMI du Pi (cage + Chromium, service partygame-kiosk, scripts/pi/kiosk.sh)
```

## Points d'attention

- **Écoute réseau.** Kestrel écoute sur `0.0.0.0` et non sur `localhost`, sinon les téléphones ne peuvent pas se connecter. Le port vient de l'option typée `NetworkOptions` (`Network:Port`), qui remplace toute URL passée par `urls` : ne pas ajouter de `launchSettings.json` ni de `Kestrel:Endpoints`. Sous Windows, le pare-feu doit autoriser le port (voir [docs/installation.md](docs/installation.md)).
- **Routage des pages.** `/display`, `/gm` et `/diagnostic` (sans barre oblique finale ou dans une autre casse) sont redirigés temporairement vers `/display/`, `/gm/` et `/diagnostic/`, côté serveur comme dans Vite (plugin `client/vite/canonicalPages.ts`). Un navigateur qui ouvre une page inconnue est redirigé vers `/`, sauf sous les préfixes techniques réservés, définis dans `ServerPaths` (`/api`, `/hub`, `/media`, `/assets`, `/health`) : tout nouveau préfixe technique y est déclaré.
- **Hub SignalR.** Un seul hub, `GameHub`, sous `/hub/game`. Ses méthodes reçoivent leur message en `JsonElement` et le lisent avec `HubMessage.TryRead`, pour journaliser en `Warning` un message malformé (que SignalR écarterait sinon sans trace visible). Une intention réservée au GM porte `[GameMasterOnly]`. Les intentions de manche de tous les modes passent par deux méthodes génériques, `SendRoundIntent` et `SendGameMasterRoundIntent` : un mode n'ajoute aucune méthode au hub. Le client ne passe que par `client/src/shared/connection` : une règle ESLint interdit d'importer `@microsoft/signalr` ailleurs. Les incidents du serveur restent hors de l'état de jeu : `IncidentJournal` les garde en mémoire et les envoie, liste complète, au seul groupe `gm` (`ReceiveIncidents`), avec les manches défaillantes que le GM peut passer (`SkipRound`). Les erreurs JavaScript des pages passent par `client/src/shared/errors` (handlers globaux installés dans chaque `main.ts`, `reportError` pour les erreurs interceptées) et `ReportClientError`, qui les journalise en `Warning` sans rien afficher. Chaque page et chaque vue de mode est enveloppée dans `shared/components/ViewBoundary.svelte` : une vue qui plante laisse place à l'écran d'attente de sa page et est retentée au snapshot suivant. La qualité réseau reste aussi hors de l'état de jeu : `NetworkHealthJournal` garde les derniers diagnostics de la page `/diagnostic/` (`CheckNetwork`, `ReportNetworkDiagnostic`) et, pour chaque joueur et l'écran TV, le transport, les reconnexions et l'aller-retour de leur synchronisation d'horloge (`ReportConnectionQuality`), envoyés au seul groupe `gm` toutes les 2 s (`ReceiveNetworkHealth`). Seule la TV produit des incidents : un rendu en échec (`DisplayViewFailed`, qui propose aussitôt de passer la manche) et un média introuvable (`ReportDisplayMediaFailure` → `DisplayMediaFailed`, avec l'étape que donne `IGameMode.LocateMedia`).
- **QR code.** Il encode l'IPv4 privée détectée au démarrage, jamais un nom en `.local` (mal résolu sur Android). Si plusieurs interfaces réseau sont actives, le GM choisit la bonne.
- **Autoplay sur l'écran TV.** L'écran affiche un bouton « Démarrer » dont le clic débloque l'audio du navigateur. En mode kiosque Chromium sur le Pi, utiliser le flag `--autoplay-policy=no-user-gesture-required`.
- **Interface joueur.** Appliquer `touch-action: manipulation` sur les zones interactives pour éviter le délai et le zoom au double tap, et rendre le viewport non zoomable.
- **Mise en veille.** À chaque reconnexion SignalR, le client se réidentifie avec son jeton, resynchronise son horloge et attend un snapshot frais avant de réafficher quoi que ce soit d'interactif.

## Façon de travailler

- Toute modification du protocole (messages, DTO, projections) commence par `PartyGame.Contracts`, puis la régénération des types TypeScript (`npm run generate:contracts`), puis l'adaptation des tests.
- Une tâche n'est terminée que si `dotnet test` et `npm run check` passent.
- Ne pas ajouter de dépendance NuGet ou npm sans le signaler et le justifier. Vérifier qu'elle ne fait aucun appel réseau à l'exécution.
- Le moteur se teste sans réseau, en tests unitaires avec `FakeTimeProvider`. Un simulateur de joueurs (bots clients SignalR) sert aux tests de charge et aux tests E2E.
- Pour toute décision marquée « provisoire » ci-dessous, ou absente de ce fichier, proposer les options plutôt que trancher seul.

## Décisions

| Sujet | Statut |
|---|---|
| Serveur .NET + SignalR, état autoritaire, snapshots par rôle | Retenu ([ADR 0001](docs/adr/0001-architecture-generale.md)) |
| Hôte sur PC, Raspberry Pi en cible secondaire | Retenu ([ADR 0001](docs/adr/0001-architecture-generale.md)) |
| Front en TypeScript + Svelte 5 | Retenu ([ADR 0002](docs/adr/0002-front-svelte-5.md)) |
| Génération des types TypeScript par un outil maison | Retenu ([ADR 0003](docs/adr/0003-generation-types-typescript.md)) |
| Packs : descripteurs en JSON, types dans `Contracts.Packs`, schéma généré | Retenu ([ADR 0004](docs/adr/0004-format-et-modele-des-packs.md)) |
| Enregistrement de la partie : `current-game.json` versionné, écriture asynchrone et atomique, états de manche déclarés par les modes, intention d'un joueur acquittée une fois enregistrée | Retenu ([ADR 0005](docs/adr/0005-enregistrement-de-la-partie.md)) |
| Code GM affiché sur l'écran TV du kiosque du Pi (connexion locale, option activée par l'installation) | Retenu ([ADR 0006](docs/adr/0006-code-gm-sur-le-kiosque.md)) |
| Code GM fixe imposé par `GameMaster:Code`, tiré au hasard à chaque démarrage sinon | Retenu ([ADR 0007](docs/adr/0007-code-gm-fixe.md)) |
| Image de la question sur les téléphones en mode pointage, proportions lues par le serveur au chargement | Retenu ([ADR 0008](docs/adr/0008-image-sur-les-telephones.md)) |
| Jeu en équipes, facultatif : somme des points et multiplicateur d'effectif, une équipe bloquée ensemble au buzzer | Retenu ([ADR 0009](docs/adr/0009-jeu-en-equipes.md)) |
| HTTPS en local | Reporté (piste : domaine réel pointant vers l'IP locale + certificat Let's Encrypt via validation DNS) |
| Hébergement en ligne | Hors périmètre pour l'instant |

## Vocabulaire

| Domaine | Nom dans le code |
|---|---|
| Partie | `Game` |
| Pack de contenu | `Pack` |
| Mode de jeu (quiz, blind test…) | `GameMode` |
| Manche : une activité du pack jouée pendant la partie | `Round` |
| Équipe | `Team` |
| Message envoyé par un client | `Intent` |
| État complet filtré pour un rôle | `Snapshot` |
| Rôle d'un client | `Role` (`Player`, `Display`, `GameMaster`) |

## Conventions de code

Les conventions détaillées sont dans @docs/coding-guidelines.md

## Roadmap

La roadmap se trouve dans docs/roadmap.md