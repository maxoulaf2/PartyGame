// Every text shown to players, the TV screen and the game master lives here:
// components never hard-code user-facing strings.
export const fr = {
    app: {
        name: 'PartyGame',
        // The name as the logo shows it, on two lines on a phone: read as the name above.
        logo: {
            first: 'Party',
            second: 'Game',
        },
    },
    connection: {
        // Shown on every page once the server has been out of reach for a few seconds.
        reconnecting: 'Reconnexion…',
    },
    // The progress of the game, the same on every page.
    game: {
        round: 'Manche {number}/{count}',
        // Where the preview of a pack stands, on the TV screen and the console.
        previewPosition: 'Manche {number}/{count} · Étape {step}/{steps}',
        roundEnded: 'Fin de la manche {number}/{count}',
        // Read by screen readers on the introduction of a round: the rule of its mode.
        ruleLabel: 'Règle',
        finished: 'Partie terminée',
        // The ranking shown between two rounds, written by rankText and standingText.
        rankingAfter: 'Classement après la manche {number}',
        // The ranking shown once the last round is over.
        finalRanking: 'Classement final',
        rank: {
            first: '{rank}er',
            other: '{rank}e',
        },
        standing: {
            alone: '{rank} sur {count}',
            tied: '{rank} ex aequo sur {count}',
        },
        // Under the rank alone, which a phone shows large: the end of the standing above.
        standingOf: {
            alone: 'sur {count}',
            tied: 'ex aequo sur {count}',
        },
        // Read by screen readers: the ranked players.
        rankingLabel: 'Classement',
        // Read by screen readers on the TV screen: the steps of the final ranking, then the others.
        podiumLabel: 'Podium',
        // The players who share a step of the podium, `{rank}` written by rankText.
        podiumStepLabel: 'Sur la marche {rank}',
        restLabel: 'Suite du classement',
        // How a player moved since the previous ranking, on the TV screen: an arrow and a number,
        // never colour alone, and a sentence for screen readers.
        rankMove: {
            up: '▲ {count}',
            down: '▼ {count}',
            same: '=',
        },
        rankMoveLabel: {
            up: { zero: 'Même place', one: 'Gagne {count} place', other: 'Gagne {count} places' },
            down: { zero: 'Même place', one: 'Perd {count} place', other: 'Perd {count} places' },
        },
        // The points of a player since the start of the game, in a ranking.
        points: {
            zero: '0 point',
            one: '{count} point',
            other: '{count} points',
        },
    },
    // The buzzer of a phone, by state (see BuzzerState).
    buzzer: {
        closed: 'Attends la question',
        open: 'Buzz !',
        sent: 'Buzz envoyé…',
        won: 'À toi de répondre !',
        lost: 'Un autre joueur a la main',
        queued: 'Attends ton tour',
        blocked: 'Tu ne peux plus buzzer sur cette question',
    },
    // The players who buzzed in the same arbitration window as the one who has the hand, who
    // answer in turn after them.
    buzzerQueue: {
        // On the TV screen and the console, under the player who has the hand.
        next: 'Ensuite : {nicknames}',
        separator: ', puis ',
        // On the phone of a player of the queue, {rank} from 2.
        rank: 'Tu es {rank}e : {nickname} a la main',
    },
    // The teams, on every page that shows them.
    teams: {
        title: 'Équipes',
        size: {
            zero: 'Aucun joueur',
            one: '{count} joueur',
            other: '{count} joueurs',
        },
        // A player named with their team, on the TV screen.
        player: '{nickname} ({team})',
        // Read by screen readers: what the players without a team are listed under.
        without: 'Sans équipe',
        withoutList: 'Sans équipe : {nicknames}',
        separator: ', ',
        // Under the final podium of the teams, once revealed. Ties are all named.
        bestPlayers: 'Meilleur score individuel : {nicknames}, {points}',
    },
    player: {
        waiting: 'Bienvenue ! La partie va bientôt commencer.',
        // Shown during the game when the phone has nothing more precise to show.
        inProgress: 'La partie est en cours : garde un œil sur l’écran !',
        betweenRounds: 'La suite arrive bientôt : garde un œil sur l’écran !',
        // Shown instead of anything interactive while the game master pauses the game.
        paused: 'Pause : la partie reprend bientôt.',
        finished: 'Merci d’avoir joué !',
        // Once the game is finished, under the final rank of a player on the podium.
        podium: 'Bravo, tu es sur le podium !',
        teamPodium: 'Bravo, ton équipe est sur le podium !',
        // In teams: the score of the team, then what the player earned.
        teamScore: '{team} : {points}',
        ownScore: 'Toi : {points}',
        team: {
            choose: 'Choisis ton équipe',
            // To a player who joined during the game: they play once in a team, for good.
            chooseLate: 'Choisis ton équipe pour commencer à jouer',
            change: 'Tu peux encore changer d’équipe.',
            // Read by screen readers next to the mark of the team of the player.
            mine: 'Ton équipe',
        },
        // Once the game is finished, until the TV screen reveals the rank of the player.
        revealing: 'Le classement se dévoile sur l’écran…',
        // Shown to a phone that joined once the game was finished: it has no rank.
        joinedAfterEnd: 'Cette partie vient de se terminer : rendez-vous à la prochaine !',
        // Heads the nickname of the player, shown large below.
        registeredAs: 'Tu es inscrit sous le nom',
        // Shown while a phone that joined before waits to be recognized by the server.
        resuming: 'Retour dans la partie…',
        // Shown instead of the form while the server, restarted, waits for the game master to
        // resume the game or start a new one.
        gamePending: 'La partie va reprendre dans un instant…',
        join: {
            title: 'Choisis ton pseudo',
            label: 'Pseudo',
            submit: 'Rejoindre',
            problems: {
                tooLong: 'Ton pseudo ne peut pas dépasser 16 caractères.',
                invalidCharacters: 'Ton pseudo contient des caractères non autorisés.',
                invalid: 'Ce pseudo n’est pas accepté : de 1 à 16 caractères visibles.',
                taken: 'Ce pseudo est déjà pris : choisis-en un autre.',
                failed: 'L’inscription n’a pas abouti : réessaie.',
            },
        },
        // For a player already registered who changed phone or browser, or lost their place.
        recover: {
            action: 'Se connecter avec un code',
            title: 'Se connecter avec un code',
            label: 'Code de reconnexion',
            hint: 'Demande ton code au maître du jeu.',
            submit: 'Se connecter',
            back: 'Retour',
            problems: {
                unknown:
                    'Ce code ne correspond à aucun joueur : vérifie-le auprès du maître du jeu.',
                failed: 'La connexion n’a pas abouti : réessaie.',
            },
        },
    },
    display: {
        waiting: 'En attente des joueurs…',
        scanToJoin: 'Scannez pour rejoindre la partie',
        typeAddress: 'ou ouvrez cette adresse :',
        qrCodeLabel: 'QR code pour rejoindre la partie',
        // Shown in a corner by the TV screen of the kiosk on the Pi alone (ADR 0006).
        gameMasterCode: 'Code GM : {code}',
        // Shown instead of the QR code when the server knows no address phones can reach.
        joinUnavailable: 'Préparation de la connexion des joueurs…',
        playersJoined: {
            zero: 'En attente des joueurs…',
            one: '{count} joueur inscrit',
            other: '{count} joueurs inscrits',
        },
        playerListLabel: 'Joueurs inscrits',
        // The title of the pack chosen by the game master, shown in the lobby.
        packTitle: 'Au programme : {title}',
        // Read by screen readers next to the icon of a player whose phone is disconnected.
        disconnected: 'déconnecté',
        // Shown during the game when the TV screen has nothing more precise to show.
        inProgress: 'Partie en cours',
        // Shown while the server, restarted, waits for the game master to resume the game.
        resumePending: 'Reprise de la partie…',
        // Under it: the game master, who may not know the network, finds the server there.
        resumePendingAddress: 'Adresse : {url}',
        // Clicked once on the TV screen to let its browser play sound.
        startAudio: 'Démarrer',
        // Over a pack the game master previews before the evening, answers included.
        previewBanner: 'Aperçu',
        // Over the current screen while the game master pauses the game.
        paused: 'Pause',
        // Shown instead of what the TV screen could not render, until the next update.
        continuing: 'La partie continue…',
        // Read by screen readers on the image or the video of a slide without text.
        slide: 'Slide',
        // Shown next to the QR code between two rounds, for late arrivals.
        lateArrivals: 'Pas encore inscrit ? Scannez pour rejoindre',
    },
    gm: {
        waiting: 'Console du game master : connexion en cours…',
        consoleTitle: 'Console du game master',
        code: {
            title: 'Code game master',
            instructions: 'Saisissez le code à 6 chiffres affiché dans la console du serveur.',
            label: 'Code à 6 chiffres',
            submit: 'Valider',
            // Neutral on purpose: says nothing about which digits are wrong.
            invalid: 'Code incorrect',
            expired:
                'Le serveur a redémarré avec un nouveau code : relisez-le dans sa console, puis saisissez-le.',
        },
        playersJoined: {
            zero: 'Aucun joueur inscrit pour l’instant',
            one: '{count} joueur inscrit',
            other: '{count} joueurs inscrits',
        },
        playersConnected: {
            zero: 'aucun connecté',
            one: '{count} connecté',
            other: '{count} connectés',
        },
        playerListLabel: 'Joueurs inscrits',
        // The points of a player since the start of the game, next to their nickname.
        score: {
            zero: '0 point',
            one: '{count} point',
            other: '{count} points',
        },
        address: {
            label: 'Adresse des joueurs',
            // One address the QR code may encode, with the network it belongs to.
            option: '{address} ({origin})',
            // Origin of an address imposed by Network:AdvertisedAddress that no interface holds.
            configured: 'imposée par la configuration',
            hint: 'Le QR code de l’écran TV encode cette adresse : choisissez celle du Wi-Fi des joueurs.',
            none: 'Aucune adresse de réseau local : connectez ce PC au Wi-Fi, puis relancez le serveur.',
            failed: 'Le changement d’adresse n’a pas abouti : réessayez.',
        },
        network: {
            title: 'Diagnostic réseau',
            hint: 'Avant l’arrivée des invités, ouvrez cette page sur un ou deux téléphones : elle vérifie en une vingtaine de secondes qu’ils communiquent bien avec le serveur, sans les inscrire.',
            // Read by screen readers: the QR code of the diagnostic page.
            qrLabel: 'QR code de la page de diagnostic',
            none: 'Aucune adresse de réseau local : la page de diagnostic n’a pas d’adresse à donner.',
            diagnosticsLabel: 'Derniers diagnostics, du plus récent au plus ancien',
            noDiagnostic: 'Aucun diagnostic pour l’instant.',
            // A diagnostic: the device, when it ran, its verdict and its median round trip.
            diagnostic: '{device} à {time} : {verdict}',
            // The kind of device, deduced by the server from the browser.
            devices: {
                IPhone: 'iPhone',
                IPad: 'iPad',
                Android: 'Android',
                Windows: 'PC Windows',
                Mac: 'Mac',
                Linux: 'Linux',
                Other: 'Appareil',
            },
            verdicts: {
                Good: 'tout est bon',
                Reserved: 'utilisable, avec des réserves',
                Problem: 'problème',
            },
            // The connection of a player or of the TV screen, in the list of the players.
            display: 'Écran TV',
            // Next to the TV screen, until someone clicks « Démarrer » on it.
            displayAudioLocked: 'Son de la TV non activé',
            roundTrip: '{value} ms',
            noRoundTrip: '— ms',
            // How far the clock of the device may be from the server: half its round trip.
            clockUncertainty: 'horloge ±{value} ms',
            noClockUncertainty: 'horloge ± — ms',
            transports: {
                WebSockets: 'WebSocket',
                ServerSentEvents: 'connexion de repli (SSE)',
                LongPolling: 'connexion de repli (polling)',
            },
            reconnections: {
                zero: '0 reconnexion',
                one: '{count} reconnexion',
                other: '{count} reconnexions',
            },
            // Marks a poor measure, with the color: never the color alone.
            warning: '⚠',
            // Read by screen readers: what the mark means.
            warningLabel: 'Valeur mauvaise',
        },
        packs: {
            title: 'Pack de la partie',
            directory: 'Dossier des packs : {directory}',
            none: 'Aucun pack trouvé',
            noneHint:
                'Un pack est un sous-dossier qui contient un fichier pack.json. Ajoutez-en un, puis actualisez.',
            listLabel: 'Packs disponibles',
            untitled: 'Pack sans titre',
            folder: 'Dossier {folder}',
            valid: 'Valide',
            invalid: {
                zero: 'Invalide',
                one: 'Invalide : {count} problème',
                other: 'Invalide : {count} problèmes',
            },
            roundCount: {
                zero: 'Aucune manche',
                one: '{count} manche',
                other: '{count} manches',
            },
            // One round of a pack, with the game mode that plays it.
            round: '{title} ({mode})',
            showProblems: 'Voir les problèmes',
            // Where a problem is: the file of the pack, then the JSON path within it, as written.
            location: '{file}, {path}',
            // Above the list of the packs when global.json, at the root of the pack directory, is invalid.
            globalInvalid: 'Réglages globaux (global.json) invalides',
            globalInvalidHint:
                'La partie utilise le titre et les sons embarqués. Corrigez le fichier, puis actualisez.',
            reload: 'Actualiser les packs',
            reloading: 'Actualisation…',
            reloadHint: 'Après avoir modifié un pack sur le disque, actualisez pour le revérifier.',
            reloadFailed: 'L’actualisation n’a pas abouti : réessayez.',
            selectFailed: 'Le choix du pack n’a pas abouti : réessayez.',
            // Once the game is started, its pack is fixed.
            played: 'Pack : {title}',
            // What a value should be, inserted in the message of PackValueTypeInvalid.
            valueTypes: {
                string: 'un texte entre guillemets',
                integer: 'un nombre entier',
                number: 'un nombre',
                boolean: 'true ou false',
                array: 'une liste entre crochets [ ]',
                object: 'un objet entre accolades { }',
                image: 'une image .jpg, .jpeg, .png, .webp ou .gif',
                audio: 'un fichier .mp3',
                video: 'une vidéo .mp4 ou .webm',
            },
            // One message per PackProblemCode, with its parameters between braces. The bounds
            // of a length or a count come as one or both of min and max.
            problems: {
                PackJsonInvalid:
                    'JSON mal formé, ligne {line}, colonne {column} : vérifiez les virgules, guillemets et accolades autour.',
                PackPropertyMissing: 'Propriété obligatoire absente : {property}',
                PackPropertyUnknown: 'Propriété inconnue : {property} (faute de frappe ?)',
                PackValueTypeInvalid: 'Valeur incorrecte : il faut {expected}.',
                PackValueOutOfRange: 'Valeur hors limites : de {min} à {max}',
                PackTextLengthOutOfRange: {
                    between: 'Longueur du texte incorrecte : de {min} à {max} caractères',
                    atLeast: 'Texte trop court : longueur minimale {min}',
                    atMost: 'Texte trop long : longueur maximale {max}',
                },
                PackItemCountOutOfRange: {
                    between: 'Nombre d’éléments incorrect : de {min} à {max}',
                    atLeast: 'Pas assez d’éléments : au moins {min}',
                    atMost: 'Trop d’éléments : au plus {max}',
                },
                PackRoundTypeUnknown: 'Type d’activité inconnu : « {type} »',
                PackMediaPathInvalid:
                    'Chemin de média mal écrit : {media} (séparez les dossiers par /, sans caractère spécial)',
                PackMediaOutsidePack: 'Média hors du dossier du pack : {media}',
                PackMediaTypeUnsupported:
                    'Format de média non pris en charge : {media} (il faut {expected})',
                PackMediaMissing: 'Média introuvable : {media}',
                PackMediaCaseMismatch:
                    'Majuscules et minuscules différentes du fichier : {media} au lieu de {actual}',
                PackMediaUnreadable: 'Fichier MP3 illisible : {media}',
                PackImageUnreadable: 'Image illisible : {media}',
                PackAudioExcerptStartBeyondEnd:
                    'L’extrait commence à {start} s, après la fin du morceau ({duration} s)',
                PackLoadFailed:
                    'Le pack n’a pas pu être chargé à cause d’une erreur inattendue, détaillée dans le journal du serveur.',
                PackArchiveInvalid: 'Fichier zip illisible ou endommagé : recréez le zip du pack.',
                PackArchiveDescriptorMissing:
                    'Aucun pack.json dans le zip : il doit être à la racine du zip, ou dans un unique dossier à sa racine.',
                PackArchiveEntryOutside:
                    'Le zip contient un chemin qui sort du dossier du pack : {entry}',
                PackArchiveTooLarge: 'Le zip dépasse 2 Go une fois décompressé.',
                PackArchiveExtractionFailed:
                    'Le zip n’a pas pu être décompressé sur le serveur : disque plein ou écriture refusée.',
                PackIdConflict:
                    'Un dossier et un zip, ou deux zips, s’appellent tous deux « {id} » : renommez ou retirez l’un d’eux.',
                SlideEmpty: 'Slide vide : donnez-lui une image, une vidéo ou un texte',
                SlideImageAndVideo: 'Slide avec une image et une vidéo : gardez l’une ou l’autre',
                QuestionImageAndImages:
                    'Question avec « image » et « images » : gardez l’un ou l’autre',
                QuizCorrectChoiceMissing:
                    'Question sans bonne réponse : marquez une proposition avec "correct": true',
                QuizCorrectChoiceDuplicated:
                    'Question avec plusieurs bonnes réponses : une seule proposition doit avoir "correct": true',
                QuizChoiceDuplicated: 'Proposition en double : « {choice} »',
                BlindTestPointsMissing:
                    'Aucun morceau ne rapporte de points : donnez des points au titre, ou à l’artiste d’au moins un morceau',
                OpenQuestionAnswerLengthOutOfRange:
                    'Réponse vide ou trop longue : de 1 à {max} caractères (maxLength de la manche)',
                OpenQuestionAnswerEmpty:
                    'Réponse « {answer} » vide une fois la casse, les accents, la ponctuation et l’article initial ignorés',
                OpenQuestionAnswerDuplicated:
                    'Variante « {answer} » en double : elle revient à la réponse attendue ou à une autre variante',
                OpenQuestionAnswerNotNumeric:
                    'Réponse « {answer} » non numérique : une question "numeric" n’accepte que des chiffres',
                TopAnswerLengthOutOfRange: 'Réponse vide ou trop longue : de 1 à {max} caractères',
                TopAnswerDuplicated:
                    'Réponse « {answer} » en double : elle revient à une réponse précédente une fois la casse, les accents et l’article initial ignorés',
            },
        },
        start: {
            action: 'Lancer la partie',
            // Shown while no pack is chosen.
            packRequired: 'Choisissez un pack',
            // Shown while too few players are registered. The minimum is at least 1, never 0.
            minimumPlayers: {
                zero: 'La partie peut être lancée sans joueur.',
                one: 'Il faut au moins {count} joueur inscrit pour lancer la partie.',
                other: 'Il faut au moins {count} joueurs inscrits pour lancer la partie.',
            },
            // Shown while the teams are not ready.
            secondTeamRequired: 'Créez une deuxième équipe, ou supprimez la seule qui existe',
            playersWithoutTeam: 'Joueurs sans équipe : {nicknames}',
            emptyTeams: 'Équipes sans joueur : {teams}',
            confirmTitle: 'Lancer la partie ?',
            confirmMessage: {
                zero: 'La partie commencera sans joueur. Les retardataires pourront encore rejoindre.',
                one: 'La partie commencera avec {count} joueur. Les retardataires pourront encore rejoindre.',
                other: 'La partie commencera avec {count} joueurs. Les retardataires pourront encore rejoindre.',
            },
            confirm: 'Lancer',
            cancel: 'Annuler',
            failed: 'Le lancement n’a pas abouti : réessayez.',
        },
        // Shown during the game when the console has nothing more precise to show.
        inProgress: 'Partie en cours',
        // Offered once the server restarted and found the game it saved before.
        resume: {
            title: 'Partie interrompue',
            intro: 'Le serveur a redémarré et a retrouvé la partie enregistrée. Que voulez-vous faire ?',
            packLabel: 'Pack',
            // The game found was still in its lobby, no pack chosen.
            noPack: 'Aucun pack choisi',
            progressLabel: 'Avancement',
            playersLabel: 'Joueurs',
            savedAtLabel: 'Enregistrée à',
            // Where the game found stopped, the parts joined by « · ».
            progress: {
                lobby: 'Lobby',
                round: 'Manche {number}/{count} · {title}',
                roundEnded: 'Fin de la manche {number}/{count} · {title}',
                step: 'Question {number}/{count}',
                finished: 'Partie terminée',
            },
            players: {
                zero: 'Aucun joueur',
                one: '{count} joueur inscrit',
                other: '{count} joueurs inscrits',
            },
            missingMedia: {
                zero: 'Tous les médias du pack sont présents.',
                one: 'Un média du pack est introuvable : remettez-le à sa place pour pouvoir reprendre la partie.',
                other: '{count} médias du pack sont introuvables : remettez-les à leur place pour pouvoir reprendre la partie.',
            },
            missingMediaLabel: 'Médias introuvables',
            checkAgain: 'Vérifier de nouveau',
            resume: 'Reprendre la partie',
            newGame: 'Nouvelle partie',
            confirmTitle: 'Commencer une nouvelle partie ?',
            confirmMessage:
                'La partie interrompue ne sera pas reprise : les joueurs devront se réinscrire. Elle reste enregistrée dans le fichier previous-game.json du dossier des données.',
            confirm: 'Nouvelle partie',
            cancel: 'Annuler',
            failed: 'La demande n’a pas abouti : réessayez.',
        },
        // Shown instead of the view of the round the console could not render: the rest of the
        // console still works, and the view comes back with the next update.
        roundViewUnavailable: 'Affichage de la manche indisponible',
        // Shown instead of the whole console when it could not render, until the next update.
        consoleUnavailable: 'Console momentanément indisponible : elle revient d’elle-même.',
        nextRound: {
            // The round the game master announces next, with its title from the pack.
            upcoming: 'Manche suivante ({number}/{count}) : {title}',
            action: 'Manche suivante',
            hint: 'Tous les écrans annoncent la manche suivante et rappellent sa règle, avant qu’elle commence.',
            // Once every round to come is withdrawn from the programme.
            finish: 'Classement final',
            finishHint:
                'Plus aucune manche au programme : tous les écrans passent au classement final.',
        },
        // While a round is announced: the game master tells its rule, then starts it.
        // The slides shown full screen on the TV screen before the round is announced.
        slide: {
            position: 'Slide {number}/{count} avant la manche',
            next: 'Slide suivante',
            // On the last slide: the next step is the announcement of the round.
            announce: 'Annoncer la manche',
            skip: 'Passer les slides',
            hint: 'La TV affiche la slide en plein écran, les téléphones attendent.',
            // Read by screen readers on the thumbnail.
            image: 'Image de la slide',
            video: 'Vidéo de la slide',
        },
        // The slides of global.json, shown full screen on the TV screen before the lobby.
        intro: {
            title: 'Introduction',
            position: 'Slide {number}/{count} de l’introduction',
            finish: 'Afficher le lobby',
            skip: 'Passer l’introduction',
            hint: 'La TV affiche la slide en plein écran. Le lobby et son QR code viennent après la dernière.',
            replay: 'Rejouer l’introduction',
            // Next to what waits for the end of the introduction.
            startHint: 'La partie pourra être lancée après l’introduction.',
        },
        startRound: {
            action: 'Commencer la manche',
            hint: 'Prenez le temps d’expliquer la règle : la manche démarre sur tous les écrans dès que vous la commencez.',
        },
        // Offered while the round in progress keeps failing: the server could not handle several
        // of its actions. Players and TV screen see the usual end of round, nothing about it.
        // Outside the lobby, which always shows it: in a corner of the TV screen, over the game.
        joinCode: {
            show: 'Afficher le QR code sur la TV',
            hide: 'Masquer le QR code de la TV',
        },
        ambientSound: "Sons (musique d'attente, jingles et effets sonores sur la TV)",
        skipRound: {
            problem: 'Cette manche rencontre un problème. Passer la manche ?',
            hint: 'Les points déjà gagnés sont conservés, ceux de la question en cours ne sont pas attribués.',
            action: 'Passer la manche',
            confirmTitle: 'Passer la manche ?',
            confirmMessage:
                'La manche se termine tout de suite, sur tous les écrans. Les points déjà gagnés sont conservés, ceux de la question en cours ne sont pas attribués.',
            confirm: 'Passer la manche',
            cancel: 'Annuler',
            failed: 'La manche n’a pas pu être passée : réessayez.',
            // Between two rounds or once the game is finished, on the console alone.
            skipped: 'Manche passée : les points de la question en cours n’ont pas été attribués.',
        },
        // The images of the question in progress, shown one at a time on the TV screen.
        illustration: {
            label: 'Images de la question',
            position: 'Image {number}/{count}',
            // Marks the image the TV screen does not show yet.
            hiddenOnDisplay: 'Pas encore affichée sur la TV',
            current: 'Image en cours',
            next: 'Image suivante',
            showPrevious: 'Image précédente',
            showNext: 'Image suivante',
            showFullScreen: 'Plein écran sur la TV',
            reduce: 'Réduire l’image',
        },
        // The preview of a pack on the TV screen, from the lobby, answers included.
        preview: {
            action: 'Aperçu',
            confirmTitle: 'Aperçu sur la TV ?',
            confirmMessage:
                'Les réponses s’afficheront sur la TV. Les téléphones restent sur le lobby.',
            confirm: 'Afficher l’aperçu',
            cancel: 'Annuler',
            title: 'Aperçu sur la TV : {title}',
            previous: 'Précédente',
            next: 'Suivante',
            roundLabel: 'Manche',
            playExcerpt: 'Écouter l’extrait',
            stop: 'Quitter l’aperçu',
            failed: 'L’aperçu n’a pas pu être piloté : réessayez.',
        },
        pause: {
            pause: 'Pause',
            resume: 'Reprendre',
            // While paused: the controls of the round wait for the game to resume.
            paused: 'Partie en pause : les comptes à rebours et le son sont arrêtés.',
        },
        returnToLobby: {
            action: 'Revenir au lobby',
            hint: 'Les joueurs restent inscrits, leurs scores repartent de zéro.',
            confirmTitle: 'Revenir au lobby ?',
            confirmMessage:
                'La partie en cours s’arrête tout de suite, sur tous les écrans, et les scores sont perdus. Les joueurs restent inscrits pour une nouvelle partie.',
            confirm: 'Revenir au lobby',
            cancel: 'Annuler',
            failed: 'Le retour au lobby n’a pas pu être demandé : réessayez.',
        },
        connected: 'Connecté',
        disconnected: 'Déconnecté',
        // Failures the server recovered from by itself: the game master alone hears of them.
        incidents: {
            // The discreet counter of the header, for the incidents not read yet. Once they are
            // read, « zero » still opens the list.
            counter: {
                zero: 'Incidents',
                one: '{count} incident',
                other: '{count} incidents',
            },
            title: 'Incidents du serveur',
            hint: 'La partie continue : aucun message d’erreur n’est apparu sur les téléphones ni sur l’écran TV.',
            listLabel: 'Incidents, du plus récent au plus ancien',
            markAllRead: 'Tout marquer comme lu',
            close: 'Fermer',
            // When it happened, written by formatTime; then, for a repeated one, how many times.
            at: 'À {time}',
            repeated: '{count} fois, la dernière à {time}',
            // The round in progress when it happened, and the step of the round concerned, if any:
            // a question of a quiz.
            round: 'Manche {number}/{count} : {title}',
            roundStep: 'Manche {number}/{count} : {title}, question {step}',
            outsideRound: 'Hors manche',
            // One message per IncidentCode, {role} taken from `roles`.
            codes: {
                RoundHandlerFailed: 'Une action n’a pas pu être traitée : elle a été ignorée.',
                ProjectionFailed:
                    'L’affichage {role} n’a pas pu être mis à jour : il garde l’état précédent.',
                EffectFailed: 'Une opération a échoué après une action : la partie continue.',
                DisplayViewFailed:
                    'L’écran TV n’a pas pu afficher la manche : il montre un écran d’attente jusqu’à la prochaine mise à jour.',
                DisplayMediaFailed:
                    'L’écran TV n’a pas pu charger une image ou un son : le public n’en voit rien.',
                SavedGameUnreadable:
                    'La partie enregistrée avant le redémarrage du serveur n’a pas pu être relue : une nouvelle partie a commencé et les joueurs doivent se réinscrire. Le fichier a été mis de côté dans le dossier des données.',
                PersistenceFailed:
                    'La partie n’a pas pu être enregistrée sur le disque : elle continue, mais ne pourrait pas reprendre après un arrêt du serveur. Ce message disparaît dès que l’enregistrement fonctionne de nouveau.',
            },
            roles: {
                Player: 'des téléphones',
                Display: 'de l’écran TV',
                GameMaster: 'de la console',
            },
        },
        // Next to each player: the code they type to join again from another phone or browser.
        reconnectionCode: 'Code {code}',
        rename: {
            action: 'Renommer',
            // Read by screen readers: several « Renommer » buttons must be told apart.
            actionFor: 'Renommer {nickname}',
            label: 'Nouveau pseudo de {nickname}',
            submit: 'Valider',
            cancel: 'Annuler',
            problems: {
                tooLong: 'Le pseudo ne peut pas dépasser 16 caractères.',
                invalidCharacters: 'Le pseudo contient des caractères non autorisés.',
                invalid: 'Ce pseudo n’est pas accepté : de 1 à 16 caractères visibles.',
                taken: 'Ce pseudo est déjà pris par un autre joueur.',
                unknown: 'Ce joueur est introuvable.',
                failed: 'Le renommage n’a pas abouti : réessayez.',
            },
        },
        teams: {
            hint: 'Facultatif : sans équipe, chacun joue pour soi.',
            create: 'Créer une équipe',
            createLabel: 'Nom de la nouvelle équipe',
            renameLabel: 'Nouveau nom de l’équipe {team}',
            // Read by screen readers: the buttons of each team must be told apart.
            renameFor: 'Renommer l’équipe {team}',
            delete: 'Supprimer',
            deleteFor: 'Supprimer l’équipe {team}',
            distribute: 'Répartir les joueurs restants',
            // The team of a player, in the list of the players.
            selectFor: 'Équipe de {nickname}',
            moveTitle: 'Déplacer {nickname} dans l’équipe {team} ?',
            moveMessage:
                'Ses points le suivent : le score des deux équipes va changer sur tous les écrans.',
            move: 'Déplacer',
            cancel: 'Annuler',
            individualRanking: 'Classement individuel',
            problems: {
                tooLong: 'Le nom ne peut pas dépasser 16 caractères.',
                invalidCharacters: 'Le nom contient des caractères non autorisés.',
                invalid: 'Ce nom n’est pas accepté : de 1 à 16 caractères visibles.',
                taken: 'Ce nom est déjà pris par une autre équipe.',
                tooMany: 'Le nombre maximal d’équipes est atteint.',
                unknown: 'Cette équipe est introuvable.',
                failed: 'Le nom n’a pas pu être enregistré : réessayez.',
            },
        },
        // Lobby only: once the game is started, rounds and scores refer to every player.
        removePlayer: {
            action: 'Retirer',
            // Read by screen readers: several « Retirer » buttons must be told apart.
            actionFor: 'Retirer {nickname}',
            confirmTitle: 'Retirer {nickname} ?',
            confirmMessage:
                'Le joueur disparaît de la liste et de la TV. Son téléphone revient à l’inscription : il pourra rejoindre à nouveau.',
            confirm: 'Retirer',
            cancel: 'Annuler',
            failed: 'Le retrait n’a pas pu être demandé : réessayez.',
        },
        // The programme of the rounds, once the game is started: the TV and the phones never see it.
        schedule: {
            title: 'Programme',
            status: {
                Played: 'Jouée',
                Skipped: 'Passée',
                Current: 'Actuelle',
                Upcoming: 'À venir',
                Withdrawn: 'Retirée',
            },
            up: 'Monter',
            down: 'Descendre',
            withdraw: 'Retirer',
            putBack: 'Remettre',
            // Read by screen readers: the buttons of each round must be told apart.
            upFor: 'Monter {title}',
            downFor: 'Descendre {title}',
            withdrawFor: 'Retirer {title}',
            putBackFor: 'Remettre {title}',
        },
        adjustScore: {
            action: 'Modifier le score',
            // Read by screen readers: several « Modifier le score » buttons must be told apart.
            actionFor: 'Modifier le score de {nickname}',
            legend: 'Score de {nickname}',
            modes: {
                add: 'Ajouter',
                remove: 'Retirer',
                set: 'Nouveau total',
            },
            amount: 'Points',
            // Shown before confirmation: the total the console sees, and the one it asks for.
            preview: '{old} → {new} points',
            negative: 'Le score ne peut pas être négatif.',
            submit: 'Confirmer',
            cancel: 'Annuler',
        },
    },
    // The page /diagnostic/, opened on a phone by the game master on arrival at the venue.
    diagnostic: {
        title: 'Diagnostic réseau',
        intro: 'Ce test vérifie en une vingtaine de secondes que ce téléphone communique bien avec le serveur. Gardez la page ouverte et l’écran allumé.',
        steps: {
            connecting: 'Connexion au serveur…',
            roundTrips: 'Mesure du temps de réponse…',
            stability: 'Vérification de la stabilité ({seconds} s)…',
            download: 'Mesure du débit…',
        },
        // The verdict, with a symbol: never the color alone.
        verdicts: {
            Good: '✓ Tout est bon',
            Reserved: '⚠ Utilisable, avec des réserves',
            Problem: '✕ Problème',
        },
        // One advice per measure in default.
        advice: {
            unreachable:
                'Le téléphone n’arrive pas à joindre le serveur : vérifiez qu’il est connecté au même Wi-Fi que le serveur, et que le serveur est bien lancé.',
            roundTripHigh:
                'Le serveur répond lentement : le buzzer pourrait être moins précis. Rapprochez-vous du point d’accès Wi-Fi.',
            roundTripTooHigh:
                'Le serveur répond bien trop lentement pour jouer : rapprochez-vous du point d’accès Wi-Fi, ou essayez un autre réseau.',
            losses: 'Des messages se perdent : le Wi-Fi est instable à cet endroit. Rapprochez-vous du point d’accès.',
            reconnections:
                'La connexion a été coupée pendant le test : le Wi-Fi est instable, ou le téléphone a changé de réseau.',
            fallbackTransport:
                'La connexion passe par un mode de repli plus lent : un pare-feu ou un proxy bloque peut-être les WebSockets.',
            otherNetwork:
                'Ce téléphone passe par un autre réseau que le serveur : réseau invité ? Connectez-le au même Wi-Fi que le serveur.',
            slowDownload: 'Le débit est faible : les images pourraient s’afficher lentement.',
            downloadFailed:
                'Le téléchargement de test a échoué : les images pourraient ne pas s’afficher.',
        },
        measuresLabel: 'Mesures',
        transport: 'Connexion',
        transports: {
            WebSockets: 'WebSocket',
            ServerSentEvents: 'Mode de repli (SSE)',
            LongPolling: 'Mode de repli (polling)',
        },
        unreachable: 'Serveur injoignable',
        roundTrip: 'Temps de réponse',
        roundTripValue: 'médiane {median} ms · max {max} ms · gigue {jitter} ms',
        stability: 'Stabilité',
        lost: {
            zero: 'aucune perte',
            one: '{count} perte',
            other: '{count} pertes',
        },
        stabilityValue: '{lost} sur {pings} · {reconnections}',
        reconnections: {
            zero: 'aucune coupure',
            one: '{count} coupure',
            other: '{count} coupures',
        },
        throughput: 'Débit',
        throughputValue: '{value} Mbit/s',
        network: 'Réseau',
        networks: {
            same: 'Même réseau que le serveur',
            other: 'Autre réseau que le serveur',
            unknown: 'Non déterminé',
        },
        notMeasured: 'Non mesuré',
        retry: 'Relancer le test',
        // The clock of the phone, estimated from the server: what the buzzer relies on.
        clock: {
            title: 'Horloge',
            syncing: 'Synchronisation de l’horloge avec le serveur…',
            failed: 'L’horloge n’a pas pu être synchronisée avec le serveur : le flash synchronisé n’est pas disponible. Relancez le test.',
            value: 'aller-retour {roundTrip} ms · incertitude ±{uncertainty} ms',
        },
        flash: {
            start: 'Flash synchronisé',
            hint: 'Posez plusieurs téléphones côte à côte et lancez le flash sur chacun : ils clignotent ensemble à chaque seconde si leurs horloges sont bien alignées.',
            stop: 'Touchez l’écran pour arrêter',
        },
    },
    // The texts of each game mode, under the type of its rounds. `name` and `rule` are shown when
    // one of its rounds is announced, and the name in the list of the packs; the registry checks
    // that every mode has them.
    modes: {
        quiz: {
            name: 'Quiz QCM',
            rule: 'Lisez la question et ses propositions sur l’écran, puis touchez la bonne lettre sur votre téléphone avant la fin du compte à rebours. Un seul choix, définitif.',
            question: 'Question {number}/{count}',
            // Read by screen readers: the choices of the question, each with its letter.
            choicesLabel: 'Propositions',
            // Shown once the countdown locked the answers.
            timeUp: 'Temps écoulé',
            // Shown instead of « Temps écoulé » once everybody answered, which locks the answers early.
            allAnswered: 'Tous les joueurs ont répondu',
            // Read by screen readers before the seconds left to answer.
            timeLeft: 'Temps restant',
            // How many of the players taking part answered, never what.
            answered: 'Réponses : {answered} / {participants}',
            // Marks the correct choice, next to an icon: never told by the color alone.
            correct: 'Bonne réponse',
            // A player taking part who did not choose before the answers were locked.
            noAnswer: 'Pas de réponse',
            // The points a player earned with the question revealed, 0 included, written by formatNumber.
            pointsEarned: '+{points}',
            // How many players chose a choice.
            choiceAnswers: {
                zero: 'aucune réponse',
                one: '{count} réponse',
                other: '{count} réponses',
            },
            display: {
                // Shown large while the game master reads out the question, before showing it.
                upcoming: 'Question {number}',
                // Under it, while the buzzer is open and the game master reads the question aloud.
                listen: 'Buzzers ouverts : écoutez bien !',
                // Read by screen readers: the packs describe no image.
                imageLabel: 'Illustration de la question',
                // Read by screen readers: the players who chose a choice, once revealed.
                choicePlayersLabel: 'Joueurs ayant choisi {letter}',
                // Heads the players taking part who did not answer, once revealed.
                unanswered: 'Sans réponse',
            },
            player: {
                // Read by screen readers: the buttons show a shape and a letter only.
                choiceLabel: 'Proposition {letter}',
                // The choice is sent, not confirmed by the server yet.
                pending: 'Envoi de ta réponse…',
                recorded: 'Réponse enregistrée',
                // Under the pad while the player may still choose: the question is read on the TV.
                choose: 'Regarde l’écran et choisis !',
                // For a player who joined once the answers were open.
                nextQuestion: 'Tu joueras à la question suivante',
                // What the reveal tells the player, one per QuizVerdict.
                verdicts: {
                    Correct: 'Bonne réponse !',
                    Wrong: 'Raté',
                    NoAnswer: 'Pas de réponse',
                },
                // Heads the correct choice once revealed, unless the player chose it.
                correctChoice: 'La bonne réponse',
                // The points of the player since the start of the game, under those of the question.
                score: {
                    zero: 'Total : 0 point',
                    one: 'Total : {count} point',
                    other: 'Total : {count} points',
                },
            },
            gm: {
                // The game master shows on the TV screen what they just read out: the question, then
                // each choice in turn, which the players may choose at once. The last one starts the
                // countdown.
                showQuestion: 'Afficher la question',
                showChoice: 'Afficher la proposition {letter}',
                showAll: 'Tout afficher',
                // Marks the question, or a choice, the TV screen does not show yet.
                hiddenOnDisplay: 'Pas encore affichée sur la TV',
                revealAnswer: 'Révéler',
                skipQuestion: 'Passer la question',
                // Asked before skipping: the answers received and the question are lost.
                skipConfirm: {
                    title: 'Passer la question {number} ?',
                    message:
                        'Les réponses reçues seront ignorées et personne ne marquera de point sur cette question. La question suivante s’affichera sur tous les écrans.',
                    // When the question skipped is the last one of the round.
                    lastMessage:
                        'Les réponses reçues seront ignorées et personne ne marquera de point sur cette question. C’est la dernière question : la manche se terminera.',
                    confirm: 'Passer',
                    cancel: 'Annuler',
                },
                nextQuestion: 'Question suivante',
                // Replaces « Question suivante » once the last question of the round is revealed.
                endRound: 'Terminer la manche',
                answersLabel: 'Réponses des joueurs',
                // A player taking part who has not chosen while the answers are open.
                waitingAnswer: 'Pas encore de réponse',
            },
        },
        buzzer: {
            name: 'Questions buzzer',
            rule: 'Buzzez sur votre téléphone dès que vous connaissez la réponse, puis donnez-la à voix haute. Le plus rapide a la main, et une mauvaise réponse vous bloque pour la question.',
            question: 'Question {number}/{count}',
            // The player who has the hand, on every screen but their own phone.
            hasHand: '{nickname} a la main',
            // On the phones, in teams: a wrong answer blocks every teammate.
            teamBuzzer: { blocked: 'Ton équipe ne peut plus buzzer sur cette question' },
            // Once revealed, the player whose answer the game master judged correct.
            foundBy: '{nickname} a trouvé !',
            // Once revealed, when nobody found.
            nobodyFound: 'Personne n’a trouvé',
            display: {
                // Shown large until the game master asks the question.
                upcoming: 'Question {number}',
                // Under it, while the buzzer is open and the game master reads the question aloud.
                listen: 'Buzzers ouverts : écoutez bien !',
                // Read by screen readers: the packs describe no image.
                imageLabel: 'Illustration de la question',
                // Heads the expected answer once revealed.
                answer: 'Réponse : {answer}',
            },
            player: {
                // The points the player earned with the question revealed, 0 included, written by formatNumber.
                pointsEarned: '+{points}',
                // The points of the player since the start of the game, under those of the question.
                score: {
                    zero: 'Total : 0 point',
                    one: 'Total : {count} point',
                    other: 'Total : {count} points',
                },
            },
            gm: {
                // Shows the question on the TV screen and opens the buzzer on every phone.
                askQuestion: 'Poser la question',
                // Opens the buzzer while the TV screen keeps the question hidden, for it to be read aloud.
                openHidden: 'Ouvrir le buzzer sans afficher',
                // Shows on the TV screen the question asked hidden.
                showQuestion: 'Afficher la question',
                // Marks the question the TV screen does not show yet.
                hiddenOnDisplay: 'Pas encore affichée sur la TV',
                answer: 'Réponse attendue : {answer}',
                waitingBuzz: 'Buzzer ouvert : en attente d’un buzz',
                // The game master judges the answer the player who has the hand gave out loud.
                correct: 'Bonne réponse',
                wrong: 'Mauvaise réponse',
                // Once every connected player is blocked: only the reveal remains.
                allBlocked: 'Tous les joueurs sont bloqués',
                // Reveals the answer without points, whoever has the hand.
                revealAnswer: 'Révéler la réponse',
                nextQuestion: 'Question suivante',
                // Replaces « Question suivante » once the last question of the round is revealed.
                endRound: 'Terminer la manche',
            },
        },
        blindtest: {
            name: 'Blind test',
            rule: 'Écoutez l’extrait et buzzez dès que vous reconnaissez le morceau, puis donnez le titre et l’artiste à voix haute. Chacun rapporte ses points, et vous n’avez qu’un buzz par extrait.',
            track: 'Extrait {number} / {count}',
            // The player who has the hand, on every screen but their own phone.
            hasHand: '{nickname} a la main',
            // What was found already, on the TV screen and the console: never the answer itself.
            titleFoundBy: 'Titre trouvé par {nickname}',
            artistFoundBy: 'Artiste trouvé par {nickname}',
            // The buzzer of a phone, where it differs from the questions (see fr.buzzer).
            buzzer: {
                closed: 'Attends la musique',
                blocked: 'Bloqué pour cet extrait',
            },
            // In teams, the whole team is blocked.
            teamBuzzer: {
                closed: 'Attends la musique',
                blocked: 'Ton équipe est bloquée pour cet extrait',
            },
            // On the phone of a player once judged, without the points until the reveal.
            found: {
                title: 'Tu as trouvé le titre !',
                artist: 'Tu as trouvé l’artiste !',
                both: 'Tu as trouvé le titre et l’artiste !',
            },
            // Once revealed, when nobody found anything.
            nobodyFound: 'Personne n’a trouvé',
            display: {
                // Under the number of the track, until the game master plays it.
                ready: 'Prêts ?',
                // Under it, while the music plays.
                listen: 'Buzzers ouverts : écoutez bien !',
                // Under the title revealed.
                artist: 'par {artist}',
                // Read by screen readers: the packs describe no image.
                imageLabel: 'Visuel du morceau',
            },
            player: {
                // The points the player earned with the track revealed, 0 included, written by formatNumber.
                pointsEarned: '+{points}',
                // The points of the player since the start of the game, under those of the track.
                score: {
                    zero: 'Total : 0 point',
                    one: 'Total : {count} point',
                    other: 'Total : {count} points',
                },
            },
            gm: {
                // Before the title and the artist, which only the console shows.
                title: 'Titre : {title}',
                artist: 'Artiste : {artist}',
                // For a track played on its title only.
                noArtist: 'Pas d’artiste à trouver',
                // Plays the excerpt on the TV screen and opens the buzzer on every phone.
                play: 'Lancer l’extrait',
                waitingBuzz: 'Musique en cours : en attente d’un buzz',
                // The judgment of the answer given out loud, ticked then sent with « Valider ».
                judge: 'Réponse du joueur',
                titleFound: 'Titre trouvé',
                artistFound: 'Artiste trouvé',
                nothingFound: 'Rien de bon',
                validate: 'Valider',
                // Stops the music and shows the track on the TV screen, whoever has the hand.
                revealAnswer: 'Révéler la réponse',
                nextTrack: 'Extrait suivant',
                // Replaces « Extrait suivant » once the last track of the round is revealed.
                endRound: 'Terminer la manche',
                skipTrack: 'Passer l’extrait',
                // Asked before skipping: the track earns nobody any point.
                skipConfirm: {
                    title: 'Passer l’extrait {number} ?',
                    message:
                        'Personne ne marquera de point sur ce morceau. L’extrait suivant s’annoncera sur tous les écrans.',
                    // When the track skipped is the last one of the round.
                    lastMessage:
                        'Personne ne marquera de point sur ce morceau. C’est le dernier extrait : la manche se terminera.',
                    confirm: 'Passer',
                    cancel: 'Annuler',
                },
            },
        },
        openquestion: {
            name: 'Question ouverte',
            rule: 'Tapez votre réponse sur votre téléphone avant la fin du compte à rebours. Une seule réponse, sans retour en arrière : les petites fautes de frappe sont pardonnées.',
            question: 'Question {number}/{count}',
            // Shown once the countdown locked the answers.
            timeUp: 'Temps écoulé',
            // Shown instead of « Temps écoulé » once everybody answered, which locks the answers early.
            allAnswered: 'Tous les joueurs ont répondu',
            // Read by screen readers before the seconds left to answer.
            timeLeft: 'Temps restant',
            // How many of the players taking part answered, never what.
            answered: 'Réponses : {answered} / {participants}',
            // The points a player earned with the question revealed, 0 included, written by formatNumber.
            pointsEarned: '+{points}',
            display: {
                // Shown large while the game master reads out the question, before showing it.
                upcoming: 'Question {number}',
                // Read by screen readers: the packs describe no image.
                imageLabel: 'Illustration de la question',
                // Once the answers are locked, until their reveal.
                checking: 'Le game master vérifie les réponses',
                // Heads the expected answer, once revealed.
                expectedAnswer: 'La bonne réponse',
                // Read by screen readers: the answers received once revealed, with their authors.
                answersLabel: 'Réponses des joueurs',
                // Read by screen readers: the icon of each answer revealed.
                right: 'Bonne réponse',
                wrong: 'Mauvaise réponse',
                // Heads the players taking part who did not answer, once revealed.
                unanswered: 'Sans réponse',
                // Read by screen readers: the players taking part, until the reveal.
                participantsLabel: 'Joueurs de la question',
                // How long a player took to answer, written by formatSeconds.
                answerTime: '{seconds} s',
                // Read by screen readers: the mark of a player who answered, or not yet.
                answeredMark: 'A répondu',
                waitingMark: 'Pas encore répondu',
            },
            player: {
                // Labels the field the answer is typed in.
                answerLabel: 'Ta réponse',
                // Before the game master shows the question on the TV screen.
                send: 'Envoyer',
                // The answer is sent, not confirmed by the server yet.
                pending: 'Envoi de ta réponse…',
                recorded: 'Réponse enregistrée',
                // For a player who joined once the answers were open.
                nextQuestion: 'Tu joueras à la question suivante',
                // What the reveal tells the player, one per OpenQuestionVerdict.
                verdicts: {
                    Correct: 'Bonne réponse !',
                    Wrong: 'Raté',
                    NoAnswer: 'Pas de réponse',
                },
                // Under the verdict, once revealed.
                expectedAnswer: 'La bonne réponse : {answer}',
                // The points of the player since the start of the game, under those of the question.
                score: {
                    zero: 'Total : 0 point',
                    one: 'Total : {count} point',
                    other: 'Total : {count} points',
                },
            },
            gm: {
                // Shows the question on the TV screen, which opens the answers and starts the countdown.
                showQuestion: 'Afficher la question',
                // Marks the question while the TV screen does not show it yet.
                hiddenOnDisplay: 'Pas encore affichée sur la TV',
                // Heads the expected answer, as the pack writes it.
                expectedAnswer: 'Réponse attendue : {answer}',
                // Heads the other answers the pack accepts.
                acceptedAnswers: 'Aussi acceptées : {answers}',
                answersLabel: 'Réponses des joueurs',
                // A player taking part who has not answered while the answers are open.
                waitingAnswer: 'Pas encore de réponse',
                // Lists the participants who did not answer, once the answers are locked.
                withoutAnswer: 'Sans réponse : {nicknames}',
                // Labels the answers grouped and pre-classified by the server, to judge in one go.
                groupsLabel: 'Réponses à valider',
                // How the server pre-classified each answer: the accepted ones start checked.
                categories: {
                    Accepted: 'Acceptée',
                    ToCheck: 'À vérifier',
                    Rejected: 'Refusée',
                },
                // Sends the judgment of every answer checked or not, in one go.
                validate: 'Valider',
                // Once judged, reveals the answers on every screen and awards the points.
                revealAnswer: 'Révéler',
                nextQuestion: 'Question suivante',
                // Replaces « Question suivante » once the last question of the round is revealed.
                endRound: 'Terminer la manche',
                // Once judged, the verdict of each answer.
                right: 'Bonne réponse',
                wrong: 'Mauvaise réponse',
                skipQuestion: 'Passer la question',
                // Asked before skipping: the answers received and the question are lost.
                skipConfirm: {
                    title: 'Passer la question {number} ?',
                    message:
                        'Les réponses reçues seront ignorées et personne ne marquera de point sur cette question. La question suivante s’affichera sur tous les écrans.',
                    // When the question skipped is the last one of the round.
                    lastMessage:
                        'Les réponses reçues seront ignorées et personne ne marquera de point sur cette question. C’est la dernière question : la manche se terminera.',
                    confirm: 'Passer',
                    cancel: 'Annuler',
                },
            },
        },
        top: {
            name: 'Top',
            rule: 'Retrouvez les réponses du classement affiché sur la TV : buzzez, puis donnez une réponse à voix haute. Plus elle est haut dans le classement, plus elle rapporte. Une réponse absente vous bloque quelques secondes.',
            question: 'Question {number}/{count}',
            // The player who has the hand, on every screen but their own phone.
            hasHand: '{nickname} a la main',
            // The points an answer of the ranking earns, written by formatNumber.
            points: '{points} pts',
            display: {
                // Shown large until the game master asks the question.
                upcoming: 'Question {number}',
                // An answer of the ranking still hidden.
                hidden: '???',
                // Read by screen readers: the packs describe no image.
                imageLabel: 'Illustration de la question',
                // Read by screen readers before the ranking.
                rankingLabel: 'Classement',
            },
            // The buzzer of a phone, where it differs from the questions (see fr.buzzer).
            buzzer: {
                blocked: 'Pas dans la liste : patiente…',
            },
            // In teams, the whole team is blocked.
            teamBuzzer: {
                blocked: 'Pas dans la liste : ton équipe patiente…',
            },
            player: {
                // Read by screen readers before the seconds left to the penalty.
                blockedLeft: 'Secondes avant de pouvoir rebuzzer',
            },
            gm: {
                // Shows the question on the TV screen and opens the buzzer on every phone.
                askQuestion: 'Poser la question',
                waitingBuzz: 'Buzzer ouvert : en attente d’un buzz',
                // Above the ranking, while a player has the hand: touching an answer reveals it.
                pickAnswer: 'Touchez la réponse donnée :',
                // The answer given is not in the ranking, or is revealed already.
                notInList: 'Pas dans la liste',
                // Marks an answer found, or revealed by the game master.
                foundBy: 'Trouvée par {nickname}',
                revealedRest: 'Révélée',
                // Reveals the answers nobody found, without points.
                revealRest: 'Révéler le reste',
                nextQuestion: 'Question suivante',
                // Replaces « Question suivante » once the last question of the round is revealed.
                endRound: 'Terminer la manche',
                skipQuestion: 'Passer la question',
                // Asked before skipping: the hidden answers stay hidden.
                skipConfirm: {
                    title: 'Passer la question {number} ?',
                    message:
                        'Les réponses cachées ne seront pas révélées, et les points déjà gagnés sont conservés. La question suivante sera annoncée sur tous les écrans.',
                    // When the question skipped is the last one of the round.
                    lastMessage:
                        'Les réponses cachées ne seront pas révélées, et les points déjà gagnés sont conservés. C’est la dernière question : la manche se terminera.',
                    confirm: 'Passer',
                    cancel: 'Annuler',
                },
            },
        },
        pinpoint: {
            name: 'Pointage',
            rule: 'Une image s’affiche sur votre téléphone. Touchez l’endroit décrit sur la TV, ajustez votre repère, puis validez. Le plus proche marque le plus de points.',
            question: 'Question {number}/{count}',
            // Shown once the countdown locked the markers.
            timeUp: 'Temps écoulé',
            // Shown instead of « Temps écoulé » once everybody confirmed, which locks the markers early.
            allConfirmed: 'Tous les joueurs ont validé',
            // Read by screen readers before the seconds left to put a marker.
            timeLeft: 'Temps restant',
            // How many of the players taking part confirmed their marker, never where.
            confirmed: 'Repères validés : {confirmed} / {participants}',
            // The points a player earned with the question revealed, 0 included, written by formatNumber.
            pointsEarned: '+{points}',
            // While the image is on its way, asked for again when it fails.
            loading: 'Chargement de l’image…',
            // Read by screen readers: the packs describe no image.
            imageLabel: 'Image de la question',
            targetLabel: 'L’endroit à trouver',
            display: {
                // Shown large before the game master shows the image.
                upcoming: 'Question {number}',
                // In place of the clue, until the game master shows it.
                observe: 'Observez bien l’image…',
                // Read by screen readers: the players, the closest first.
                resultsLabel: 'Du plus proche au plus loin',
                // Heads the players taking part who put no marker, once revealed.
                withoutMarker: 'Sans repère :',
            },
            player: {
                // Before the image shows.
                lookAtDisplay: 'Regarde la TV',
                // While the image shows without its clue.
                observe: 'Observe l’image, l’indication arrive sur la TV',
                // Read by screen readers: the image, which a finger puts the marker on.
                surfaceLabel: 'Image où poser ton repère',
                // On the button, until a marker is put.
                touchImage: 'Touche l’image',
                confirm: 'Valider',
                // Shows the whole image again, once zoomed.
                wholeImage: 'Image entière',
                // The marker is confirmed, and the server does not know it yet.
                pending: 'Envoi de ton repère…',
                recorded: 'Repère validé',
                // The countdown ended before the player confirmed their marker: it counts all the same.
                kept: 'Temps écoulé : ton repère compte',
                // For a player who joined once the clue was shown.
                nextQuestion: 'Tu joueras à la question suivante',
                // The points of the player since the start of the game, beside those of the question.
                score: {
                    zero: 'Total : 0 point',
                    one: 'Total : {count} point',
                    other: 'Total : {count} points',
                },
            },
            gm: {
                showImage: 'Afficher l’image',
                // Shows the clue on the TV screen, which starts the countdown.
                showClue: 'Afficher l’indication',
                reveal: 'Révéler',
                nextQuestion: 'Question suivante',
                // Replaces « Question suivante » once the last question of the round is revealed.
                endRound: 'Terminer la manche',
                // What the players do not see yet.
                nothingShown: 'Ni l’image ni l’indication ne sont affichées',
                clueHidden: 'L’image est affichée, pas encore l’indication',
                markersLabel: 'Repères des joueurs',
                // Where each player stands.
                noMarker: 'Pas de repère',
                markerPlaced: 'Repère posé',
                markerConfirmed: 'Validé',
                skipQuestion: 'Passer la question',
                skipConfirm: {
                    title: 'Passer la question {number} ?',
                    message:
                        'Les repères posés seront ignorés et personne ne marquera de point sur cette question. La question suivante sera annoncée sur tous les écrans.',
                    // When the question skipped is the last one of the round.
                    lastMessage:
                        'Les repères posés seront ignorés et personne ne marquera de point sur cette question. C’est la dernière question : la manche se terminera.',
                    confirm: 'Passer',
                    cancel: 'Annuler',
                },
            },
        },
    },
} as const;
