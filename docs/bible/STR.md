# STR$, VAL

**Rôle :** STR$ change un nombre en texte ; VAL change un texte en nombre.

**Écriture :**

```
STR$(nombre)
VAL(texte)
```

## Ce qu'il faut savoir

- STR$ écrit le nombre comme PRINT, avec un espace devant s'il est positif : `STR$(5)` donne `" 5"`.
- VAL lit le nombre au début du texte ; s'il n'y en a pas, il vaut 0 : `VAL("12ABC")` = 12.

## Exemple

```basic
10 REM STR$ et VAL
20 MODE 1
30 N=2026:T$="ANNEE"+STR$(N)
40 PRINT T$
50 PRINT VAL("12")+VAL("30")
60 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
70 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
80 GOTO 20
```

**Ce que vous verrez :** « ANNEE 2026 » puis « 42 ».

## Sur la cartouche GX4000

Oui.

## Voir aussi

DEC$, HEX$, les textes.
