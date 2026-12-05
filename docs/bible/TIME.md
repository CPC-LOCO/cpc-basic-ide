# TIME

**Rôle :** donne le temps écoulé depuis l'allumage, en 300es de seconde.

**Écriture :**

```
TIME
```

## Ce qu'il faut savoir

- Pour mesurer une durée : `T=TIME` au départ, puis `TIME-T` (300 = une seconde).
- **Sans le réglage F8**, TIME garde les 16 bits du bas : il repart de l'autre côté toutes les 3 minutes 38 environ, mais `TIME-T` reste juste pour des durées plus courtes, et c'est rapide.
- **Avec F8**, TIME est complet (nombre à virgule), comme le vrai BASIC.

## Exemple

```basic
10 REM TIME : combien de temps pour appuyer sur ESPACE ?
20 MODE 1:PRINT "APPUYEZ SUR ESPACE LE PLUS VITE POSSIBLE"
30 T=TIME
40 WHILE INKEY(47):WEND
50 PRINT "TEMPS :";(TIME-T)/3;"CENTIEMES DE SECONDE"
60 WHILE INKEY(47)=0:WEND
70 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
80 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
90 GOTO 20
```

**Ce que vous verrez :** le temps mis à appuyer sur ESPACE, en centièmes de seconde.

## Sur la cartouche GX4000

Oui.

## Voir aussi

PAUSE ★, AFTER, EVERY.
