# LET

**Rôle :** donne une valeur à une variable.

**Écriture :**

```
[LET] variable = valeur
```

## Ce qu'il faut savoir

- Le mot LET est facultatif : `LET A=5` et `A=5` font la même chose.
- La valeur peut être un nombre, un texte, une autre variable ou un calcul.
- Un texte ne va que dans une variable texte (`A$`), un nombre dans une variable nombre.

## Exemple

```basic
10 REM LET : avec ou sans le mot LET
20 MODE 1
30 LET A=10
40 B=A*3+1
50 LET N$="SCORE"
60 PRINT N$;B
70 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
80 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
90 GOTO 20
```

**Ce que vous verrez :** « SCORE 31 ».

## Sur la cartouche GX4000

Oui.

## Voir aussi

Les variables, DIM.
