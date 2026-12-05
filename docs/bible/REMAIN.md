# REMAIN

**Rôle :** arrête une minuterie (AFTER ou EVERY) et donne le temps qu'il lui restait.

**Écriture :**

```
REMAIN(minuterie)
```

## Ce qu'il faut savoir

- `minuterie` : 0 à 3.
- Le résultat est en 50es de seconde ; 0 si la minuterie ne tournait pas.

## Exemple

```basic
10 REM REMAIN : arreter une alarme avant l'heure
20 MODE 1
30 AFTER 500 GOSUB 200
40 PRINT "ALARME DANS 10 SECONDES : ESPACE POUR L'ARRETER"
50 IF INKEY(47) THEN 50
60 PRINT "ARRETEE, IL RESTAIT";REMAIN(0);"CINQUANTIEMES"
70 WHILE INKEY(47)=0:WEND
80 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
90 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
100 GOTO 20
200 PRINT "DRING !":RETURN
```

**Ce que vous verrez :** si vous appuyez sur ESPACE avant 10 secondes, « ARRETEE, IL RESTAIT … » ; sinon « DRING ! ».

## Sur la cartouche GX4000

Oui.

## Voir aussi

AFTER, EVERY.
