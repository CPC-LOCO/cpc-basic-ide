# PLOT, PLOTR

**Rôle :** dessine un point. PLOT le place à une position donnée, PLOTR à un écart du curseur graphique.

**Écriture :**

```
PLOT x, y [, [stylo] [, mode]]
PLOTR écartx, écarty [, [stylo] [, mode]]
```

## Les valeurs

| Valeur | Ce que c'est | Permis |
|---|---|---|
| `x, y` | la position du point (PLOT) | nombres entiers ; ce qui sort de l'écran n'est pas dessiné |
| `écartx, écarty` | l'écart depuis le curseur graphique (PLOTR) | nombres entiers, positifs ou négatifs |
| `stylo` | facultatif : l'encre du point ; elle devient le stylo du dessin pour la suite | 0 à 15 |
| `mode` | facultatif : la façon d'écrire, qui reste pour la suite | 0 normal, 1 XOR, 2 AND, 3 OR |

Les coordonnées sont celles du Locomotive BASIC : **x de 0 à 639, y de 0 à 399**, comptés depuis le coin **en bas à gauche** de l'écran (ou depuis l'origine choisie avec ORIGIN), quel que soit le MODE.

## Ce qu'il faut savoir

- Après PLOT, le curseur graphique est sur le point dessiné.
- On peut sauter le stylo et donner le mode : `PLOT 100,100,,1`.
- Le mode reste actif jusqu'à un autre mode ou jusqu'à la commande MODE. En XOR (1), dessiner deux fois le même point l'efface.
- Dans un programme compilé, PLOT et PLOTR sont environ 1,7 fois plus rapides que dans le vrai BASIC.

## Exemple

```basic
10 REM PLOT et PLOTR : une ligne de points, puis un escalier
20 MODE 1:INK 0,1:INK 1,24:INK 2,20:INK 3,6
30 FOR X=0 TO 638 STEP 8:PLOT X,300,1:NEXT
40 MOVE 100,100
50 FOR I=1 TO 20:PLOTR 8,0,2:PLOTR 0,8,3:NEXT
60 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
70 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
80 GOTO 20
```

**Ce que vous verrez :** en haut, une ligne jaune en pointillés sur toute la largeur ; en bas à gauche, un escalier de points bleu clair et rouges qui monte vers la droite.

## Sur la cartouche GX4000

Oui.

## Voir aussi

DRAW, MOVE, ORIGIN, GRAPHICS PEN, TEST, XPOS.
