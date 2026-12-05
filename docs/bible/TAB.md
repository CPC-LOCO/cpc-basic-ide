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
30 PRINT "A";TAB(10);"COLONNE 10"
40 PRINT "B";SPC(5);"5 ESPACES"
50 ZONE 8:PRINT 1,2,3,4
60 ZONE 13
70 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
80 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
90 GOTO 20
```

**Ce que vous verrez :** « COLONNE 10 » commence à la colonne 10 ; « 5 ESPACES » est séparé du B par cinq espaces ; 1, 2, 3, 4 sont espacés de 8 colonnes.

## Sur la cartouche GX4000

Oui.

## Voir aussi

PRINT, POS.
