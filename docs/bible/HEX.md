# HEX$, BIN$

**Rôle :** écrivent un nombre en hexadécimal (base 16) ou en binaire (base 2).

**Écriture :**

```
HEX$(nombre [, chiffres])
BIN$(nombre [, chiffres])
```

## Ce qu'il faut savoir

- `chiffres` : le nombre de chiffres voulu, complété par des 0 à gauche (`HEX$(10,4)` = `"000A"`).
- Pratique pour les adresses de la mémoire et les dessins de SYMBOL.

## Exemple

```basic
10 REM HEX$ et BIN$
20 MODE 1
30 PRINT "255 EN HEXADECIMAL : ";HEX$(255)
40 PRINT "5 EN BINAIRE : ";BIN$(5,8)
50 PRINT "L'ECRAN COMMENCE EN &";HEX$(49152)
60 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
70 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
80 GOTO 20
```

**Ce que vous verrez :** « FF », « 00000101 », puis « &C000 ».

## Sur la cartouche GX4000

Oui.

## Voir aussi

STR$, VAL.
