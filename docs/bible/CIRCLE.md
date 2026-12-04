# CIRCLE ★

> ★ : commande ajoutée par le projet (elle n'existe pas dans le Locomotive BASIC).

**Rôle :** dessine un rond : seulement son contour, ou son contour et son intérieur.

**Écriture :**

```
CIRCLE x, y, rayon [, stylo [, remplissage]]
```

## Les valeurs

| Valeur | Ce que c'est | Permis |
|---|---|---|
| `x, y` | le centre | n'importe quel nombre ; ce qui sort de l'écran n'est pas dessiné |
| `rayon` | le rayon, compté en lignes de l'écran | 0 à 1000 |
| `stylo` | facultatif : l'encre du contour | 0 à 15 |
| `remplissage` | facultatif : l'encre de l'intérieur | 0 à 15 |

Les coordonnées sont des **points du MODE**, comptés depuis le **coin en haut à gauche** de l'écran : x de 0 à 159 (MODE 0), 0 à 319 (MODE 1) ou 0 à 639 (MODE 2) ; y de 0 à 199.

## Ce qu'il faut savoir

- Comme BOX : sans stylo, le contour prend le stylo du dessin ; avec deux stylos, contour et intérieur.
- Le rond est dessiné pour un **vrai moniteur Amstrad**, où les points sont un peu plus étroits que hauts : dans un émulateur aux points carrés, il paraît environ 8 % plus large que haut. C'est voulu.
- Un rayon calculé hors de 0 à 1000 arrête le programme avec « Improper argument ».
- Très rapide : écriture directe dans l'écran, aucun point dessiné deux fois.

## Exemple

```basic
10 REM CIRCLE : un contour, puis un rond plein
20 MODE 1:INK 0,1:INK 1,24:INK 2,20:INK 3,6
30 CIRCLE 80,100,60
40 CIRCLE 240,100,60,3,2
50 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
60 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
70 GOTO 20
```

**Ce que vous verrez :** à gauche, un cercle jaune ; à droite, un disque bleu clair bordé de rouge.

## Sur la cartouche GX4000

Oui.

## Erreurs possibles

| Ce qui est écrit | Message |
|---|---|
| `CIRCLE 80,100` | « le nombre de valeurs est incorrect. Écrivez CIRCLE x, y, rayon (0 à 1000) [, stylo [, remplissage]]. » |
| `CIRCLE 80,100,1200` | « la valeur 1200 n'est pas permise. Valeurs possibles : 0 à 1000. » |

## Voir aussi

ELLIPSE ★, BOX ★, STAR ★.
