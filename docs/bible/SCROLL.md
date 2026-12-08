# SCROLL ★

> ★ : ajout du projet (n'existe pas dans le Locomotive BASIC).

**Rôle :** fait défiler une zone de l'écran, au point près : pour un décor qui bouge.

**Écriture :**

```
SCROLL x, y, largeur, hauteur, dx, dy [, boucle]
```

## Ce qu'il faut savoir

- x, y, largeur, hauteur : la zone, en points du MODE, depuis le coin en haut à gauche (comme BOX) ; largeur 1 à 640, hauteur 1 à 200.
- dx : le pas vers la droite (négatif : vers la gauche) ; dy : vers le bas (négatif : vers le haut).
- `boucle` : 0 (au départ) la bande qui apparaît prend l'encre de GRAPHICS PAPER ; 1 ce qui sort d'un côté revient de l'autre.
- Chaque SCROLL attend lui-même l'image suivante s'il a déjà servi pendant l'image en cours : le mouvement est régulier sans FRAME.
- La zone est arrondie aux octets entiers de l'écran à gauche et à droite.

## Exemple

```basic
10 REM SCROLL : un sol raye qui defile vers la gauche
20 MODE 1:INK 0,1:INK 1,24:INK 2,20:INK 3,6
30 FOR X=0 TO 300 STEP 20:BOX X,150,X+9,199,2,2:NEXT
40 LOCATE 1,1:PRINT "ESPACE : ARRETER";
50 WHILE INKEY(47)=0:WEND
60 WHILE INKEY(47)
70 SCROLL 0,150,320,50,-2,0,1
80 WEND:WHILE INKEY(47)=0:WEND
90 GOTO 20
```

**Ce que vous verrez :** des bandes bleu clair en bas de l'écran qui défilent vers la gauche, jusqu'à ce que vous appuyiez sur ESPACE.

## Sur la cartouche GX4000

Oui.

## Voir aussi

SPRITE ★, BOX ★, FRAME.
