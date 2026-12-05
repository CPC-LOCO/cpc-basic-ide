# MODE

**Rôle :** choisit la finesse de l'écran et efface tout.

**Écriture :**

```
MODE 0
MODE 1
MODE 2
```

## Les trois modes

| MODE | Colonnes de texte | Points | Couleurs à la fois |
|---|---|---|---|
| 0 | 20 | 160 × 200 | 16 |
| 1 | 40 | 320 × 200 | 4 |
| 2 | 80 | 640 × 200 | 2 |

## Ce qu'il faut savoir

- MODE efface l'écran, remet les fenêtres à tout l'écran et le mode d'écriture des dessins (XOR, AND, OR) à normal.
- Les commandes de dessin du projet (BOX, CIRCLE, SPRITE…) comptent en points du MODE ; celles du Locomotive BASIC (PLOT, DRAW) en 640 × 400 dans les trois modes.

## Exemple

```basic
10 REM MODE : les trois finesses de l'ecran
20 FOR M=0 TO 2
30 MODE M
40 PRINT "MODE";M
50 PRINT "ABCDEFGHIJKLMNOPQRSTUVWXYZ"
60 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
70 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
80 NEXT
90 GOTO 20
```

**Ce que vous verrez :** l'alphabet en très grosses lettres (MODE 0, sur deux lignes), puis en lettres moyennes (MODE 1), puis en petites lettres (MODE 2).

## Sur la cartouche GX4000

Oui.

## Voir aussi

INK, PEN, LOCATE.
