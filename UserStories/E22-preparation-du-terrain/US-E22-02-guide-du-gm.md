### US-E22-02 — Guide du GM et checklist d'avant soirée

**Statut :** À faire

**En tant que** game master
**je veux** un guide court et une checklist à suivre en arrivant sur place
**afin de** préparer la soirée en un quart d'heure, et savoir quoi faire si quelque chose cloche, sans connaître le code

**Critères d'acceptation**
- Étant donné `docs/guide-gm.md`, quand le GM le lit, alors il trouve : ce qu'il faut emporter (Pi, alimentation, câble HDMI, carte SD, routeur de voyage, câble Ethernet), la mise en place, la checklist d'avant soirée, le déroulé d'une partie depuis la console et les gestes de secours.
- Étant donné la checklist, quand le GM la suit, alors elle couvre dans l'ordre : brancher le Pi sur la TV, lire le code GM sur la TV, ouvrir la console, lancer le diagnostic réseau sur un iPhone et un Android (et basculer sur le repli si besoin), vérifier le son de la TV avec l'aperçu d'un extrait, vérifier l'horloge par le flash synchronisé, choisir le pack, puis afficher le QR code.
- Étant donné les gestes de secours, quand un problème survient, alors le guide dit quoi faire pour : un téléphone qui ne rejoint pas, la TV sans son, la TV figée ou noire, le Pi qui redémarre (reprise de partie avec le nouveau code), un pack invalide, un incident affiché dans la console.
- Étant donné la checklist, quand le GM veut l'imprimer, alors elle tient sur une page A4, sous forme de cases à cocher, dans `docs/checklist-soiree.md`.
- Étant donné le guide, quand il est relu par quelqu'un qui n'a jamais lancé le jeu, alors il le suit sans aide jusqu'au lobby avec trois téléphones.

**Comportement en cas d'erreur**
Sans objet : c'est de la documentation.

**Notes techniques**
- Renvoyer vers `docs/installation.md` pour tout ce qui relève de l'opérateur (installation, réglages), sans le recopier.
- Le contenu dépend du résultat du test de charge (US-E21-04) : si le kiosque sur le Pi 3 est remplacé, le guide décrit l'écran TV sur un autre appareil.
- Mettre à jour le lien de `docs/installation.md` qui renvoie vers E22, et le README.

**Hors périmètre**
- Le guide de rédaction des packs, qui existe déjà.
- Une version vidéo.
