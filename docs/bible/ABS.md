# ABS, SGN

**Rôle :** ABS donne la valeur sans son signe ; SGN donne le signe : -1, 0 ou 1.

**Écriture :**

```
ABS(valeur)
SGN(valeur)
```

## Ce qu'il faut savoir

- `ABS(-5)` = 5 ; `SGN(-5)` = -1, `SGN(0)` = 0, `SGN(8)` = 1.
- Pratique pour une distance (`ABS(X1-X2)`) ou un sens de déplacement (`X=X+SGN(CIBLE-X)`).

## Exemple

```basic
10 REM ABS et SGN : la distance et le sens
20 MODE 1:X=50:CIBLE=20
30 PRINT "DISTANCE :";ABS(CIBLE-X)
40 PRINT "SENS :";SGN(CIBLE-X)
50 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
60 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
70 GOTO 20
```

**Ce que vous verrez :** « DISTANCE : 30 » puis « SENS : -1 ».

## Sur la cartouche GX4000

Oui.

## Voir aussi

MIN, CLAMP ★.
