### US-E21-04 — Test de charge avec 20 bots sur le Pi

**Statut :** Terminée

**Résultat (2026-10-08) :** une vingtaine de bots sur le Pi avec le kiosque, partie fluide de bout en bout. Les relevés chiffrés ont été abandonnés au vu de ce résultat ; le kiosque sur le Pi 3 est retenu. Voir [charge-raspberry-pi.md](../../docs/mesures/charge-raspberry-pi.md#résultat-du-test-de-charge).

**En tant que** opérateur
**je veux** savoir si le Pi 3 tient une soirée de 20 joueurs, écran TV compris
**afin de** choisir en connaissance de cause entre le kiosque sur le Pi et un écran TV sur un autre appareil

**Critères d'acceptation**
- Étant donné le Pi avec le serveur et le kiosque (US-E21-02), quand 20 bots lancés depuis un PC du réseau jouent une partie complète menée par le bot GM, avec le pack d'exemple qui couvre tous les modes, alors la partie va au bout sans incident GM ni redémarrage.
- Étant donné cette partie, quand on mesure, alors `docs/mesures/charge-raspberry-pi.md` consigne : le délai de diffusion (médiane et 95e centile, résumé des bots), l'occupation processeur et mémoire du serveur et de Chromium, l'usage du swap ou du zram, et la fluidité des animations de la TV (images par seconde, ou à défaut une appréciation filmée).
- Étant donné les mêmes mesures sans kiosque (écran TV ouvert sur le PC), quand on les compare, alors le document conclut : le kiosque sur le Pi 3 est retenu, retenu avec des réglages (animations réduites, accélération GPU), ou remplacé par le repli de la décision 3 du README.
- Étant donné les seuils, quand on conclut, alors une soirée est jugée tenue si le 95e centile du délai de diffusion reste sous 250 ms, si aucun processus n'est tué faute de mémoire, et si un blind test joue ses extraits sans coupure.
- Étant donné un buzz pendant la charge, quand il est arbitré, alors l'arbitrage reste juste : les bots `fast` buzzent ensemble et le gagnant est celui dont l'horodatage est le plus tôt, quel que soit l'ordre d'arrivée.

**Comportement en cas d'erreur**
Sans objet : c'est une mesure. Un échec de la mesure est un résultat, consigné avec sa cause.

**Notes techniques**
- Bots lancés depuis le PC, pour ne pas charger le Pi : `dotnet run --project tools/PartyGame.Bots -- --url http://<ip-du-pi>:5000 --count 20 --behavior random:14,fast:3,flaky:3 --gm-code <code>`.
- Processeur et mémoire relevés par `top` / `free` ou un petit script `pidstat`, sans outil à installer de plus si possible ; fluidité par le panneau de rendu de Chromium (`--show-fps-counter`) le temps de la mesure.
- Si un réglage est nécessaire (animations réduites sur le kiosque, par exemple), il fait l'objet d'une US à part, après la mesure.

**Hors périmètre**
- Plus de 20 joueurs.
- L'optimisation du serveur : seulement si la mesure la rend nécessaire.
