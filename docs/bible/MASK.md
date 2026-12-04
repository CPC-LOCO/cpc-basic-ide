# MASK

**Rôle :** donne un motif aux traits de DRAW et DRAWR : des pointillés.

**Écriture :**

```
MASK motif [, premier point]
MASK , premier point
```

## Les valeurs

| Valeur | Ce que c'est | Permis |
|---|---|---|
| `motif` | 8 points, un par chiffre binaire, de gauche à droite : 1 dessiné, 0 non | 0 à 255 (255 : trait plein) |
| `premier point` | facultatif : 1 le premier point de chaque trait est dessiné, 0 il ne l'est pas | 0 ou 1 |

## Ce qu'il faut savoir

- Le motif continue d'un trait au suivant.
- Les trous prennent l'encre de GRAPHICS PAPER, sauf avec `GRAPHICS PEN stylo, 1` (trous transparents).
- MASK ne change pas PLOT.
- `&X11001100` (écriture binaire) se lit plus facilement qu'un nombre : deux points dessinés, deux points vides.

## Exemple

```basic
10 REM MASK : trois sortes de pointilles
20 MODE 1:INK 0,1:INK 1,24:INK 2,20:INK 3,6
30 MASK 255:MOVE 50,300:DRAW 590,300,1
40 MASK &X11001100:MOVE 50,200:DRAW 590,200,2
50 MASK &X10000000:MOVE 50,100:DRAW 590,100,3
60 MASK 255
70 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
80 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
90 GOTO 20
```

**Ce que vous verrez :** un trait jaune plein, un trait bleu clair en tirets, et un trait rouge fait de points espacés.

## Sur la cartouche GX4000

Oui.

## Voir aussi

DRAW, GRAPHICS PEN.
