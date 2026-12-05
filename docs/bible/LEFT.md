# LEFT$, RIGHT$

**Rôle :** LEFT$ donne le début d'un texte, RIGHT$ sa fin.

**Écriture :**

```
LEFT$(texte, nombre)
RIGHT$(texte, nombre)
```

## Ce qu'il faut savoir

- `nombre` : combien de caractères garder, de 0 à 255.
- Si le texte est plus court, il est rendu entier.

## Exemple

```basic
10 REM LEFT$ et RIGHT$
20 MODE 1:A$="AMSTRAD CPC 6128"
30 PRINT LEFT$(A$,7)
40 PRINT RIGHT$(A$,4)
50 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
60 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
70 GOTO 20
```

**Ce que vous verrez :** « AMSTRAD » puis « 6128 ».

## Sur la cartouche GX4000

Oui.

## Voir aussi

MID$, LEN, INSTR.
