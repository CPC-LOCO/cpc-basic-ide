# INT, FIX, CINT, CREAL, ROUND

**Rôle :** arrondissent un nombre, ou changent son genre.

**Écriture :**

```
INT(valeur)
FIX(valeur)
CINT(valeur)
CREAL(valeur)
ROUND(valeur [, décimales])
```

## Ce qu'il faut savoir

- **INT** : l'entier juste en dessous (INT(-2.5) = -3) ; **FIX** : enlève la partie après la virgule (FIX(-2.5) = -2).
- **CINT** : l'entier le plus proche, en nombre entier (« Overflow » hors de -32768 à 32767).
- **CREAL** : le même nombre, à virgule ; `CREAL(A)/B` fait une vraie division.
- **ROUND** : arrondi au plus proche, avec le nombre de décimales voulu (négatif : dizaines, centaines…).

## Exemple

```basic
10 REM Les arrondis
20 MODE 1:X!=-2.567
30 PRINT "INT :";INT(X!);"  FIX :";FIX(X!)
40 PRINT "CINT :";CINT(X!);"  ROUND(X!,2) :";ROUND(X!,2)
50 PRINT "7 / 2 AVEC CREAL :";CREAL(7)/2
60 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
70 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
80 GOTO 20
```

**Ce que vous verrez :** « INT : -3  FIX : -2 », « CINT : -3  ROUND(X!,2) : -2.57 », « 7 / 2 AVEC CREAL : 3.5 ».

## Sur la cartouche GX4000

Oui.

## Voir aussi

Les calculs, les variables.
