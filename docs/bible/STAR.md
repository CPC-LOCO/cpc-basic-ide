# STAR ★

> ★ : commande ajoutée par le projet (elle n'existe pas dans le Locomotive BASIC). Elle vient de la bibliothèque **GRAPHIQUE** (fenêtre des bibliothèques : Maj+F4).

**Rôle :** dessine une étoile, ou un polygone : contour seul, ou contour et intérieur.

**Écriture :**

```
STAR x, y, rayon interne, rayon externe, pointes [, stylo] [, remplissage] [, angle]
```

## Les valeurs

| Valeur | Ce que c'est | Permis |
|---|---|---|
| `x, y` | le centre | n'importe quel nombre |
| `rayon interne` | la distance du centre aux creux | 0 à 1000 |
| `rayon externe` | la distance du centre aux pointes | 0 à 1000 |
| `pointes` | le nombre de pointes | 2 à 16 |
| `stylo` | facultatif : l'encre du contour | 0 à 15 |
| `remplissage` | facultatif : l'encre de l'intérieur | 0 à 15 |
| `angle` | facultatif : la rotation, en degrés ; 0 = une pointe en haut | n'importe quel nombre entier |

Les coordonnées sont des **points du MODE**, comptés depuis le **coin en haut à gauche** de l'écran : x de 0 à 159 (MODE 0), 0 à 319 (MODE 1) ou 0 à 639 (MODE 2) ; y de 0 à 199.

## Ce qu'il faut savoir

- Un polygone s'obtient avec un rayon interne assez grand : par exemple 5 pointes avec un rayon interne égal à 0,81 fois le rayon externe donne un pentagone.
- Une place peut rester vide : `STAR 160,100,30,80,5,,2`.
- Comme CIRCLE, l'étoile est dessinée pour un vrai moniteur Amstrad.

## Exemple

```basic
10 REM STAR : une etoile vide et une etoile pleine
20 MODE 1:INK 0,1:INK 1,24:INK 2,20:INK 3,6
30 STAR 80,100,25,70,5
40 STAR 240,100,30,70,8,3,2,22
50 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
60 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
70 GOTO 20
```

**Ce que vous verrez :** à gauche, une étoile jaune à 5 pointes ; à droite, une étoile bleu clair à 8 pointes, bordée de rouge et un peu tournée.

## Sur la cartouche GX4000

Oui.

## Voir aussi

CIRCLE ★, ELLIPSE ★, BOX ★.
