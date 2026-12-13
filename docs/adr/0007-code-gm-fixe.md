# ADR 0007 — Code GM fixe par configuration

**Statut :** Accepté
**Date :** 2026-12-13

## Contexte

Le code GM protège la console du game master : n'importe qui sur le réseau peut ouvrir `/gm/`. Il est tiré au hasard à chaque démarrage (E02, décision 3). Une valeur fixe peut déjà être imposée par `GameMaster:Code`, mais la documentation la réserve au développement et aux tests E2E. L'ADR 0006 a écarté un code fixe sur le Pi, au motif qu'un code qui ne change jamais finit par être connu des habitués.

À l'usage, le tirage à chaque démarrage gêne : après un redémarrage ou une reprise sur crash, le code mémorisé sur le téléphone du GM ne vaut plus, et il faut relire le nouveau code dans la console du PC, que le GM n'a pas forcément sous les yeux.

## Décision

Un code fixe imposé par `GameMaster:Code` est un usage normal, en soirée comme en développement.

- Le format ne change pas : exactement 6 chiffres, sinon le serveur refuse de démarrer.
- Sans code configuré, le serveur tire toujours un code au hasard à chaque démarrage.
- Sur le PC, le code se règle par la variable d'environnement utilisateur `GameMaster__Code`, que `start.ps1` transmet au serveur. Sur le Pi, il se règle dans `/etc/partygame/partygame.env`, dont le modèle contient la ligne en commentaire.
- Le serveur n'écarte pas les codes faibles (`123456`, `000000`) : la documentation déconseille de les utiliser.
- L'affichage sur l'écran TV du kiosque (ADR 0006) est indépendant : il montre le code, qu'il soit fixe ou tiré au hasard.

### Alternatives écartées

- **Code obligatoire, sans tirage au hasard :** le premier lancement exigerait une configuration avant même d'avoir essayé le jeu.
- **Code en dur dans le code source :** il serait public, avec le dépôt et l'archive du Pi.
- **Fichier dédié lu par `start.ps1` :** il ferait double emploi avec la variable d'environnement, sans rien apporter de plus.

## Conséquences

### Bénéfices

- Le code mémorisé sur le téléphone du GM reste valable après un redémarrage ou une reprise sur crash.
- Aucune modification de code : le mécanisme existait déjà.

### Coûts et contraintes

- Le secret est conservé dans l'environnement du PC ou dans `partygame.env` : qui y accède peut le lire.
- Un code fixe divulgué reste valable jusqu'à ce que l'opérateur le change, ce que le tirage à chaque démarrage évitait. C'est la réserve de l'ADR 0006, que cette décision accepte : le choix revient à l'opérateur.

### Suivi

- CLAUDE.md : règle de l'interface GM protégée et tableau « Décisions ».
- `docs/installation.md` (section « Code game master ») et modèle de `partygame.env` dans `scripts/pi/install.sh`.
- Note de renvoi sous la décision 3 du README d'E02.
