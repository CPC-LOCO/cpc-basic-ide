# XPOS, YPOS

**Rôle :** donnent la position du curseur graphique : XPOS la position horizontale, YPOS la position verticale.

**Écriture :**

```
XPOS
YPOS
```

Ce sont des fonctions sans valeur entre parenthèses : `PRINT XPOS;YPOS`, `X=XPOS`.

## Ce qu'il faut savoir

- Les nombres sont dans les coordonnées du Locomotive BASIC (x de 0 à 639, y de 0 à 399), comptés depuis l'origine (ORIGIN).
- Même quand un trait est coupé par une fenêtre graphique, le curseur va au bout du trait demandé.

## Exemple

```basic
10 REM XPOS et YPOS : ou est le curseur graphique ?
20 MODE 1:INK 0,1:INK 1,24:INK 2,20:INK 3,6
30 MOVE 100,50:DRAW 400,350,1
40 PRINT "X =";XPOS;" Y =";YPOS
50 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
60 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
70 GOTO 20
```

**Ce que vous verrez :** un trait jaune qui monte vers la droite, et en haut « X = 400  Y = 350 ».

## Sur la cartouche GX4000

Oui.

## Voir aussi

MOVE, DRAW, TEST.
