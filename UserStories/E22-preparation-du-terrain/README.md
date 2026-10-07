# E22 — Préparation du terrain

**Phase :** 7. Raspberry Pi et terrain
**Objectif :** qu'une soirée dans un lieu inconnu se prépare sans surprise : un réseau de repli si le Wi-Fi du lieu ne convient pas, un guide et une checklist pour le GM, et une répétition générale qui valide le tout.

## Déjà en place

- **Diagnostic réseau :** la page `/diagnostic/` détecte l'isolation des clients, le mode de connexion, le temps de réponse et le débit, et la console GM liste les derniers diagnostics (US-E12-04).
- **Diagnostic d'horloge :** incertitude par téléphone et flash synchronisé (US-E13-06), dont il reste la mesure sur le terrain.
- **Choix de l'adresse des joueurs :** depuis la console GM quand plusieurs interfaces sont actives (US-E04-06).
- **Guide d'installation :** `docs/installation.md` (PC), complété pour le Pi par US-E21-01.

## User stories

| US | Titre | Statut | Dépend de |
|---|---|---|---|
| [US-E22-01](US-E22-01-reseau-de-repli.md) | Réseau de repli : routeur de voyage et point d'accès du Pi | À faire | US-E21-01 |
| [US-E22-02](US-E22-02-guide-du-gm.md) | Guide du GM et checklist d'avant soirée | À faire | US-E21-04, US-E22-01 |
| [US-E22-03](US-E22-03-repetition-generale.md) | Répétition générale | À faire | US-E22-02 |

## Décisions

Toutes les décisions qui bloquaient l'épopée sont prises (2026-10-07).

1. **Routeur de voyage en repli principal, point d'accès du Pi en secours :** si le Wi-Fi du lieu isole les clients ou est trop faible, le GM branche un routeur de voyage, auquel le Pi est relié en Ethernet et les téléphones en Wi-Fi. Pour une petite soirée, ou sans routeur, le Pi crée lui-même son Wi-Fi. Sa puce Wi-Fi accepte peu de clients en point d'accès (de l'ordre de 8 sur un Pi 3, à mesurer) et porte peu : la limite mesurée est documentée. Options écartées : le point d'accès du Pi seul (trop peu de clients pour 20 joueurs), et le partage de connexion d'un téléphone en repli principal (nombre de clients limité, isolation fréquente sur iOS), simplement mentionné dans le guide.
2. **Réseau sans Internet :** ni le routeur de voyage ni le point d'accès du Pi n'ont besoin d'Internet, puisque le jeu n'en fait aucun usage. Les téléphones peuvent avertir « pas d'accès à Internet » : le guide explique comment rester connecté (Android : « Rester connecté » ; iOS : désactiver les données cellulaires le temps de la soirée si le téléphone bascule). Choix de réalisation, ajustable sans nouvelle décision.
3. **Guide du GM séparé du guide d'installation :** `docs/installation.md` reste le guide de l'opérateur (installer, régler, dépanner). Un nouveau `docs/guide-gm.md` s'adresse au GM le soir même : checklist, déroulé, gestes de secours. Choix de réalisation, ajustable sans nouvelle décision.

## Ordre de réalisation suggéré

1. US-E22-01, dès que le Pi est installé.
2. US-E22-02, une fois connus le résultat du test de charge (US-E21-04) et la limite du point d'accès.
3. US-E22-03 en dernier : c'est le critère de sortie.

## Critère de sortie (phase 7)

Une soirée complète est menée avec le Pi comme seul hôte : le Pi, branché sur la TV, démarre seul ; le GM se connecte à sa console avec le code lu sur la TV ; la partie mêle au moins trois modes, dont un blind test, avec au moins un iPhone sous Safari et un Android sous Chrome ; le Pi est débranché puis rebranché une fois en cours de partie, et la partie reprend. Le GM suit le guide et la checklist sans aide extérieure.

`dotnet test`, `dotnet format --verify-no-changes`, `npm run check`, `npm run test` et `npm run e2e` passent.
