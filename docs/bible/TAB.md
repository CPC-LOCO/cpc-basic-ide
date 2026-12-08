# TAB, SPC, ZONE

**Rôle :** TAB et SPC placent le texte dans un PRINT ; ZONE règle la largeur des colonnes de la virgule.

**Écriture :**

```
PRINT TAB(colonne); ...
PRINT SPC(nombre); ...
ZONE largeur
```

## Ce qu'il faut savoir

- **TAB(n)** avance jusqu'à la colonne n (à la ligne suivante si on l'a déjà dépassée).
- **SPC(n)** écrit n espaces.
- **ZONE n** : la virgule de PRINT avance aux colonnes 1, n+1, 2n+1… (13 au départ), de 1 à 255.

## Exemple

```basic
10 REM TAB, SPC et ZONE
20 MODE 1
30 PRINT "         1         2         3         4";
40 PRINT "1234567890123456789012345678901234567890";
50 PRINT "A";TAB(10);"COLONNE 10"
60 PRINT "B";SPC(5);"5 ESPACES"
70 ZONE 8:PRINT 1,2,3,4
80 ZONE 13
90 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
100 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
110 GOTO 20
```

**Ce que vous verrez :** en haut, une règle qui numérote les colonnes. « COLONNE 10 » commence sous le 10 de la règle ; « 5 ESPACES » commence sous le 7 (le B, puis cinq espaces) ; les chiffres 1, 2, 3 et 4 sont sous les colonnes 2, 10, 18 et 26.

## Sur la cartouche GX4000

Oui.

## Voir aussi

PRINT, POS.
