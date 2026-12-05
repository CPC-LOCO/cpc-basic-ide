# WHILE … WEND

**Rôle :** répète des instructions tant qu'une condition est vraie.

**Écriture :**

```
WHILE condition
  instructions
WEND
```

## Ce qu'il faut savoir

- La condition est regardée **avant** chaque tour : si elle est fausse dès le départ, rien n'est fait.
- `WHILE INKEY(47):WEND` attend que la barre d'espace soit appuyée (INKEY(47) vaut -1 tant qu'elle ne l'est pas).
- EXIT ★ et CONTINUE ★ marchent aussi.

## Exemple

```basic
10 REM WHILE : doubler un nombre tant qu'il reste petit
20 MODE 1:N=1
30 WHILE N<1000
40 PRINT N;
50 N=N*2
60 WEND
70 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
80 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
90 GOTO 20
```

**Ce que vous verrez :** «  1  2  4  8  16  32  64  128  256  512 ».

## Sur la cartouche GX4000

Oui.

## Voir aussi

REPEAT ★, DO ★, FOR.
