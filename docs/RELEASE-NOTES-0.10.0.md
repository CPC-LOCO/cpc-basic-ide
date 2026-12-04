# CPC BASIC IDE 0.10.0 (version de test)

Éditeur coloré et compilateur pour un BASIC évolué, dérivé du Locomotive BASIC, qui crée des programmes en langage machine pour Amstrad CPC et pour la console GX4000. Windows 64 bits, rien à installer.

## Nouveautés depuis 0.9.0

**Langage**
- **Entiers longs** : `LONG A, B` fait des entiers de -2147483648 à 2147483647 (4 octets). Calculs `+ - * \ / MOD`, `ABS`, `SGN`, comparaisons, `PRINT`, `STR$`, mélanges avec les entiers et les nombres à virgule, tableaux (`LONG T` puis `DIM T(100)`), `FOR`, `READ`, `INPUT`, `DEBUG` et la liste des variables (F4). Avec `CALL` et les RSX, `@L` passe l'adresse des 4 octets. Aussi sur la cartouche GX4000. Exemples : `long.bas`, `long2.bas`, `long3.bas`, `long4.bas`.
- **SCROLL** `x, y, largeur, hauteur, dx, dy [, boucle]` : fait défiler une zone de l'écran, point par point, sur tous les CPC et sur la cartouche ; avec `,1`, ce qui sort revient de l'autre côté. Exemple : `scroll.bas`.
- **OPTION EXPLICIT** et **DECLARE** : toute variable doit être déclarée avant de servir ; une faute de frappe dans un nom est signalée au lieu de créer une nouvelle variable. Exemple : `explicit.bas`.
- Nouveaux mots réservés : `LONG`, `SCROLL`, `OPTION`, `EXPLICIT`, `DECLARE`.

**Plus proche du vrai BASIC**
- Un texte sans guillemet de fin est accepté, comme sur le CPC : il va jusqu'au bout de la ligne. Exemple : `guillem.bas`.
- Limites de `MODE`, `PEN`, `PAPER`, `INK`, `BORDER` et `LOCATE` comme le vrai BASIC (couleurs 0 à 31, `LOCATE` 1 à 255) ; une valeur calculée hors limites donne « Improper argument ». Exemple : `ecranerr.bas`.

**Plus rapide**
- Calculs entiers avec un nombre écrit en clair : `A*8`, `A\4`, `A MOD 16`... jusqu'à onze fois plus rapides. Exemple : `calctemp.bas`.

**Messages d'erreur**
- « ERREUR ligne 70 (rangée 7) » : le numéro BASIC et la rangée de l'éditeur.
- Le bloc resté ouvert est nommé (« WEND arrive alors que le bloc FOR, ouvert ligne 20, n'est pas encore refermé »), et la commande en cours aussi.
- Quand c'est sûr, un **EXEMPLE** avec la ligne corrigée : `INK 1,2 3` donne « EXEMPLE : INK 1,2,3 ».
- Un programme trop gros pour la mémoire du CPC (au-delà de &A67B) est refusé à la compilation, avec le nombre d'octets en trop, au lieu de répondre « Memory full » au lancement.

**Éditeur**
- Le dossier du fichier ouvert est écrit dans le titre de la fenêtre.
- Menu Options, « Messages d'erreur dans l'ordre des rangées ».
- Un programme changé sur le disque par un autre logiciel est rechargé ; si vous l'avez aussi modifié dans l'éditeur, une question demande lequel garder.

**Exemple pour les fêtes**
- `noel.bas` : tapez un message, une carte de Noël se dessine au hasard ; ESPACE (ou tir 1) change de décor, ENTRÉE (ou tir 2) recommence. Sur CPC et sur cartouche (`Ctrl+F5`).

## Somme de contrôle
SHA256 de `CpcBasic-0.10.0-win-x64.zip` : `50853f80f582d8101eb69990a1746a3bdbe9dae2eed31255c847c0bf984ce54e`
