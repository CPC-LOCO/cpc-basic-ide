# GOTO

**Rôle :** continue le programme à une autre ligne.

**Écriture :**

```
GOTO numéro de ligne
```

## Ce qu'il faut savoir

- Le numéro est écrit en chiffres (de 1 à 65529) et la ligne doit exister : sinon, le compilateur le dit avant de créer la disquette.
- `GO TO` en deux mots est accepté.
- Après `IF … THEN` ou `ELSE`, le mot GOTO peut être sauté : `IF A=1 THEN 100 ELSE 200`.
- Dans un programme compilé, un GOTO ne coûte presque rien.

## Exemple

```basic
10 REM GOTO : une boucle qui compte jusqu'a 10
20 MODE 1:N=0
30 N=N+1:PRINT N;
40 IF N<10 THEN GOTO 30
50 PRINT:PRINT "FINI"
60 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
70 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
80 GOTO 20
```

**Ce que vous verrez :** «  1  2  3  4  5  6  7  8  9  10 » puis « FINI ».

## Sur la cartouche GX4000

Oui.

## Erreurs possibles

| Ce qui est écrit | Ce qui se passe |
|---|---|
| `GOTO 500` sans ligne 500 | le compilateur dit que la ligne 500 n'existe pas |

## Voir aussi

GOSUB, ON, IF, et les boucles FOR, WHILE, REPEAT ★, DO ★, souvent plus claires qu'un GOTO.
