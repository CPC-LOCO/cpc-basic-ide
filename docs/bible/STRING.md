# STRING$, SPACE$

**Rôle :** STRING$ répète un caractère ; SPACE$ donne des espaces.

**Écriture :**

```
STRING$(nombre, caractère)
SPACE$(nombre)
```

## Ce qu'il faut savoir

- Le caractère de STRING$ est un texte (son premier caractère compte) ou un code : `STRING$(10,"*")` et `STRING$(10,42)` font la même chose.
- Nombre de 0 à 255.

## Exemple

```basic
10 REM STRING$ et SPACE$ : un cadre de texte
20 MODE 1
30 PRINT STRING$(20,"*")
40 PRINT "*";SPACE$(18);"*"
50 PRINT STRING$(20,42)
60 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
70 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
80 GOTO 20
```

**Ce que vous verrez :** un petit cadre d'étoiles de 20 caractères de large.

## Sur la cartouche GX4000

Oui.

## Voir aussi

CHR$, SPC.
