# MID$

**Rôle :** donne un morceau d'un texte ; écrit à gauche du signe =, remplace un morceau.

**Écriture :**

```
MID$(texte, début [, longueur])
MID$(variable$, début [, longueur]) = texte
```

## Ce qu'il faut savoir

- `début` : la place du premier caractère, à partir de 1 ; sans longueur, jusqu'à la fin.
- `MID$(A$,3,2)="XY"` remplace 2 caractères de A$ à partir du 3e, sans changer la longueur de A$.

## Exemple

```basic
10 REM MID$ : lire et remplacer un morceau
20 MODE 1:A$="AMSTRAD CPC"
30 PRINT MID$(A$,3,4)
40 MID$(A$,9,3)="PCW"
50 PRINT A$
60 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
70 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
80 GOTO 20
```

**Ce que vous verrez :** « STRA » puis « AMSTRAD PCW ».

## Sur la cartouche GX4000

Oui.

## Voir aussi

LEFT$, INSTR, LEN.
