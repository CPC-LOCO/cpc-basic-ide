# LOCATE, CLS

**Rôle :** LOCATE place le curseur du texte ; CLS efface la fenêtre de texte.

**Écriture :**

```
LOCATE [#fenêtre,] colonne, ligne
CLS [#fenêtre]
```

## Ce qu'il faut savoir

- La colonne et la ligne commencent à 1, en haut à gauche de la fenêtre (de 1 à 20, 40 ou 80 colonnes selon le MODE, et 1 à 25 lignes).
- Une position hors de la fenêtre est ramenée dedans par le CPC ; un nombre calculé hors de 1 à 255 arrête le programme avec « Improper argument ».
- CLS efface avec la couleur de PAPER et remet le curseur en haut à gauche.
- La barre d'état de l'éditeur montre la largeur du MODE ([Larg : N]) pour aider à centrer un texte.

## Exemple

```basic
10 REM LOCATE : un texte au milieu de l'ecran
20 MODE 1:CLS
30 LOCATE 15,12:PRINT "AU MILIEU"
40 LOCATE 1,1:PRINT "EN HAUT A GAUCHE"
50 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
60 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
70 GOTO 20
```

**Ce que vous verrez :** « EN HAUT A GAUCHE » dans le coin, et « AU MILIEU » au centre de l'écran.

## Sur la cartouche GX4000

Oui.

## Voir aussi

PRINT, WINDOW, POS, MODE.
