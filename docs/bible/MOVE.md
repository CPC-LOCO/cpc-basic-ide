# MOVE, MOVER

**Rôle :** déplace le curseur graphique sans rien dessiner. MOVE va à une position donnée, MOVER à un écart de la position actuelle.

**Écriture :**

```
MOVE x, y [, [stylo] [, mode]]
MOVER écartx, écarty [, [stylo] [, mode]]
```

## Les valeurs

| Valeur | Ce que c'est | Permis |
|---|---|---|
| `x, y` | la nouvelle position (MOVE) | nombres entiers |
| `écartx, écarty` | l'écart (MOVER) | nombres entiers, positifs ou négatifs |
| `stylo` | facultatif : devient le stylo du dessin (rien n'est dessiné) | 0 à 15 |
| `mode` | facultatif : la façon d'écrire pour la suite | 0 normal, 1 XOR, 2 AND, 3 OR |

Les coordonnées sont celles du Locomotive BASIC : **x de 0 à 639, y de 0 à 399**, comptés depuis le coin **en bas à gauche** de l'écran (ou depuis l'origine choisie avec ORIGIN), quel que soit le MODE.

## Ce qu'il faut savoir

- Le curseur graphique sert de départ à DRAW, DRAWR, PLOTR, MOVER, TYPO (sans BLOC), FILL et PAINT.
- XPOS et YPOS donnent sa position.

## Exemple

```basic
10 REM MOVE : trois traits qui ne se touchent pas
20 MODE 1:INK 0,1:INK 1,24:INK 2,20:INK 3,6
30 MOVE 100,300:DRAW 540,300,1
40 MOVE 100,200,2:DRAW 540,200
50 MOVE 100,100:MOVER 0,0,3:DRAWR 440,0
60 PRINT "CURSEUR GRAPHIQUE :";XPOS;YPOS
70 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
80 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
90 GOTO 20
```

**Ce que vous verrez :** trois traits horizontaux séparés, jaune, bleu clair et rouge, et en haut « CURSEUR GRAPHIQUE : 540 100 ».

## Sur la cartouche GX4000

Oui.

## Voir aussi

DRAW, PLOT, XPOS, ORIGIN.
