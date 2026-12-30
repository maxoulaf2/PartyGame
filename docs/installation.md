# Installation et lancement

Ce guide s'adresse à l'opérateur : la personne qui installe et lance le serveur le soir de la partie, en pratique souvent le GM. L'installation sur un Raspberry Pi est décrite en fin de document ; la préparation sur le terrain le sera avec E22.

## Lancer le serveur

Depuis la racine du dépôt, dans PowerShell :

```powershell
.\scripts\start.ps1
```

Le script vérifie que tout est en ordre avant de lancer le serveur, et s'arrête avec un message précis sinon :

- le SDK .NET demandé par `global.json` et Node.js (20.19 au minimum) sont installés ;
- les dépendances du front sont installées (`npm ci`) si elles manquent ou si `package-lock.json` a changé ;
- le front est reconstruit (`npm run build`) si ses sources ou `PartyGame.Contracts` ont changé depuis le dernier build, après avoir vérifié que les types TypeScript générés sont à jour. Une empreinte des sources est conservée dans `wwwroot/.build-stamp` : un build lancé par un autre moyen est donc refait au lancement suivant ;
- le port est libre, et aucun réseau n'est déclaré « public » dans Windows (voir le pare-feu plus bas).

Paramètres : `-Port 5001` pour changer de port, `-GameMasterCode 123456` pour imposer le code GM le temps de ce lancement (voir « Code game master »), `-Rebuild` pour forcer la reconstruction du front. `Get-Help .\scripts\start.ps1 -Detailed` les décrit. Le script charge les packs du dossier `packs/` du dépôt (voir « Dossier des packs »).

Sans le script, l'équivalent manuel est :

```bash
cd client && npm install && npm run build && cd ..
dotnet run --project src/PartyGame.Server
```

Le serveur .NET sert le dernier build du front : après une modification du front, sans le script, relancer `npm run build`.

Le serveur écoute en HTTP sur le port 5000 de **toutes** les interfaces IPv4 (`0.0.0.0`), et pas seulement sur `localhost`. La console affiche `Now listening on: http://0.0.0.0:5000`. Sur le PC hôte, la page joueur reste accessible à l'adresse `http://localhost:5000/`.

Une fois prêt, le serveur affiche dans la console une bannière qui donne tout ce qu'il faut pour lancer la soirée :

```
==============================================================
  PartyGame est prêt

  Adresse des joueurs : 192.168.1.42 (détectée)
  Écran TV            : http://192.168.1.42:5000/display/
  Game master         : http://192.168.1.42:5000/gm/
  Code game master    : 482913

  Packs (C:\PartyGame\packs) :
    quiz-exemple        : « Quiz d'exemple », 2 manches, valide
==============================================================
```

Ouvrir l'URL « Écran TV » sur le navigateur de la TV, et l'URL « Game master » sur l'appareil du GM.

L'écran TV affiche un QR code et, en clair, l'adresse de la page joueur (`http://192.168.1.42:5000/` dans l'exemple). Les joueurs le scannent avec l'appareil photo de leur téléphone, ou tapent l'adresse dans leur navigateur. Le QR code reprend le port de la page ouverte sur la TV : en développement, un écran TV ouvert sur le port 5173 de Vite envoie les téléphones vers Vite. Tant que le serveur ne connaît aucune adresse, l'écran affiche un message d'attente et réessaie toutes les 5 secondes.

Une fois la partie lancée, les inscriptions restent ouvertes : pour un retardataire, le bouton « Afficher le QR code sur la TV » de la console du game master l'affiche en haut à gauche de l'écran TV, par-dessus le jeu, jusqu'à ce que le GM le masque.

## Code game master

N'importe qui sur le réseau peut ouvrir `/gm/` : seul le code game master permet de piloter la partie. C'est un code de 6 chiffres, affiché uniquement dans la bannière de la console. Sous systemd (Raspberry Pi), la sortie de la console part dans le journal : la bannière n'y est pas écrite (voir « Raspberry Pi »). Il n'est jamais écrit dans les fichiers de `logs/` ni envoyé par le serveur à un navigateur.

Par défaut, le code est tiré au hasard à chaque démarrage du serveur : après un redémarrage, y compris une reprise après crash, relire le nouveau code dans la console. Pour garder toujours le même code, et que le téléphone du GM, qui le mémorise, n'ait jamais à le ressaisir, le fixer par le paramètre `GameMaster:Code` ([ADR 0007](adr/0007-code-gm-fixe.md)). La bannière l'indique alors par « imposé par GameMaster:Code ».

| Moyen | Exemple |
|---|---|
| Variable d'environnement de l'utilisateur Windows, permanente (ouvrir un nouveau terminal ensuite) | `setx GameMaster__Code 482917` |
| Variable d'environnement, pour le terminal courant | PowerShell : `$env:GameMaster__Code = "482917"` |
| Paramètre de `start.ps1`, pour ce lancement | `.\scripts\start.ps1 -GameMasterCode 482917` |
| Argument de ligne de commande | `dotnet run --project src/PartyGame.Server -- --GameMaster:Code=482917` |
| Raspberry Pi | `GameMaster__Code=482917` dans `/etc/partygame/partygame.env` (voir « Raspberry Pi »), puis `sudo systemctl restart partygame` |

Une valeur qui n'est pas faite d'exactement 6 chiffres arrête le serveur au démarrage. Le fichier `appsettings.json` du dépôt est versionné : ne pas y écrire le code d'une vraie soirée. Un code fixe est lisible par quiconque accède à l'environnement du PC ou à `partygame.env`, et un code qui a fuité reste valable tant qu'on ne l'a pas changé : éviter les codes évidents (`123456`, `000000`, une date de naissance), et le changer si des invités l'ont vu.

## Adresse annoncée aux téléphones

L'adresse des joueurs est celle que l'écran TV encode dans son QR code. Le serveur la détermine seul au démarrage :

- il ne retient que les adresses IPv4 privées (`10.x.x.x`, `172.16.x.x` à `172.31.x.x`, `192.168.x.x`) des interfaces actives ;
- il écarte les interfaces virtuelles (Hyper-V `vEthernet`, WSL, Docker, VirtualBox, VMware) et les VPN (WireGuard, Tailscale, ZeroTier, OpenVPN…), ainsi que les adresses en lien local (`169.254.x.x`) ou en CGNAT (`100.64.x.x` à `100.127.x.x`) ;
- s'il reste plusieurs candidates, il préfère celle qui a une passerelle par défaut (la box ou le routeur), puis la plus petite adresse : le choix ne change pas d'un démarrage à l'autre tant que le réseau ne change pas.

Si le PC est relié à plusieurs réseaux (Ethernet et Wi-Fi par exemple), la bannière liste les autres adresses possibles. Le plus simple est alors de choisir la bonne depuis la console du game master (« Adresse des joueurs ») : le QR code de l'écran TV change aussitôt, sans redémarrage. Ce choix est oublié au redémarrage du serveur. Pour imposer une adresse de façon durable, relancer le serveur avec le paramètre `Network:AdvertisedAddress` :

| Moyen | Exemple |
|---|---|
| Fichier `appsettings.json` du serveur | `"Network": { "AdvertisedAddress": "192.168.1.42" }` |
| Variable d'environnement | `Network__AdvertisedAddress=192.168.1.42` (PowerShell : `$env:Network__AdvertisedAddress = "192.168.1.42"`) |
| Argument de ligne de commande | `dotnet run --project src/PartyGame.Server -- --Network:AdvertisedAddress=192.168.1.42` |

L'adresse imposée est retenue telle quelle. Si aucune interface active ne la porte, le serveur démarre quand même mais l'indique dans la bannière et dans les logs. Une valeur qui n'est pas une adresse IPv4 (`192.168.1.42`) arrête le serveur au démarrage.

L'adresse est calculée une seule fois : après un changement de réseau, relancer le serveur. Si le PC n'est connecté à aucun réseau, le serveur démarre, la bannière invite à connecter le PC au Wi-Fi, et l'écran TV affiche un message d'attente à la place du QR code.

## Dossier des packs

Au démarrage, avant d'accepter la moindre connexion, le serveur charge et vérifie entièrement chaque pack du dossier des packs : chaque sous-dossier qui contient un fichier `pack.json` (nom exact, en minuscules) est un pack, et son identifiant est le nom du sous-dossier. Les autres sous-dossiers sont ignorés. Chaque fichier `.zip` du dossier est aussi un pack, dont l'identifiant est le nom du fichier sans `.zip` (voir ci-dessous). Le descripteur n'est relu que sur demande : après avoir corrigé un pack, le GM appuie sur « Actualiser les packs » dans sa console, et le serveur recharge et revérifie tous les packs. Une fois la partie lancée, le pack choisi est copié dans la partie : modifier ses fichiers n'a plus d'effet, et l'actualisation n'est plus proposée.

La bannière liste les packs, avec pour chacun son titre, son nombre de manches et son état : valide, ou invalide avec le nombre de problèmes. Chaque problème est détaillé dans le journal, en `WRN`, avec le fichier, le chemin dans le descripteur (par exemple `$.rounds[1].questions[4].choices`) et ses paramètres. Un pack invalide n'empêche jamais le démarrage : il ne pourra simplement pas être choisi. Un dossier des packs absent ou vide non plus : la bannière le signale.

Dans le lobby, la console GM liste les mêmes packs, avec leurs manches et leur mode de jeu. Le GM y choisit le pack à jouer, dont l'écran TV affiche le titre ; s'il n'y a qu'un pack valide, il est choisi d'office. Pour un pack invalide, « Voir les problèmes » détaille chaque problème en français, avec le fichier et le chemin dans le descripteur. Tant qu'aucun pack n'est choisi, la partie ne peut pas être lancée.

Le dossier se règle par le paramètre `Packs:Directory`. Par défaut, c'est le dossier `packs` à côté de l'exécutable du serveur. Un chemin relatif est lui aussi relatif au dossier de l'exécutable, et non au dossier courant. `scripts/start.ps1` indique le dossier `packs/` du dépôt, sauf si la variable d'environnement `Packs__Directory` en désigne un autre. Ce dossier est vide dans le dépôt, et son contenu n'est pas versionné : les packs d'exemple sont à part, dans `sample-packs/`, pour ne pas apparaître en partie. Pour en jouer un, copiez son dossier dans `packs/`.

| Moyen | Exemple |
|---|---|
| Fichier `appsettings.json` du serveur | `"Packs": { "Directory": "D:\\Soirees\\packs" }` |
| Variable d'environnement | `Packs__Directory=D:\Soirees\packs` (PowerShell : `$env:Packs__Directory = "D:\Soirees\packs"`) |
| Argument de ligne de commande | `dotnet run --project src/PartyGame.Server -- --Packs:Directory=D:\Soirees\packs` |

Les médias référencés par un pack doivent se trouver dans son dossier, avec exactement la même casse que dans `pack.json` : Windows ne la distingue pas, mais le Raspberry Pi si, et le serveur la vérifie partout pour qu'un pack préparé sur un PC fonctionne aussi sur le Pi.

### Packs au format zip

Un pack peut se partager en un seul fichier zip, déposé tel quel dans le dossier des packs. Son `pack.json` est à la racine du zip, ou dans un unique dossier à sa racine (ce que produit « Compresser » sur le dossier du pack, sous Windows comme sous macOS). Le serveur extrait chaque zip dans le dossier `packs-cache` du dossier de données (voir « Enregistrement de la partie »), puis le charge et le vérifie comme un dossier. Un zip inchangé (même taille, même date de modification) n'est pas extrait de nouveau, et l'extraction d'un zip retiré du dossier des packs est supprimée. Ce cache peut être vidé à tout moment, serveur arrêté : il est recréé au démarrage, y compris pour reprendre une partie.

Un zip est invalide, sans que rien ne soit écrit hors du cache, s'il est illisible, sans `pack.json` là où il est attendu, s'il contient un chemin qui sortirait de son dossier d'extraction, ou s'il dépasse 2 Go une fois décompressé. Un dossier et un zip (ou deux zips) qui donnent le même identifiant sont signalés en conflit, et aucun des deux ne peut être choisi.

### Aperçu d'un pack sur la TV

Dans le lobby, « Aperçu » à côté d'un pack valide le fait défiler sur l'écran TV, après confirmation, puisque les réponses s'y affichent. Chaque question apparaît telle que le public la verra en partie, déjà révélée (bonne réponse, titre et artiste, visuel), une étape par image ; en `quiz` et `openquestion`, les images d'une question viennent avant sa réponse. Le tout sous un bandeau « Aperçu » qui donne la position (« Manche 2/3 · Étape 4/10 »). Les slides d'une manche viennent en premier, comptées parmi ses étapes. La console GM avance et recule d'une étape, choisit une manche, joue l'extrait d'un blind test sur la TV (« Écouter l'extrait », avec son début et sa durée) et quitte l'aperçu. Une image ou un extrait que la TV n'arrive pas à charger apparaît dans les incidents de la console, avec la manche et la question, comme en partie.

Les téléphones restent sur le lobby et ne reçoivent rien du pack. L'aperçu n'est pas une partie : il n'attribue aucun point, se termine au lancement de la partie et n'est pas repris après un redémarrage du serveur. Après avoir modifié un pack, « Actualiser les packs » puis relancer l'aperçu.

### Vérifier un pack sans lancer de partie

La commande `validate` vérifie un pack avec exactement le chargement du serveur, puis s'arrête sans écouter le réseau ni afficher de code GM :

```powershell
dotnet run --project src/PartyGame.Server -- validate "$PWD\packs\quiz-exemple"   # un pack (son dossier, ou son pack.json)
dotnet run --project src/PartyGame.Server -- validate "$PWD\soiree.zip"           # un pack zip, extrait dans un dossier temporaire supprimé ensuite
dotnet run --project src/PartyGame.Server -- validate "$PWD\packs"                # chaque pack d'un dossier de packs
./PartyGame.Server validate /home/pi/packs                                       # avec l'exécutable publié
```

Pour un pack valide, elle affiche son titre, ses manches (titre et mode) et « Pack valide ». Pour un pack invalide, elle affiche chaque problème en français, avec le fichier, le chemin dans le descripteur et le code. Pour un dossier de packs, elle résume par exemple « 3 packs valides, 1 invalide ». Avec l'exécutable publié, un chemin relatif l'est au dossier courant. Sous `dotnet run`, il le serait au dossier du projet serveur, depuis lequel `dotnet run` lance le serveur : donnez un chemin complet, comme ci-dessus avec `$PWD`. Le [guide de rédaction des packs](guide-packs.md) montre les problèmes les plus courants et leur correction.

| Code de sortie | Signification |
|---|---|
| 0 | Tous les packs vérifiés sont valides |
| 1 | Au moins un pack est invalide |
| 2 | Chemin introuvable, ou qui n'est ni un pack (dossier ou zip) ni un dossier de packs |
| 3 | Erreur inattendue, détaillée dans le journal du serveur |

## Enregistrement de la partie

Après chaque changement, le serveur enregistre la partie dans le fichier `current-game.json` du dossier de données, pour pouvoir la reprendre après un crash ou un redémarrage. L'écriture passe par un fichier temporaire (`current-game.json.tmp`) puis remplace l'ancien fichier : un arrêt brutal laisse toujours le dernier enregistrement complet. Ce fichier contient les jetons et codes de reconnexion des joueurs et les bonnes réponses : il n'est servi par aucune page, mais ne doit pas être partagé.

Le dossier se règle par le paramètre `Persistence:Directory` (variable d'environnement `Persistence__Directory`), comme celui des packs. Par défaut, c'est le dossier `data` à côté de l'exécutable du serveur ; un chemin relatif est lui aussi relatif au dossier de l'exécutable. Le serveur le crée au besoin. S'il ne peut ni le créer ni y écrire, il s'arrête au démarrage avec un message `FTL` qui nomme le dossier. Si l'écriture échoue en cours de partie (disque plein, par exemple), la partie continue et la console GM affiche un incident jusqu'à ce que l'enregistrement fonctionne de nouveau.

### Reprise après un crash ou un redémarrage

Au démarrage, si `current-game.json` contient une partie avec au moins un joueur, le serveur ne la reprend pas d'office : la bannière de la console l'annonce, et la console GM, une fois le **nouveau** code saisi, décrit la partie trouvée (pack, avancement, nombre de joueurs, heure de l'enregistrement) avec deux choix :

- **Reprendre la partie** : les téléphones, l'écran TV et la console la retrouvent là où elle en était, sans que les joueurs aient rien à faire. Un compte à rebours en cours repart avec le temps qui lui restait. Si des médias du pack ont disparu du disque depuis, le bouton reste désactivé et la console les liste : remettez-les à leur place, puis « Vérifier de nouveau ».
- **Nouvelle partie** : après confirmation, la partie trouvée est mise de côté dans `previous-game.json` (qui remplace le précédent), les packs sont relus et une partie neuve démarre dans le lobby. Les joueurs se réinscrivent, leur pseudo prérempli.

En attendant la décision, les téléphones affichent « Retour dans la partie… » (ou un écran d'attente s'ils ne s'étaient jamais inscrits) et l'écran TV « Reprise de la partie… », suivi de l'adresse du serveur : le GM, sur un réseau qu'il ne connaît pas, y ajoute `/gm/` pour ouvrir la console. Une partie sans joueur n'est pas proposée.

Un fichier illisible, tronqué ou enregistré par une version du serveur au format différent est renommé `current-game.unreadable-<date>-<heure>.json`, une nouvelle partie démarre, et la console GM affiche un incident : les joueurs doivent se réinscrire. Pour repartir de zéro sans passer par la console, il suffit de supprimer `current-game.json` serveur arrêté.

| Fichier du dossier de données | Rôle |
|---|---|
| `current-game.json` | La partie en cours, réécrite après chaque changement |
| `current-game.json.tmp` | Écriture en cours ; un fichier abandonné par un crash est supprimé au démarrage suivant |
| `previous-game.json` | La dernière partie trouvée au démarrage que le GM a choisi de ne pas reprendre |
| `current-game.unreadable-*.json` | Un enregistrement que le serveur n'a pas pu relire |

## Changer de port

Le port se règle par le paramètre `Network:Port` (5000 par défaut), sans recompiler. Par ordre de priorité croissante :

| Moyen | Exemple |
|---|---|
| Fichier `appsettings.json` du serveur | `"Network": { "Port": 5001 }` |
| Variable d'environnement | `Network__Port=5001` (PowerShell : `$env:Network__Port = "5001"`) |
| Argument de ligne de commande | `dotnet run --project src/PartyGame.Server -- --Network:Port=5001` |

Si le port est déjà occupé (un autre serveur PartyGame encore lancé, une autre application), le serveur s'arrête immédiatement avec un message `FTL` qui nomme le port et rappelle comment en choisir un autre.

En développement, le serveur Vite relaie `/api`, `/hub` et `/media` vers `http://localhost:5000`. Après un changement de port, définir aussi `PARTYGAME_SERVER_URL` (par exemple `http://localhost:5001`) avant `npm run dev`.

## Autoriser le port dans le pare-feu Windows

Sans règle de pare-feu, le serveur fonctionne sur le PC hôte mais les téléphones n'atteignent pas la page.

1. **Profil réseau.** Le Wi-Fi de la soirée doit être déclaré comme réseau **privé** : Paramètres > Réseau et Internet > Wi-Fi > *nom du réseau* > Type de profil réseau > Privé. Sur un réseau public, Windows bloque les connexions entrantes.
2. **Règle de pare-feu.** Deux possibilités :
   - au premier lancement, Windows peut afficher une invite « Le Pare-feu Windows Defender a bloqué certaines fonctionnalités ». Cocher **Réseaux privés** puis cliquer sur **Autoriser l'accès**. L'invite vise l'exécutable lancé (`dotnet.exe` ou `PartyGame.Server.exe`) ;
   - sinon, ouvrir un terminal **en tant qu'administrateur** et ajouter une règle pour le port :

     ```powershell
     netsh advfirewall firewall add rule name="PartyGame" dir=in action=allow protocol=TCP localport=5000 profile=private
     ```

     Pour la retirer : `netsh advfirewall firewall delete rule name="PartyGame"`. Adapter `localport` si le port a été changé.

Le serveur n'ajoute jamais de règle lui-même : cela exigerait des droits administrateur.

## Son de l'écran TV

Seul l'écran TV joue du son, mais un navigateur refuse de jouer du son tant qu'on n'a pas cliqué dans la page. L'écran TV affiche donc un bouton « Démarrer » au-dessus du QR code : un clic débloque le son, et le bouton disparaît. Si la TV est rechargée en cours de partie, le bouton réapparaît par-dessus l'écran courant. Tant que le son n'est pas débloqué, la console du game master affiche « Son de la TV non activé » à côté de la ligne « Écran TV ».

En mode kiosque (Chromium plein écran, sans clavier ni souris), c'est réglé d'office sur le Raspberry Pi (voir « Écran TV en kiosque »). Ailleurs, lancer le navigateur avec le flag qui autorise la lecture automatique : l'écran détecte que le son est déjà permis et n'affiche pas le bouton.

```bash
chromium --kiosk --autoplay-policy=no-user-gesture-required http://localhost:5000/display/
```

## Vérifier qu'un téléphone atteint le serveur

1. Lire l'adresse des joueurs dans la bannière de démarrage (par exemple `192.168.1.42`). À défaut, `ipconfig` dans un terminal donne la ligne « Adresse IPv4 » de la carte Wi-Fi ou Ethernet.
2. Sur le PC, ouvrir `http://localhost:5000/health` : la page doit afficher `Healthy`.
3. Sur un téléphone connecté **au même Wi-Fi**, ouvrir `http://192.168.1.42:5000/health`, puis `http://192.168.1.42:5000/` pour la page joueur.

Si le PC répond mais pas le téléphone :

- vérifier que le téléphone n'utilise pas ses données mobiles ou un autre Wi-Fi (réseau invité, répéteur isolé) ;
- vérifier le profil réseau et la règle de pare-feu ci-dessus ;
- certains Wi-Fi publics ou d'hôtel isolent les appareils entre eux : aucune configuration du PC n'y remédie. Utiliser alors un partage de connexion ou un routeur de voyage (voir E22).

## Diagnostic sur place

En arrivant dans un lieu inconnu, avant l'arrivée des invités, le GM vérifie en une minute que le Wi-Fi convient.

1. Ouvrir la console du game master : la section « Diagnostic réseau » donne l'adresse de la page de diagnostic (`http://192.168.1.42:5000/diagnostic/` par exemple) et son QR code. L'écran TV ne l'affiche pas.
2. Scanner ce QR code avec un ou deux téléphones, si possible un iPhone et un Android. Le test dure une vingtaine de secondes et n'inscrit pas le téléphone : il n'apparaît ni dans le lobby ni dans la liste des joueurs.
3. La page donne un verdict (« Tout est bon », « Utilisable, avec des réserves » ou « Problème »), un conseil pour chaque mesure en défaut, et un bouton « Relancer le test ». La console du game master liste les derniers diagnostics : type d'appareil, heure, verdict et temps de réponse médian.

Le test mesure la connexion au serveur et son mode (WebSocket, ou un repli plus lent), le temps de réponse sur une salve (médiane, maximum, gigue), la stabilité sur 15 secondes (un aller-retour par seconde, pertes et coupures), le débit d'un téléchargement d'environ 1 Mo, et si le téléphone est sur le même réseau que l'adresse annoncée. Seuils : un temps de réponse médian sous 50 ms est bon, jusqu'à 150 ms il est utilisable avec des réserves, au-delà c'est un problème. Une perte de plus de 2 %, une coupure, un mode de repli, un autre réseau ou un débit sous 2 Mbit/s donnent des réserves. La page ne teste pas l'accès à Internet, dont le jeu n'a pas besoin.

Pendant la partie, la liste des joueurs de la console montre aussi, pour chaque téléphone et pour l'écran TV, le temps de réponse récent, l'incertitude de son horloge, le mode de connexion et le nombre de reconnexions, avec un repère ⚠ sur une valeur mauvaise.

### Horloge et flash synchronisé

Le buzzer départage les joueurs d'après l'heure de leur appui, convertie en heure serveur par l'horloge synchronisée du téléphone. La page de diagnostic affiche, dans sa section « Horloge », l'aller-retour de la synchronisation et l'incertitude qui en découle (la moitié de l'aller-retour) : l'heure serveur estimée par le téléphone est juste à cette marge près. La console du game master marque d'un ⚠ un téléphone dont l'incertitude dépasse 50 ms.

Pour vérifier à l'œil, ouvrir la page de diagnostic sur plusieurs téléphones (et sur l'écran TV) posés côte à côte, puis toucher « Flash synchronisé » sur chacun : l'écran devient blanc pendant 100 ms à chaque seconde entière de l'heure serveur. Des horloges bien alignées clignotent ensemble. Toucher l'écran arrête le flash. Le protocole de mesure et les résultats sont dans [mesures/dispersion-horloge.md](mesures/dispersion-horloge.md).

Si un téléphone n'arrive même pas à ouvrir la page de diagnostic :

- vérifier qu'il est connecté **au même Wi-Fi** que le serveur, et pas à ses données mobiles ;
- se méfier d'un **réseau invité** : il est souvent séparé du réseau principal, où se trouve le PC ;
- certains points d'accès pratiquent l'**isolation des clients** (« AP isolation », « client isolation ») : les appareils du Wi-Fi ne se voient pas entre eux. Elle se désactive dans l'administration de la box ou du point d'accès, quand on y a accès ;
- tester depuis le PC hôte lui-même, avec l'adresse locale (`http://localhost:5000/diagnostic/`) : si la page fonctionne sur le PC mais pas sur les téléphones, le problème vient du réseau ou du pare-feu (voir plus haut), pas du serveur ;
- en dernier recours, se replier sur un partage de connexion ou un routeur de voyage (voir E22).

## Raspberry Pi

Le Pi héberge seul la soirée : il démarre le serveur à la mise sous tension, sans clavier ni écran. Cible minimale : Raspberry Pi 3 Model B (1 Go), sous **Raspberry Pi OS Lite 64 bits**. Les Pi 1, 2 et Zero de première génération, comme les systèmes 32 bits, ne sont pas pris en charge. Rien n'est construit sur le Pi : ni SDK .NET ni Node.js.

### Préparer la carte SD

1. Dans [Raspberry Pi Imager](https://www.raspberrypi.com/software/), choisir le modèle, puis *Raspberry Pi OS (other)* > **Raspberry Pi OS Lite (64-bit)**.
2. Dans les réglages de personnalisation : nom d'hôte (par exemple `partygame`), nom d'utilisateur et mot de passe, Wi-Fi du domicile, et, dans l'onglet *Services*, **activer SSH**.
3. Démarrer le Pi, puis s'y connecter depuis le PC : `ssh <utilisateur>@partygame.local` (ou son adresse IP, visible dans l'interface de la box).

Le pare-feu n'est pas activé par défaut sur Raspberry Pi OS : aucun port à ouvrir.

### Installer

Sur le PC, depuis la racine du dépôt :

```powershell
.\scripts\publish-pi.ps1
```

Le script fait les mêmes vérifications que `start.ps1` et construit le front si besoin, publie le serveur pour `linux-arm64` en mode autonome, puis produit `artifacts\partygame-linux-arm64-<date>-<commit>.tar.gz` (environ 50 Mo, plus les packs) : serveur, front, script d'installation et packs du dossier `packs/` du dépôt. Le suffixe `-modifie` signale une archive faite avec des modifications non commitées.

Copier l'archive sur le Pi, l'extraire et lancer l'installation :

```powershell
scp artifacts\partygame-linux-arm64-<version>.tar.gz <utilisateur>@partygame.local:
ssh -t <utilisateur>@partygame.local "tar xzf partygame-linux-arm64-<version>.tar.gz && cd partygame-linux-arm64-<version> && sudo ./install.sh"
```

Le script peut aussi faire ces étapes lui-même, puis supprimer l'archive et le dossier extrait du Pi :

```powershell
.\scripts\publish-pi.ps1 -PiHost partygame.local -User <utilisateur> -Password <mot-de-passe>
```

Le mot de passe sert à SSH et à `sudo`. Sans `-Password`, ssh utilise la clé SSH de l'utilisateur ou le demande. À la première connexion, la clé du Pi est acceptée d'office ; si elle change ensuite (Pi réinstallé), la connexion échoue : retirer l'ancienne clé avec `ssh-keygen -R partygame.local`.

`install.sh` vérifie d'abord le système (64 bits), le modèle et l'archive, et s'arrête avant toute modification si l'un d'eux ne convient pas. Il installe ensuite ICU si elle manque (le Pi doit alors avoir accès à Internet), crée le compte système `partygame`, copie le serveur dans `/opt/partygame`, puis active et démarre le service `partygame`. Il se termine par les adresses de l'écran TV et de la console GM.

Le serveur démarre ensuite seul à chaque mise sous tension, et systemd le relance en 2 secondes s'il s'arrête brutalement : la reprise de partie est alors proposée au GM. Vérification depuis un téléphone du même réseau : `http://<ip-du-pi>:5000/health` répond `Healthy`.

Sur un réseau dont on ignore l'adresse du Pi, la console GM s'ouvre d'abord par son nom : `http://partygame.local:5000/gm/` (depuis un PC, un Mac ou un iPhone ; Android et certains réseaux ne résolvent pas les noms en `.local`). À défaut, l'adresse s'affiche sur l'écran TV : dans le lobby, et pendant l'attente d'une reprise de partie.

| Emplacement | Contenu |
|---|---|
| `/opt/partygame` | Serveur et front, remplacés à chaque mise à jour |
| `/opt/partygame/packs` | Copie du dossier `packs/` du PC, refaite à chaque mise à jour |
| `/opt/partygame/data` | Partie en cours |
| `/opt/partygame/logs` | Fichiers de logs |
| `/etc/partygame/partygame.env` | Réglages locaux |

### Écran TV en kiosque

Branché en HDMI sur la TV, le Pi peut afficher lui-même l'écran TV, en plein écran et son compris, dès sa mise sous tension : ni clavier, ni souris, ni PC à brancher. Installer avec l'option `--kiosk` :

```bash
sudo ./install.sh --kiosk
```

Le script installe en plus `cage` (un affichage qui ne montre qu'une application), Chromium et PipeWire (qui mélange les sons sur la sortie HDMI), paquets de Raspberry Pi OS (le Pi doit avoir accès à Internet le temps de l'installation), crée le compte `partygame-kiosk`, puis active le service `partygame-kiosk` sur la console de la TV (tty1). Les mises à jour suivantes conservent le kiosque, sans repréciser l'option.

- **Démarrage :** l'écran reste noir jusqu'à ce que le serveur réponde, puis Chromium ouvre `http://localhost:<port>/display/`. Jamais de page d'erreur du navigateur.
- **Son :** la lecture automatique est autorisée, le bouton « Démarrer » n'apparaît pas, et le son sort par la première sortie HDMI. Une autre carte se choisit par `ALSA_CARD` dans `partygame.env` (liste : `cat /proc/asound/cards`). La carte HDMI du Pi n'accepte qu'un flux à la fois : PipeWire, installé avec le kiosque et démarré dans sa session, mélange les sons de Chromium, et règle la sortie à 100 % à chaque démarrage : le volume se règle sur la TV. Sans lui, seuls les sons du premier format joué s'entendent, et un son d'un autre format reste muet (par exemple un MP3 stéréo après les sons embarqués, en mono). Si PipeWire ne démarre pas ou ne trouve pas la carte, le journal du kiosque le signale (`journalctl -u partygame-kiosk -b`).
- **Plantage :** si Chromium se ferme ou plante, systemd le relance en 2 secondes, sur l'écran courant de la partie. Le profil du navigateur est neuf à chaque lancement et reste en mémoire : ni restauration de session ni écriture sur la carte SD.
- **Veille :** `cage` n'a pas d'économiseur d'écran ; l'écran ne se met pas en veille.
- **Affichage :** ni curseur de souris (la page est ouverte avec `?kiosk`), ni proposition de traduction (Chromium est en français).
- **Réseau :** Chromium est lancé sans mises à jour, synchronisation, traduction, suggestions ni rapports de plantage. Comme il tente malgré tout de joindre Google au démarrage, il ne peut résoudre que `localhost`, et toute autre requête est envoyée vers un port fermé : il ne contacte que le serveur local.
- **Code GM :** affiché en petit dans le coin inférieur droit, sur tous les écrans de la partie, et renouvelé à chaque redémarrage du serveur, sauf s'il est fixé par `GameMaster__Code` (voir « Code game master »). Seul l'écran TV ouvert sur le Pi lui-même le reçoit, jamais un écran TV ouvert depuis un autre appareil ([ADR 0006](adr/0006-code-gm-sur-le-kiosque.md)). Quiconque regarde la TV peut le lire : à réserver aux soirées entre amis. Pour le masquer, `GameMaster__ShowCodeOnLocalDisplay=false` dans `partygame.env`, puis `sudo systemctl restart partygame`.
- **Accélération graphique :** en cas d'artefacts à l'image, ajouter `KIOSK_CHROMIUM_FLAGS=--disable-gpu` dans `partygame.env`.

Après un changement de `partygame.env` : `sudo systemctl restart partygame-kiosk`. Journal : `journalctl -u partygame-kiosk -n 50`. Pour retirer le kiosque : `sudo systemctl disable --now partygame-kiosk && sudo rm /etc/systemd/system/partygame-kiosk.service && sudo systemctl enable --now getty@tty1`.

**TV qui rogne les bords.** Régler d'abord la TV elle-même (format « Plein écran », « Just Scan » ou « 1:1 pixel »). À défaut, réduire l'image du Pi par des marges, en pixels, à la fin de l'unique ligne de `/boot/firmware/cmdline.txt` (séparée par une espace), puis redémarrer :

```text
video=HDMI-A-1:margin_left=48,margin_right=48,margin_top=27,margin_bottom=27
```

L'ancien réglage `overscan_*` de `config.txt` n'a plus d'effet avec le pilote graphique actuel de Raspberry Pi OS.

### Mettre à jour

Refaire l'archive et l'installer de la même façon : les binaires sont remplacés, `packs/` devient une copie exacte du dossier `packs/` du PC (un pack retiré du PC est supprimé du Pi, un pack déposé à la main sur le Pi aussi), et `data/`, `logs/` et `partygame.env` sont conservés. Les packs ne sont installés que dans `/opt/partygame/packs`, même si `Packs__Directory` en désigne un autre. Une partie en cours est donc proposée à la reprise après la mise à jour. Les réglages du kiosque et du code GM fixe n'apparaissent en commentaire que dans un `partygame.env` créé par une installation récente : les ajouter à la main dans un fichier plus ancien.

### Réglages

Les réglages locaux (port, adresse annoncée, dossier des packs, fenêtre d'arbitrage du buzzer) se changent dans un seul fichier, commenté :

```bash
sudo nano /etc/partygame/partygame.env
sudo systemctl restart partygame
```

Un réglage `Section:Nom` de ce guide s'y écrit `Section__Nom=valeur`, par exemple `Network__Port=5001`.

### Journal et code GM

```bash
systemctl status partygame          # état du service
journalctl -u partygame -n 50       # dernières lignes du journal
```

Pour ménager la carte SD, le journal de systemd ne reçoit que les avertissements et les erreurs ; le détail est dans les fichiers de `/opt/partygame/logs`. La bannière n'y est pas écrite, puisqu'elle contient le code GM : il est affiché sur l'écran TV du kiosque (voir « Écran TV en kiosque »). Sans kiosque, ou si l'écran TV est ouvert sur un autre appareil, fixer le code par `GameMaster__Code` dans `partygame.env` (voir « Code game master »), ou lancer le serveur à la main dans la session SSH pour le lire :

```bash
sudo systemctl stop partygame
sudo -u partygame /opt/partygame/PartyGame.Server   # Ctrl+C pour l'arrêter
sudo systemctl start partygame
```
