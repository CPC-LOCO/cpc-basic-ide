# EXIT, CONTINUE ★

> ★ : ajout du projet (n'existe pas dans le Locomotive BASIC).

**Rôle :** EXIT sort d'une boucle tout de suite ; CONTINUE passe tout de suite au tour suivant.

**Écriture :**

```
EXIT [FOR | WHILE | REPEAT | DO]
CONTINUE [FOR | WHILE | REPEAT | DO]
```

## Ce qu'il faut savoir

- Sans précision, ils concernent la boucle la plus proche ; avec un mot (`EXIT FOR`), la plus proche de ce genre.
- Ils marchent dans FOR, WHILE, REPEAT et DO, souvent après un IF.
- CONTINUE revient au test de la boucle (le NEXT pour un FOR).

## Exemple

```basic
10 REM EXIT et CONTINUE : les nombres impairs, jusqu'a 15
20 MODE 1
30 FOR I=1 TO 100
40 IF I MOD 2=0 THEN CONTINUE
50 IF I>15 THEN EXIT
60 PRINT I;
70 NEXT
80 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
90 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
100 GOTO 20
```

**Ce que vous verrez :** «  1  3  5  7  9  11  13  15 ».

## Sur la cartouche GX4000

Oui.

## Voir aussi

FOR, WHILE, REPEAT ★, DO ★.
