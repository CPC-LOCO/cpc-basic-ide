# ORIGIN

**Rôle :** change le point de départ (0, 0) des coordonnées du dessin, et peut limiter le dessin à une fenêtre graphique.

**Écriture :**

```
ORIGIN x, y [, gauche, droite, haut, bas]
```

## Les valeurs

| Valeur | Ce que c'est | Permis |
|---|---|---|
| `x, y` | la place de la nouvelle origine, comptée depuis le coin en bas à gauche de l'écran | nombres entiers |
| `gauche, droite, haut, bas` | facultatif : les bords de la fenêtre graphique (toujours comptés depuis le coin de l'écran) | nombres entiers |

## Ce qu'il faut savoir

- Il faut 2 valeurs ou 6 valeurs (3, 4 ou 5 sont refusées).
- Avec une fenêtre graphique, les traits sont coupés à ses bords, et CLG n'efface qu'elle.
- Avec 2 valeurs, la fenêtre graphique reste celle d'avant.
- Les commandes de dessin du projet (BOX, CIRCLE, ELLIPSE, SPRITE...) ne suivent pas ORIGIN : elles comptent toujours depuis le coin en haut à gauche de l'écran.

## Exemple

```basic
10 REM ORIGIN : une fenetre graphique au milieu de l'ecran
20 MODE 1:INK 0,1:INK 1,24:INK 2,20:INK 3,6
30 ORIGIN 0,0,100,540,300,100
40 CLG 2
50 FOR X=0 TO 639 STEP 20:MOVE X,0:DRAW 639-X,399,3:NEXT
60 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
70 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
80 GOTO 20
```

**Ce que vous verrez :** un rectangle bleu clair au milieu de l'écran, rempli de traits rouges croisés qui s'arrêtent net à ses bords.

## Sur la cartouche GX4000

Oui.

## Erreurs possibles

| Ce qui est écrit | Message |
|---|---|
| `ORIGIN 0,0,100` | « le nombre de valeurs est incorrect. Écrivez ORIGIN x, y [, gauche, droite, haut, bas]. » |

## Voir aussi

CLG, MOVE, DRAW, WINDOW.
