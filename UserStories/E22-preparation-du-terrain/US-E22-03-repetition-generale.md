### US-E22-03 — Répétition générale

**Statut :** À faire

**En tant que** game master
**je veux** mener une soirée complète avec le Pi comme seul hôte, dans des conditions réalistes
**afin de** vérifier que tout tient avant une vraie soirée, et corriger ce qui ne tient pas

**Critères d'acceptation**
- Étant donné le Pi installé, le guide et la checklist, quand le GM prépare la soirée dans un autre lieu que celui du développement (ou sur un autre réseau), alors il suit la checklist sans aide et note le temps de préparation.
- Étant donné la soirée, quand elle est jouée, alors elle remplit le critère de sortie de la phase 7 : au moins trois modes dont un blind test, au moins un iPhone sous Safari et un Android sous Chrome, une coupure de courant du Pi en cours de partie suivie de la reprise.
- Étant donné la soirée, quand le flash synchronisé est filmé au ralenti sur les téléphones présents, alors la dispersion d'horloge mesurée sur le terrain complète `docs/mesures/dispersion-horloge.md`, ce qui termine US-E13-06.
- Étant donné la soirée terminée, quand on en fait le bilan, alors `docs/mesures/repetition-generale.md` consigne le déroulé, les incidents vus par le GM, les remarques des joueurs, et chaque problème devient une US de correction ou une idée de la roadmap.

**Comportement en cas d'erreur**
Sans objet : c'est une validation. Un problème rencontré est un résultat, consigné.

**Notes techniques**
- Récupérer les logs du Pi (`/opt/partygame/logs/`) après la soirée, pour le bilan.

**Hors périmètre**
- La correction des problèmes trouvés, qui fait l'objet d'US à part.
