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
30 LOCATE 10,5:PRINT "ICI";
40 C=POS(#0):L=VPOS(#0)
50 LOCATE 1,8:PRINT "COLONNE";C;"LIGNE";L
60 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
70 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
80 GOTO 20
```

**Ce que vous verrez :** « ICI » sur la ligne 5, puis « COLONNE 13 LIGNE 5 ».

## Sur la cartouche GX4000

Oui.

## Voir aussi

LOCATE, TAB.
