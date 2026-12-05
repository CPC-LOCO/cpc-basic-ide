# PAUSE ★

> ★ : ajout du projet (n'existe pas dans le Locomotive BASIC).

**Rôle :** attend un temps donné.

**Écriture :**

```
PAUSE [heures,] [minutes,] secondes
```

## Ce qu'il faut savoir

- Une valeur : des secondes ; deux : minutes et secondes ; trois : heures, minutes et secondes (`PAUSE 1,30` : une minute et demie).
- Chaque valeur va de 0 à 32767 ; une valeur calculée négative arrête le programme avec « Improper argument ».
- Pendant l'attente, les sons continuent, et EVERY, AFTER, ON SQ et ESC marchent comme entre deux lignes.
- Le temps est mesuré par l'horloge du CPC : pas de dérive, même pour une longue attente.

## Exemple

```basic
10 REM PAUSE : compte a rebours
20 MODE 1
30 FOR I=5 TO 1 STEP -1
40 LOCATE 18,12:PRINT I;
50 PAUSE 1
60 NEXT
70 LOCATE 16,12:PRINT "PARTEZ !"
80 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
90 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
100 GOTO 20
```

**Ce que vous verrez :** 5, 4, 3, 2, 1 au centre de l'écran, une seconde chacun, puis « PARTEZ ! ».

## Sur la cartouche GX4000

Oui.

## Voir aussi

CLIC ★, FRAME, TIME.
