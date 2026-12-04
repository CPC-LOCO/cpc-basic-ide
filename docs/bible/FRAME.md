# FRAME

**Rôle :** attend le début de l'image suivante (le retour du balayage de l'écran, 50 fois par seconde).

**Écriture :**

```
FRAME
```

## Ce qu'il faut savoir

- Changer l'écran juste après FRAME évite que l'image tremble ou se coupe pendant un mouvement.
- Une boucle avec un seul FRAME tourne au plus 50 fois par seconde : c'est aussi un moyen simple de régler la vitesse d'un jeu.

## Exemple

```basic
10 REM FRAME : une balle qui traverse l'ecran sans trembler
20 MODE 1:INK 0,1:INK 1,24:INK 2,20:INK 3,6
30 FOR X=0 TO 600 STEP 4
40 FRAME:PLOT X-4,200,0:PLOT X,200,1
50 NEXT
60 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
70 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
80 GOTO 20
```

**Ce que vous verrez :** un point jaune qui avance de gauche à droite, à vitesse régulière.

## Sur la cartouche GX4000

Oui.

## Voir aussi

SPRITE ★, PAUSE ★.
