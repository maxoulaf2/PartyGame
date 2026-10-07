### US-E22-01 — Réseau de repli : routeur de voyage et point d'accès du Pi

**Statut :** À faire

**En tant que** game master
**je veux** un réseau à moi quand le Wi-Fi du lieu ne convient pas
**afin de** jouer quand même dans un lieu dont le Wi-Fi isole les appareils, est trop faible ou est inaccessible

**Critères d'acceptation**
- Étant donné un routeur de voyage relié au Pi en Ethernet, quand le Pi démarre, alors l'adresse des joueurs annoncée est celle du Pi sur ce réseau, et un téléphone connecté au Wi-Fi du routeur rejoint la partie et passe le diagnostic réseau (« Tout est bon »), routeur sans accès à Internet.
- Étant donné le Pi sans réseau utilisable, quand l'opérateur exécute `sudo partygame-hotspot on` (ou active l'option dans `partygame.env`, appliquée au démarrage), alors le Pi crée un Wi-Fi « PartyGame » protégé par un mot de passe, et les téléphones qui s'y connectent rejoignent la partie.
- Étant donné le point d'accès du Pi, quand l'écran TV affiche le QR code, alors il encode l'adresse du Pi sur ce Wi-Fi, et le nom et le mot de passe du Wi-Fi s'affichent sur la TV à côté, pour que les joueurs s'y connectent d'abord.
- Étant donné `sudo partygame-hotspot off`, quand il s'exécute, alors le Pi revient au Wi-Fi qu'il utilisait avant.
- Étant donné le point d'accès du Pi, quand on connecte des téléphones un à un jusqu'à l'échec, alors la limite de clients et la portée sont mesurées et consignées dans `docs/mesures/charge-raspberry-pi.md`, avec le résultat du diagnostic réseau sur au moins un iPhone et un Android.
- Étant donné le guide d'installation, quand on le lit, alors il décrit les trois replis (routeur de voyage, point d'accès du Pi, partage de connexion d'un téléphone) avec leurs limites, et le choix d'un routeur de voyage (critères : sans Internet obligatoire, port Ethernet, isolation des clients désactivable).

**Comportement en cas d'erreur**
Côté opérateur : le script dit en français pourquoi le point d'accès n'a pas pu être créé. Côté joueurs : sans objet, ils ne voient que le Wi-Fi.

**Notes techniques**
- Point d'accès par NetworkManager, présent sur Raspberry Pi OS Bookworm : `nmcli device wifi hotspot ifname wlan0 ssid PartyGame password …`, mode partagé (DHCP inclus, adresse `10.42.0.1`). Aucune dépendance de plus.
- Mot de passe du Wi-Fi tiré au hasard à l'installation et gardé dans `partygame.env`, réglable. Il n'est pas secret vis-à-vis des joueurs : le montrer sur la TV est voulu.
- Affichage du Wi-Fi sur la TV : le serveur ne connaît pas le point d'accès. Le plus simple : `partygame-hotspot` écrit le nom et le mot de passe dans un réglage lu par le serveur (`Network:Hotspot:Ssid`, `Network:Hotspot:Password`), et la projection `Display` du lobby les porte. Information publique : pas de secret, mais test de projection à mettre à jour.
- Le QR code peut encoder le Wi-Fi lui-même (`WIFI:S:…;T:WPA;P:…;;`), reconnu par iOS et Android : un second QR code « Wi-Fi » à côté du QR code de la partie évite de taper le mot de passe. À proposer, pas obligatoire.
- `AddressSelector` préfère l'interface avec passerelle : en point d'accès, il n'y en a pas, mais c'est alors la seule adresse privée active. À couvrir par un test.

**Hors périmètre**
- Un portail captif.
- Le Wi-Fi 5 GHz : le Pi 3 n'en a pas.
- La configuration d'un modèle de routeur précis.
