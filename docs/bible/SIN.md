# SIN, COS, TAN, ATN, DEG, RAD

**Rôle :** les fonctions des angles ; DEG et RAD choisissent l'unité des angles.

**Écriture :**

```
SIN(angle)
COS(angle)
TAN(angle)
ATN(valeur)
DEG
RAD
```

## Ce qu'il faut savoir

- Au départ, les angles sont en radians (RAD) ; après **DEG**, en degrés.
- Calculés à virgule par la ROM du CPC : précis mais lents (environ 14 millièmes de seconde chacun). Pour un jeu, ISIN et ICOS ★ sont bien plus rapides.

## Exemple

```basic
10 REM SIN et COS en degres : un rond de points
20 MODE 1:DEG
30 FOR A=0 TO 350 STEP 10
40 PLOT 320+150*COS(A),200+150*SIN(A),1
50 NEXT
60 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
70 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
80 GOTO 20
```

**Ce que vous verrez :** 36 points jaunes disposés en rond au milieu de l'écran.

## Sur la cartouche GX4000

Oui.

## Voir aussi

ISIN ★, CIRCLE ★.
