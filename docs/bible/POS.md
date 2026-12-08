# POS, VPOS

**Rôle :** donnent la position du curseur du texte : POS la colonne, VPOS la ligne.

**Écriture :**

```
POS(#fenêtre)
VPOS(#fenêtre)
```

## Ce qu'il faut savoir

- La position est comptée depuis 1, dans la fenêtre donnée (#0 pour l'écran normal).
- `POS(#8)` donne la colonne de l'imprimante.

## Exemple

```basic
10 REM POS et VPOS
20 MODE 1
30 PRINT "         1         2         3         4";
40 PRINT "1234567890123456789012345678901234567890";
50 FOR L=3 TO 6:LOCATE 1,L:PRINT CHR$(48+L);:NEXT
60 LOCATE 10,5:PRINT "ICI";
70 C=POS(#0):L=VPOS(#0)
80 LOCATE 1,8:PRINT "COLONNE";C;"LIGNE";L
90 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
100 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
110 GOTO 20
```

**Ce que vous verrez :** en haut, une règle qui numérote les colonnes ; à gauche, les numéros des lignes 3 à 6. « ICI » commence sous le 10 de la règle, sur la ligne 5. Plus bas : « COLONNE 13 LIGNE 5 », la place du curseur juste après ICI.

## Sur la cartouche GX4000

Oui.

## Voir aussi

LOCATE, TAB.
