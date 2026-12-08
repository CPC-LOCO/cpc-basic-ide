# PACK, UNPACK ★

> ★ : commandes ajoutées par le projet (elles n'existent pas dans le Locomotive BASIC). Méthode du compacteur de zones d'écran de RetroPoke (ZIP et DEZIP, 2020).

**Rôle :** PACK compacte l'écran, un rectangle de l'écran ou un morceau de mémoire dans un fichier ; UNPACK le remet en mémoire, d'un coup.

**Écriture :**

```
PACK "nom", adresse                         : tout l'écran
PACK "nom", adresse, longueur               : un morceau de mémoire
PACK "nom", adresse, x, y, largeur, hauteur : un rectangle de l'écran
UNPACK "nom"                                : à sa place
UNPACK "nom", adresse                       : à sa place, dans l'écran qui commence à l'adresse
UNPACK "nom", adresse, x, y                 : coin en haut à gauche en x, y
```

## Les valeurs

| Valeur | Ce que c'est | Permis |
|---|---|---|
| `nom` | le nom du fichier (conseil : l'extension `.CMP`) | un texte |
| `adresse` | le début de l'écran (`&C000`), ou du morceau de mémoire | 0 à 65535 |
| `longueur` | la longueur du morceau de mémoire | 1 à 65535 |
| `x, y` | le coin en haut à gauche du rectangle | dans l'écran |
| `largeur, hauteur` | la taille du rectangle | 1 point au moins, sans sortir de l'écran |

Comme BOX, les coordonnées sont des **points du MODE**, comptés depuis le **coin en haut à gauche** de l'écran (MODE 1 : x de 0 à 319, y de 0 à 199). En largeur, le rectangle est arrondi à l'octet (2, 4 ou 8 points selon le MODE).

## Ce qu'il faut savoir

- **Le nombre de valeurs dit ce que PACK compacte :** 1 valeur après le nom (tout l'écran : 80 octets sur 200 lignes), 2 (un morceau de mémoire), 5 (un rectangle).
- **Petit et rapide :** un dessin en deux ou trois couleurs devient souvent dix fois plus petit (l'écran vide du coloriage `noel.bas` : 2 933 octets au lieu de 16 000), et UNPACK l'affiche d'un coup, au lieu de le redessiner trait par trait.
- **Le fichier sait où était l'image :** `UNPACK "nom"` la remet à sa place ; avec `x, y`, un fichier d'écran est posé ailleurs (un rectangle peut ainsi servir plusieurs fois). Un morceau de mémoire n'a pas de `x, y`.
- **Les couleurs ne sont pas dans le fichier :** remettez les mêmes INK et le même MODE avant UNPACK.
- **Pratique :** un fichier d'UNPACK posé dans le dossier du programme est mis tout seul sur la disquette, la cassette ou la cartouche par F5 ou Ctrl+F5, comme pour LOAD. Pour fabriquer ce fichier : un petit programme qui dessine, puis fait PACK (comme `noeldess.bas`, qui fait `NOEL.CMP` pour `noel.bas`).
- Avec « ! » devant le nom (`"!NOM"`), la cassette ne montre pas ses messages.

## Exemple

```basic
10 REM PACK et UNPACK : compacter une boite, puis la poser ailleurs
20 MODE 1:INK 0,1:INK 1,24:INK 2,20:INK 3,6
30 BOX 10,10,150,100,1,2:CIRCLE 80,55,30,3
40 PACK "BOITE.CMP",&C000,10,10,141,91
50 CLS:UNPACK "BOITE.CMP"
60 UNPACK "BOITE.CMP",&C000,170,100
70 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
80 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
90 GOTO 20
```

**Ce que vous verrez :** la boîte bleu clair bordée de jaune, avec un rond rouge dedans, en haut à gauche ; l'écran s'efface, puis la boîte revient à sa place, et une deuxième boîte pareille apparaît en bas à droite. La disquette reçoit le fichier BOITE.CMP.

## Sur la cartouche GX4000

UNPACK oui : les fichiers du dossier sont rangés dans la cartouche, et UNPACK les en sort. PACK ne fait rien (il n'y a ni disquette ni cassette) : sur la cartouche, l'exemple ci-dessus ne trouve donc pas BOITE.CMP, sauf si ce fichier est posé dans le dossier.

## Erreurs possibles

| Ce qui est écrit | Message | Correction |
|---|---|---|
| `PACK "F",&C000,10,10` | nombre de valeurs incorrect | 1, 2 ou 5 valeurs après le nom |
| `UNPACK "F",&C000,10` | nombre de valeurs incorrect | 0, 1 ou 3 valeurs après le nom |
| `PACK "F",&C000,300,0,40,10` | Improper argument | le rectangle sort de l'écran |
| `UNPACK "M",&C000,0,0` | Improper argument | x, y : pour un écran seulement |
| `UNPACK "IMAGE.BIN"` | File type error | fichier pas fait par PACK : LOAD |
| (fichier abîmé) | EOF met | refaire le fichier avec PACK |

Le premier message vient du compilateur (F5) ; les autres arrivent au lancement, avec le numéro de ligne (« Improper argument in 40 »). L'exemple de la 3e ligne est en MODE 1 (320 points de large : 300 + 40 dépasse).

## Voir aussi

LOAD, SAVE, BOX, MODE, INK.
