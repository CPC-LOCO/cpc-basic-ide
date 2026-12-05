# JOY

**Rôle :** lit une manette.

**Écriture :**

```
JOY(manette)
```

## Ce qu'il faut savoir

- `manette` : 0 pour la première, 1 pour la seconde.
- Le résultat additionne : **1** haut, **2** bas, **4** gauche, **8** droite, **16** tir 1, **32** tir 2.
- On teste une direction avec AND : `IF JOY(0) AND 16 THEN …` (le tir est appuyé).

## Exemple

```basic
10 REM JOY : l'etat de la manette 0
20 MODE 1:PRINT "BOUGEZ LA MANETTE (ESPACE : FIN)"
30 J=JOY(0)
40 LOCATE 1,5:PRINT "JOY(0) =";J;"   "
50 LOCATE 1,7
60 IF J AND 1 THEN PRINT "HAUT   "; ELSE PRINT "       ";
70 IF J AND 2 THEN PRINT "BAS   "; ELSE PRINT "      ";
80 IF J AND 16 THEN PRINT "TIR"; ELSE PRINT "   ";
90 IF INKEY(47) THEN 30
100 WHILE INKEY(47)=0:WEND
110 GOTO 20
```

**Ce que vous verrez :** le nombre rendu par JOY(0) et les mots HAUT, BAS, TIR selon la manette ; dans un émulateur, la manette se joue souvent avec les touches du pavé numérique ou les flèches (voir ses réglages).

## Sur la cartouche GX4000

Oui : les deux manettes de la console.

## Voir aussi

INKEY.
