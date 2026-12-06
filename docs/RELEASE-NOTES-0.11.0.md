# CPC BASIC IDE 0.11.0 (version de test)

Éditeur coloré et compilateur pour un BASIC évolué, dérivé du Locomotive BASIC, qui crée des programmes en langage machine pour Amstrad CPC et pour la console GX4000. Windows 64 bits, rien à installer.

## Nouveautés depuis 0.10.0

**La bible**
- Le manuel de toutes les commandes, en français : 10 chapitres, une page par commande (ou par famille), avec l'écriture exacte, les valeurs, ce qu'il faut savoir, un exemple complet, ce que l'on doit voir à l'écran et les messages d'erreur possibles. Les ajouts du projet sont marqués d'une ★.
- Dans l'éditeur : **Maj+F1** ouvre la page du mot sous le curseur ; menu Aide, « Bible : sommaire ». Le bouton « Essayer l'exemple » met l'exemple dans un nouveau programme.
- Dossier `bible` à côté de `CpcIde.exe` ; à lire aussi sur GitHub (`docs/bible`).
- Licence : CC BY-SA 4.0 ; les exemples de programmes sont libres d'usage.

**Langage : les petits caractères**
- **BLOC** `x, y, largeur, hauteur [, papier]` : une zone de l'écran où s'écrivent les petits caractères, comme dans une fenêtre (à la ligne, défilement quand le bloc est plein). Exemple : `bloc.bas`.
- **TYPO** et **DEFTYPO** deviennent des commandes du langage (la bibliothèque TEXTE n'existe plus) ; TYPO s'écrit comme PRINT : un « ; » à la fin évite le passage à la ligne.
- **INPUT TYPO** et **ACCEPT TYPO** : comme INPUT et ACCEPT, en petits caractères. Sur la cartouche GX4000, saisie à la manette. Exemples : `intypo.bas`, `gxtypo.bas`.
- Nouveau mot réservé : `BLOC`.

**Éditeur**
- **Correcteur ligne par ligne** (menu Compiler, **Ctrl+E**) : les erreurs qui ont une correction sûre (virgule ou deux-points oubliés...) sont proposées une par une : ligne actuelle, ligne de remplacement, ACCEPTER ou PASSER. Les autres erreurs restent à corriger à la main. Exemple : `corrige.bas`.
- Menu Options plus clair : « Retour à la ligne automatique », et une seule ligne « [-] Grandeur du texte [+] [N] ».

**Exemple pour les fêtes**
- `noel.bas` devient un **coloriage de Noël** (MODE 0) : un sapin, des cadeaux, une cheminée et un cadre pour un message. Flèches ou manette pour le pointeur, ESPACE (ou tir) pour colorier ou choisir une couleur, un clic dans le cadre pour écrire le message ; sur CPC, S sauve l'image (`DESSIN.BIN`), N recommence. Il sert au concours de coloriage du forum amstrad.eu.

## Somme de contrôle
SHA256 de `CpcBasic-0.11.0-win-x64.zip` : `39ddce80c778b5c5e65996af02f1ff6fd2e0e55933ff21592a5aa948b0eb7d5d`
