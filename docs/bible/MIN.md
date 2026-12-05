# MIN, MAX

**Rôle :** donnent le plus petit ou le plus grand de plusieurs nombres.

**Écriture :**

```
MIN(valeur, valeur [, valeur ...])
MAX(valeur, valeur [, valeur ...])
```

## Ce qu'il faut savoir

- Autant de valeurs qu'on veut : `MIN(9,4,6)` = 4.
- Pour garder une valeur entre deux bornes : CLAMP ★.

## Exemple

```basic
10 REM MIN et MAX : le meilleur et le pire de trois scores
20 MODE 1:A=1200:B=950:C=1500
30 PRINT "MEILLEUR :";MAX(A,B,C)
40 PRINT "MOINS BON :";MIN(A,B,C)
50 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
60 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
70 GOTO 20
```

**Ce que vous verrez :** « MEILLEUR : 1500 » puis « MOINS BON : 950 ».

## Sur la cartouche GX4000

Oui.

## Voir aussi

CLAMP ★, ABS.
