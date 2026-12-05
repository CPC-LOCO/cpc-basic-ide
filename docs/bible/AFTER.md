# AFTER, EVERY

**Rôle :** appellent un sous-programme après un temps (AFTER), ou à intervalles réguliers (EVERY), pendant que le programme continue.

**Écriture :**

```
AFTER durée [, minuterie] GOSUB numéro de ligne
EVERY durée [, minuterie] GOSUB numéro de ligne
```

## Ce qu'il faut savoir

- `durée` en 50es de seconde (50 = une seconde).
- 4 minuteries, de 0 à 3 (0 si on n'en donne pas) ; la 3 est la plus prioritaire.
- AFTER appelle une seule fois ; EVERY recommence sans arrêt (REMAIN l'arrête).
- Le sous-programme finit par RETURN ; le programme reprend là où il en était.
- L'appel se fait au début d'une ligne ou en fin de boucle (NEXT, WEND, UNTIL, LOOP) ; DI le retient, EI le laisse partir.

## Exemple

```basic
10 REM EVERY et AFTER : une horloge, et une alarme
20 MODE 1:S=0
30 EVERY 50,1 GOSUB 100
40 AFTER 250,2 GOSUB 200
50 N=N+1:LOCATE 1,10:PRINT "LE PROGRAMME COMPTE :";N
60 IF INKEY(47) THEN 50
70 R=REMAIN(1)
80 WHILE INKEY(47)=0:WEND
90 GOTO 20
100 S=S+1:LOCATE 1,3:PRINT "SECONDES :";S:RETURN
200 LOCATE 1,5:PRINT "5 SECONDES : DRING !":RETURN
```

**Ce que vous verrez :** les secondes qui défilent, « 5 SECONDES : DRING ! » au bout de 5 secondes, et un compteur qui ne s'arrête pas pendant ce temps ; ESPACE arrête l'horloge et recommence.

## Sur la cartouche GX4000

Oui.

## Voir aussi

REMAIN, DI, ON SQ GOSUB.
