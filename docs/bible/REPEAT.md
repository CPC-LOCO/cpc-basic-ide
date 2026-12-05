# REPEAT … UNTIL ★

> ★ : ajout du projet (n'existe pas dans le Locomotive BASIC).

**Rôle :** répète des instructions jusqu'à ce qu'une condition devienne vraie.

**Écriture :**

```
REPEAT
  instructions
UNTIL condition
```

## Ce qu'il faut savoir

- La condition est regardée **après** chaque tour : les instructions sont faites au moins une fois.
- C'est le contraire de WHILE : on s'arrête quand la condition est vraie.

## Exemple

```basic
10 REM REPEAT : tirer des des jusqu'a faire 6
20 MODE 1:N=0
30 REPEAT
40 D=RANDOM(1,6):N=N+1:PRINT D;
50 UNTIL D=6
60 PRINT:PRINT "6 OBTENU EN";N;"LANCERS"
70 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
80 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
90 GOTO 20
```

**Ce que vous verrez :** une suite de dés tirés au hasard qui finit par un 6, puis le nombre de lancers.

## Sur la cartouche GX4000

Oui.

## Voir aussi

WHILE, DO ★, FOR.
