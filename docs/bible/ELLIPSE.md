# ELLIPSE ★

> ★ : commande ajoutée par le projet (elle n'existe pas dans le Locomotive BASIC).

**Rôle :** dessine un ovale, droit ou penché : contour seul, ou contour et intérieur.

**Écriture :**

```
ELLIPSE x, y, rayon x, rayon y [, [stylo] [, [remplissage] [, angle]]]
```

## Les valeurs

| Valeur | Ce que c'est | Permis |
|---|---|---|
| `x, y` | le centre | n'importe quel nombre |
| `rayon x, rayon y` | les deux rayons, comptés comme le rayon de CIRCLE | 0 à 1000 |
| `stylo` | facultatif : l'encre du contour | 0 à 15 |
| `remplissage` | facultatif : l'encre de l'intérieur | 0 à 15 |
| `angle` | facultatif : l'inclinaison, en degrés ; positif, le côté droit monte | n'importe quel nombre entier |

Les coordonnées sont des **points du MODE**, comptés depuis le **coin en haut à gauche** de l'écran : x de 0 à 159 (MODE 0), 0 à 319 (MODE 1) ou 0 à 639 (MODE 2) ; y de 0 à 199.

## Ce qu'il faut savoir

- Une place peut rester vide : `ELLIPSE 160,100,60,20,,,30` (ovale penché, contour au stylo du dessin).
- Deux rayons égaux donnent exactement le rond de CIRCLE.
- Comme CIRCLE, il est dessiné pour un vrai moniteur Amstrad.
- Avec le réglage F3 sur « place », CIRCLE utilise le dessin d'ELLIPSE quand le programme a les deux (le programme est plus petit).

## Exemple

```basic
10 REM ELLIPSE : un ovale qui tourne
20 MODE 1:INK 0,1:INK 1,24:INK 2,20:INK 3,6
30 FOR A=0 TO 170 STEP 10
40 CLG:ELLIPSE 160,100,90,30,1,2,A
50 FRAME:FRAME:FRAME:FRAME:FRAME
60 NEXT
70 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
80 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
90 GOTO 20
```

**Ce que vous verrez :** un ovale bleu clair bordé de jaune qui tourne sur lui-même au centre de l'écran.

## Sur la cartouche GX4000

Oui.

## Voir aussi

CIRCLE ★, STAR ★, BOX ★.
