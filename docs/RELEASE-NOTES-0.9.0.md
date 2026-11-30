# CPC BASIC IDE 0.9.0 (version de test)

Éditeur coloré et compilateur pour un BASIC évolué, dérivé du Locomotive BASIC, qui crée des programmes en langage machine pour Amstrad CPC et pour la console GX4000. Windows 64 bits, rien à installer.

## Nouveautés depuis 0.8.0

**Langage**
- Tableaux d'octets : `BYTE T` écrit avant `DIM T(100)` fait un tableau dont chaque case va de 0 à 255 et ne prend qu'un octet (moitié moins de mémoire). Exemple : `octets.bas`.
- `PAUSE [heure,][minute,] seconde` : attend le temps donné (`PAUSE 5`, `PAUSE 1,30`, `PAUSE 1,0,0`) ; EVERY, AFTER, la touche ESC et les sons continuent pendant l'attente.
- `CLIC code` : attend la touche de ce code ASCII, de 31 à 255 (`CLIC 32` : la barre ESPACE) ; les touches tapées avant ne comptent pas. Exemple : `pause.bas`.
- `ACCEPT permis [, longueur] , ["question" ; ou ,] variable` : comme INPUT, mais seules les touches du texte permis s'écrivent ; longueur facultative (1 à 255) ; ENTRÉE et DEL marchent toujours. `ACCEPT "0123456789", 3, "AGE : ", A`. Sur la cartouche, la manette ne fait défiler que les caractères permis. Exemple : `accept.bas`.
- Nouveaux mots réservés : `PAUSE`, `CLIC`, `ACCEPT`.

**Cassette sans messages**
- Un « ! » devant le nom d'un fichier, comme sur le vrai CPC : `RUN "!SUITE"`, `LOAD "!IMAGE",&C000`, `SAVE`, `OPENIN`, `OPENOUT` se font sans « Press PLAY then any key » ni « Loading... » (les messages d'erreur restent). Sur disquette et cartouche, le « ! » est simplement ignoré. Exemple : `silence.bas`.
- Le chargeur BASIC de la cassette charge maintenant le programme sans messages. Astuce pour les joueurs : `RUN"!"` au lieu de `RUN""` lit aussi le chargeur sans messages.

**Éditeur**
- Fichier, **Nouveau** (Ctrl+N) ; un fichier `.bas` glissé sur la fenêtre est ouvert.
- Aide, **Planche des caractères** (les 256 codes, un clic écrit `CHR$(n)` dans le programme) et **Planche des couleurs** (les 27 encres avec leur numéro et leur nom).
- Outils, **Éditeur de caractères** : on dessine un caractère de 8 × 8 points, la ligne `SYMBOL` est écrite au numéro de ligne choisi.
- Outils, **Éditeur de sprites** : jusqu'à 16 × 16 points, en couleurs, avec un aperçu ; les lignes `DEFSPR` sont écrites au numéro choisi. Les deux éditeurs relisent aussi une ligne déjà écrite, pour la retoucher.

## Pas encore là
`SCROLL` (gardé pour plus tard). Dans la planche des caractères, les traits et quelques dessins graphiques (144 à 159, 192 à 223, 244 à 255) ne sont pas encore dessinés.

## Somme de contrôle
SHA256 de `CpcBasic-0.9.0-win-x64.zip` : `64a4a98482d0694aeb89c11f0496feeddc88273814535460eb1d4e033130d2ff`
