# INSTR

**Rôle :** cherche un texte dans un autre et donne sa place.

**Écriture :**

```
INSTR([début,] texte, texte cherché)
```

## Ce qu'il faut savoir

- Le résultat est la place du premier caractère trouvé (à partir de 1), ou 0 si rien n'est trouvé.
- `début` : la place d'où commencer la recherche.
- Les majuscules et les minuscules sont différentes.

## Exemple

```basic
10 REM INSTR : chercher un mot
20 MODE 1:A$="LE CPC 6128 ET LE CPC 464"
30 P=INSTR(A$,"CPC")
40 PRINT "PREMIER CPC EN";P
50 PRINT "SUIVANT EN";INSTR(P+1,A$,"CPC")
60 PRINT "PCW :";INSTR(A$,"PCW")
70 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
80 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
90 GOTO 20
```

**Ce que vous verrez :** « PREMIER CPC EN 4 », « SUIVANT EN 19 », « PCW : 0 ».

## Sur la cartouche GX4000

Oui.

## Voir aussi

MID$, LEFT$.
