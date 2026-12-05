# AND, OR, XOR, NOT

**Rôle :** relient des conditions, ou travaillent sur les bits des nombres.

**Écriture :**

```
condition AND condition
condition OR condition
a XOR b
NOT a
```

## Ce qu'il faut savoir

- Dans un IF : `IF A>0 AND A<10 THEN …` (les deux vraies), `IF K$="O" OR K$="o" THEN …` (au moins une).
- Une comparaison vraie vaut -1, fausse vaut 0 : AND, OR, XOR et NOT travaillent sur les 16 bits des nombres.
- Sur les bits : `J AND 16` garde le bit 16 (le tir de JOY) ; `A OR 1` le met ; `A XOR 255` inverse les 8 bits du bas ; `NOT 0` = -1.
- Ordre : NOT, puis AND, puis OR et XOR.

## Exemple

```basic
10 REM AND, OR, XOR, NOT
20 MODE 1:A=7
30 IF A>0 AND A<10 THEN PRINT A;"EST ENTRE 1 ET 9"
40 PRINT "12 AND 10 =";12 AND 10
50 PRINT "12 OR 10 =";12 OR 10
60 PRINT "12 XOR 10 =";12 XOR 10
70 PRINT "NOT 0 =";NOT 0
80 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
90 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
100 GOTO 20
```

**Ce que vous verrez :** « 7 EST ENTRE 1 ET 9 », puis 8, 14, 6 et -1.

## Sur la cartouche GX4000

Oui.

## Voir aussi

IF, JOY, BIN$.
