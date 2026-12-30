# ADR 0008 — Image de la question sur les téléphones, en mode pointage

**Statut :** Accepté
**Date :** 2026-12-30

## Contexte

Jusqu'ici, aucun média du pack n'arrive sur les téléphones : images, sons et vidéos ne passent que sur la TV, et les téléphones ne servent qu'à répondre. Le Wi-Fi du lieu, parfois faible, n'a donc que de petits messages à transporter.

Le mode pointage demande à chaque joueur de désigner un endroit précis d'une image. Le serveur, lui, doit mesurer la distance entre ce point et la cible : en pourcentages de la largeur et de la hauteur, elle serait déformée dès que l'image n'est pas carrée.

## Décision

En mode pointage, et dans ce mode seulement, la projection `Player` contient l'adresse de l'image de la question, et le téléphone l'affiche.

- L'adresse n'est envoyée qu'au moment où le GM affiche l'image, aux téléphones comme à la TV : personne ne la voit à l'avance. C'est un identifiant `/media/` tiré au hasard, comme pour la TV.
- L'indication reste sur la TV, et la cible n'arrive sur les téléphones qu'à la révélation.
- **Le son ne sort toujours que de la TV.** Cette décision ne concerne que les images.
- Un téléphone qui n'arrive pas à charger l'image la redemande seul. Il ne produit pas d'incident : le GM ne peut rien pour un seul téléphone, et seule la TV en produit.
- Le serveur lit les proportions de chaque image au chargement du pack, dans l'en-tête du fichier (JPEG avec son orientation EXIF, PNG, GIF, WebP). Une propriété de descripteur en a besoin quand elle porte `[MeasuredImage]`. Une image illisible rend le pack invalide.

### Alternatives écartées

- **Surface vide sur le téléphone, l'image restant sur la TV :** viser juste en regardant un autre écran est impraticable.
- **Dimensions de l'image écrites dans le pack :** une saisie de plus, et une source d'erreurs silencieuses dans les scores.
- **Proportions envoyées par les téléphones ou par la TV :** le serveur, autoritaire, ne doit pas dépendre d'un client pour calculer les points.
- **Bibliothèque d'images :** une dépendance entière pour lire deux nombres dans un en-tête.
- **Images réduites par le serveur pour les téléphones :** elle imposerait une telle bibliothèque. Le guide conseille plutôt des images de moins de 1 Mo.

## Conséquences

### Bénéfices

- Le joueur vise du doigt sur l'image elle-même, avec loupe et agrandissement.
- Les distances sont justes quel que soit le format de l'image, et vérifiées dès le chargement du pack.

### Coûts et contraintes

- Tous les téléphones téléchargent l'image au même instant : une image lourde sur un Wi-Fi faible arrive en retard chez certains. L'observation, sans compte à rebours, absorbe une partie de ce délai.
- Un format d'image ajouté aux packs devra aussi être lu par `ImageFile`.

### Suivi

- CLAUDE.md : architecture, packs et tableau « Décisions ».
- `docs/guide-packs.md` et `docs/modes/pinpoint.md`.
- À mesurer sur un vrai Raspberry Pi, avec une vingtaine de téléphones.
