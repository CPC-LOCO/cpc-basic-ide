# DO … LOOP ★

> ★ : ajout du projet (n'existe pas dans le Locomotive BASIC).

**Rôle :** répète des instructions sans fin, ou avec une condition au début ou à la fin.

**Écriture :**

```
DO [WHILE condition | UNTIL condition]
  instructions
LOOP [WHILE condition | UNTIL condition]
```

## Ce qu'il faut savoir

- Sans condition, la boucle ne s'arrête jamais : pratique pour la boucle principale d'un jeu ; on en sort avec EXIT ★.
- Une seule condition par boucle, au début (regardée avant chaque tour) ou à la fin (après chaque tour).
- WHILE : on continue tant que c'est vrai ; UNTIL : on s'arrête quand c'est vrai.

## Exemple

```basic
10 REM DO LOOP : compter jusqu'a l'appui sur ESPACE
20 MODE 1:PRINT "APPUYEZ SUR ESPACE POUR ARRETER"
30 N=0
40 DO
50 N=N+1:LOCATE 1,3:PRINT N
60 LOOP UNTIL INKEY(47)=0
70 WHILE INKEY(47)=0:WEND
80 PRINT "ARRETE A";N
90 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
100 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
110 GOTO 20
```

**Ce que vous verrez :** un nombre qui grandit très vite, et qui s'arrête dès l'appui sur ESPACE.

## Sur la cartouche GX4000

Oui.

## Voir aussi

WHILE, REPEAT ★, EXIT ★.
