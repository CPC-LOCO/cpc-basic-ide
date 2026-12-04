# BOX ★

> ★ : commande ajoutée par le projet (elle n'existe pas dans le Locomotive BASIC).

**Rôle :** dessine un rectangle : seulement son contour, ou son contour et son intérieur.

**Écriture :**

```
BOX x1, y1, x2, y2 [, stylo [, remplissage]]
```

## Les valeurs

| Valeur | Ce que c'est | Permis |
|---|---|---|
| `x1, y1` | un coin du rectangle | n'importe quel nombre ; ce qui sort de l'écran n'est pas dessiné |
| `x2, y2` | le coin opposé | idem ; les coins peuvent être donnés dans n'importe quel ordre |
| `stylo` | facultatif : l'encre du contour | 0 à 15 |
| `remplissage` | facultatif : l'encre de l'intérieur | 0 à 15 |

Les coordonnées sont des **points du MODE**, comptés depuis le **coin en haut à gauche** de l'écran :

| MODE | x (largeur) | y (hauteur) |
|---|---|---|
| 0 | 0 à 159 | 0 à 199 |
| 1 | 0 à 319 | 0 à 199 |
| 2 | 0 à 639 | 0 à 199 |

## Ce qu'il faut savoir

- **4 valeurs :** le contour, avec le stylo du tracé (celui de PLOT et DRAW, réglé par GRAPHICS PEN).
- **5 valeurs :** le contour, avec le stylo donné.
- **6 valeurs :** le contour avec le 5e nombre, l'intérieur avec le 6e.
- BOX écrit directement dans l'écran : il est très rapide, et aucun point n'est dessiné deux fois.
- Attention : les commandes du Locomotive BASIC (PLOT, DRAW, MOVE...) comptent depuis le coin **en bas** à gauche, en 640 × 400. BOX, comme toutes les commandes de dessin ajoutées par le projet, compte depuis le coin **en haut** à gauche, en points du MODE.

## Exemple

```basic
10 REM BOX : trois rectangles, du contour seul au rectangle plein
20 MODE 1:INK 0,1:INK 1,24:INK 2,20:INK 3,6
30 REM 4 valeurs : contour au stylo du trace (1, jaune)
40 BOX 10,10,309,189
50 REM 5 valeurs : contour rouge (stylo 3)
60 BOX 40,40,279,159,3
70 REM 6 valeurs : contour jaune, interieur bleu clair (stylo 2)
80 BOX 80,70,239,129,1,2
90 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
100 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
110 GOTO 20
```

**Ce que vous verrez :** sur fond bleu foncé, un grand cadre jaune près des bords de l'écran, un cadre rouge à l'intérieur, et au centre un rectangle bleu clair bordé de jaune.

## Sur la cartouche GX4000

Oui, BOX marche de la même façon.

## Erreurs possibles

| Ce qui est écrit | Message | Correction |
|---|---|---|
| `BOX 10,10,100` | « le nombre de valeurs est incorrect. Écrivez BOX x1, y1, x2, y2 [, stylo [, remplissage]]. » | il faut au moins 4 valeurs : `BOX 10,10,100,50` |
| `BOX 10,10,100,50,16` | « la valeur 16 n'est pas permise. Valeurs possibles : 0 à 15. » | un stylo va de 0 à 15 |

## Voir aussi

CIRCLE ★, ELLIPSE ★, STAR ★ (même façon de donner le contour et le remplissage) ; GRAPHICS PEN ; PAINT ★ ; FILL.
