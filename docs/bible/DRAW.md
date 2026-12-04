# DRAW, DRAWR

**Rôle :** trace un trait depuis le curseur graphique. DRAW va jusqu'à une position donnée, DRAWR jusqu'à un écart du curseur.

**Écriture :**

```
DRAW x, y [, [stylo] [, mode]]
DRAWR écartx, écarty [, [stylo] [, mode]]
```

## Les valeurs

| Valeur | Ce que c'est | Permis |
|---|---|---|
| `x, y` | le bout du trait (DRAW) | nombres entiers ; ce qui sort de l'écran n'est pas dessiné |
| `écartx, écarty` | l'écart du bout du trait (DRAWR) | nombres entiers, positifs ou négatifs |
| `stylo` | facultatif : l'encre du trait ; elle devient le stylo du dessin | 0 à 15 |
| `mode` | facultatif : la façon d'écrire, qui reste pour la suite | 0 normal, 1 XOR, 2 AND, 3 OR |

Les coordonnées sont celles du Locomotive BASIC : **x de 0 à 639, y de 0 à 399**, comptés depuis le coin **en bas à gauche** de l'écran (ou depuis l'origine choisie avec ORIGIN), quel que soit le MODE.

## Ce qu'il faut savoir

- Le trait part du curseur graphique (placé par MOVE, PLOT ou le trait d'avant) ; après DRAW, le curseur est au bout du trait.
- MASK donne des traits en pointillés.
- Les traits sont tracés directement dans l'écran par le programme compilé (plus vite que le vrai BASIC).

## Exemple

```basic
10 REM DRAW et DRAWR : un carre, puis une etoile de traits
20 MODE 1:INK 0,1:INK 1,24:INK 2,20:INK 3,6
30 MOVE 100,100:DRAW 300,100,1:DRAW 300,300:DRAW 100,300:DRAW 100,100
40 FOR A=0 TO 350 STEP 10
50 MOVE 470,200:DRAWR 120*COS(A*3.14159/180),120*SIN(A*3.14159/180),2+(A MOD 20)/10
60 NEXT
70 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
80 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
90 GOTO 20
```

**Ce que vous verrez :** à gauche, un carré jaune ; à droite, une roue de traits bleu clair et rouges qui partent du même centre.

## Sur la cartouche GX4000

Oui.

## Voir aussi

PLOT, MOVE, MASK, ORIGIN, BOX ★.
