# UNT

**Rôle :** change un nombre de 0 à 65535 en nombre entier avec signe, de -32768 à 32767.

**Écriture :**

```
UNT(adresse)
```

## Ce qu'il faut savoir

- `UNT(&FFFF)` = -1 ; `UNT(&8000)` = -32768 ; `UNT(100)` = 100.
- Sert pour ranger une adresse de la mémoire haute dans une variable entière.

## Exemple

```basic
10 REM UNT
20 MODE 1
30 A%=UNT(&C000)
40 PRINT "&C000 DANS UN ENTIER :";A%
50 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
60 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
70 GOTO 20
```

**Ce que vous verrez :** « &C000 DANS UN ENTIER : -16384 ».

## Sur la cartouche GX4000

Oui.

## Voir aussi

PEEK, HEX$.
