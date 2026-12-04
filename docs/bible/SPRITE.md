# SPRITE ★

> ★ : commande ajoutée par le projet (elle n'existe pas dans le Locomotive BASIC).

**Rôle :** montre, déplace ou cache un sprite dessiné par DEFSPR.

**Écriture :**

```
SPRITE numéro, x, y
SPRITE numéro
```

## Les valeurs

| Valeur | Ce que c'est | Permis |
|---|---|---|
| `numéro` | le numéro du sprite | 1 à 16 |
| `x, y` | la place du coin en haut à gauche du sprite | nombres entiers |

Les coordonnées sont des **points du MODE**, comptés depuis le **coin en haut à gauche** de l'écran : x de 0 à 159 (MODE 0), 0 à 319 (MODE 1) ou 0 à 639 (MODE 2) ; y de 0 à 199.

## Ce qu'il faut savoir

- `SPRITE n, x, y` montre le sprite, ou le déplace s'il est déjà montré ; `SPRITE n` le cache.
- Le décor sous le sprite est gardé, puis remis quand il bouge ou se cache.
- Quand deux sprites se croisent, le plus grand numéro passe devant.
- Un sprite qui dépasse de l'écran n'est pas montré.
- FRAME avant de déplacer un sprite donne un mouvement régulier.

## Exemple

```basic
10 REM SPRITE : un envahisseur traverse l'ecran
20 MODE 1:INK 0,1:INK 1,24:INK 2,20:INK 3,6
30 DEFSPR 1,"..3333..",".333333.","33.33.33","33333333",".3.33.3.","3......3"
40 BOX 0,90,319,110,2,2
50 FOR X=0 TO 300 STEP 2
60 FRAME:SPRITE 1,X,97
70 NEXT
80 SPRITE 1
90 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
100 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
110 GOTO 20
```

**Ce que vous verrez :** sur une bande bleu clair, un envahisseur rouge glisse de gauche à droite sans abîmer la bande, puis disparaît.

## Sur la cartouche GX4000

Oui.

## Voir aussi

DEFSPR ★, COLLIDE ★, FRAME.
