# ADR 0009 — Jeu en équipes

**Statut :** Accepté
**Date :** 2026-12-30

## Contexte

Le jeu en équipes avait été écarté en phase 6. Il est demandé pour certaines soirées, sans retirer le jeu en individuel ni modifier les packs. Trois difficultés se posent : des équipes de tailles inégales, des retardataires, et les modes à buzzer, où plusieurs coéquipiers auraient autant d'essais.

## Décision

Une partie se joue en équipes dès que le GM en a créé une dans le lobby. Sans équipe, rien ne change. Les équipes appartiennent à la partie (`GameState.Teams`), jamais au pack.

### Composition

- De 2 à 6 équipes, au nom unique, qui suit les règles des pseudos. Leur couleur est automatique et toujours accompagnée du nom.
- Le GM crée et supprime les équipes dans le lobby, et les renomme à tout moment. Supprimer une équipe laisse ses joueurs sans équipe.
- Les joueurs choisissent la leur depuis leur téléphone et en changent librement dans le lobby. Un retardataire choisit une seule fois, et ne joue qu'ensuite : d'ici là, les modes l'ignorent et personne ne l'attend.
- Une fois la partie lancée, seul le GM déplace un joueur.
- Le lancement est refusé avec une seule équipe, un joueur sans équipe ou une équipe vide. « Répartir les joueurs restants » complète les plus petites équipes.
- Le retour au lobby conserve les équipes et remet les scores à zéro.

### Scores

- Le score d'une équipe est la somme des points de ses membres actuels et de leur bonus d'effectif. Les deux suivent un joueur déplacé.
- **Multiplicateur d'effectif** : taille de la plus grande équipe ÷ taille de l'équipe du joueur, en comptant tous les inscrits, connectés ou non. Il s'applique au moment où les points sont gagnés, sans effet rétroactif. Le supplément est gardé à part (`Player.TeamBonus`) : le score personnel ne change pas.
- Il ne vaut que dans les modes où chacun répond (quiz, question ouverte, pointage), que désigne `IGameMode.CompensatesTeamSize`. Au buzzer, une équipe nombreuse n'a pas plus de réponses à donner.
- Le GM n'ajuste que les points d'un joueur, sans multiplicateur.

### Buzzer

Une équipe n'a qu'un essai : une mauvaise réponse bloque tous ses membres et les retire de la file. Le blocage est enregistré par équipe : un joueur déplacé suit aussitôt les règles de sa nouvelle équipe.

### Affichage

- La TV et les téléphones donnent le classement des équipes. Le classement individuel reste sur la console du GM. À la fin, la TV nomme aussi le meilleur score individuel.
- Un téléphone reçoit la composition des équipes seulement tant que son joueur peut en choisir une, puis le rang et le score de la sienne.

### Alternatives écartées

- **Moyenne des points par joueur** : un joueur absent ou inactif ferait baisser le score de son équipe, et une bonne réponse rapporterait des points difficiles à lire.
- **Somme sans correction** : l'équipe la plus nombreuse partirait gagnante.
- **Équipes décrites dans le pack** : elles dépendent des invités, pas du contenu.
- **Un téléphone par équipe** : chacun garde le sien, et la reconnexion ne change pas.

## Conséquences

### Bénéfices

- Aucun mode n'a de logique d'équipe, hormis le blocage au buzzer. Un nouveau mode déclare seulement s'il compense les effectifs.
- Les packs existants se jouent en équipes sans modification.

### Coûts et contraintes

- Le score d'une équipe peut dépasser la somme des points visibles de ses joueurs : c'est le bonus d'effectif. Le multiplicateur est affiché pour l'expliquer.
- Sans plafond, un joueur seul contre une grande équipe a un multiplicateur élevé : au GM d'équilibrer.
- Une partie enregistrée avant cette version reprend en individuel.

### Suivi

- CLAUDE.md : architecture, vocabulaire et tableau « Décisions ».
- Documentation de chaque mode, dans `docs/modes/`.
