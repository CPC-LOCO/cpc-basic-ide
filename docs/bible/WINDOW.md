# WINDOW, WINDOW SWAP

**Rôle :** WINDOW découpe une fenêtre de texte dans l'écran ; WINDOW SWAP échange deux fenêtres.

**Écriture :**

```
WINDOW [#fenêtre,] gauche, droite, haut, bas
WINDOW SWAP fenêtre [, fenêtre]
```

## Ce qu'il faut savoir

- Il y a 8 fenêtres, #0 à #7 ; #0 est celle de PRINT sans numéro. Au départ, toutes couvrent l'écran.
- Les bords sont en colonnes et en lignes, à partir de 1.
- Chaque fenêtre a son curseur, son PEN et son PAPER ; `PRINT #1`, `LOCATE #1`, `CLS #1`, `PEN #1`… s'adressent à la fenêtre #1.
- Quand une fenêtre est pleine, seul son contenu défile vers le haut.
- MODE remet toutes les fenêtres à l'écran entier.
- Pour les petits caractères de TYPO, la zone s'appelle BLOC ★.

## Exemple

```basic
10 REM WINDOW : deux fenetres qui defilent chacune de son cote
20 MODE 1:INK 0,1:INK 1,24:INK 2,20:INK 3,6
30 WINDOW #1,1,19,3,22:PAPER #1,2:PEN #1,0:CLS #1
40 WINDOW #2,22,40,3,22:PAPER #2,3:CLS #2
50 FOR I=1 TO 30
60 PRINT #1,"GAUCHE";I
70 PRINT #2,"DROITE";I*2
80 NEXT
90 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
100 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
110 GOTO 20
```

**Ce que vous verrez :** deux rectangles, bleu clair à gauche et rouge à droite ; chacun se remplit de lignes et défile pour son compte.

## Sur la cartouche GX4000

Oui.

## Voir aussi

PRINT, LOCATE, CLS, BLOC ★.
