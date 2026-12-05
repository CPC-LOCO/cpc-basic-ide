# SQR, EXP, LOG, LOG10, PI

**Rôle :** racine carrée, puissances et logarithmes, le nombre pi.

**Écriture :**

```
SQR(valeur)
EXP(valeur)
LOG(valeur)
LOG10(valeur)
PI
```

## Ce qu'il faut savoir

- **SQR** : racine carrée ; **EXP** : e puissance ; **LOG** : logarithme népérien ; **LOG10** : logarithme de base 10 ; **PI** : 3.14159265.
- Calculés par la ROM du CPC, à virgule (sur la cartouche, par nos propres calculs).
- Une valeur impossible (`SQR(-1)`, `LOG(0)`) arrête le programme avec « Improper argument ».

## Exemple

```basic
10 REM SQR, LOG10, PI
20 MODE 1
30 PRINT "RACINE DE 2 :";SQR(2)
40 PRINT "LOG10(1000) :";LOG10(1000)
50 PRINT "SURFACE D'UN ROND DE RAYON 10 :";PI*10^2
60 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
70 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
80 GOTO 20
```

**Ce que vous verrez :** « RACINE DE 2 : 1.41421356 », « LOG10(1000) : 3 », « SURFACE … : 314.159265 ».

## Sur la cartouche GX4000

Oui.

## Voir aussi

SIN, les calculs.
