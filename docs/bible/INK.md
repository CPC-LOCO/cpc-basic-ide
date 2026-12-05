# INK, BORDER, SPEED INK

**Rôle :** INK donne une couleur à une encre ; BORDER donne la couleur du bord de l'écran ; SPEED INK règle le clignotement.

**Écriture :**

```
INK encre, couleur [, couleur2]
BORDER couleur [, couleur2]
SPEED INK durée1, durée2
```

## Les valeurs

| Valeur | Ce que c'est | Permis |
|---|---|---|
| `encre` | le numéro d'encre (celui de PEN, PAPER, des dessins) | 0 à 15 |
| `couleur` | une des 27 couleurs du CPC (planche dans le menu Aide) | 0 à 26 (27 à 31 permis, comme le CPC) |
| `couleur2` | facultatif : l'encre clignote entre les deux couleurs | 0 à 26 |
| `durée1, durée2` | le temps de chaque couleur, en 50es de seconde | 1 à 255 |

## Ce qu'il faut savoir

- Changer la couleur d'une encre change tout de suite tout ce qui est déjà dessiné avec elle.
- Couleurs utiles : 0 noir, 1 bleu, 2 bleu vif, 3 rouge, 6 rouge vif, 9 vert, 13 gris, 18 vert vif, 20 bleu clair, 24 jaune vif, 26 blanc.
- Au départ, les encres 14 et 15 clignotent.
- Planche des couleurs : menu Aide de l'éditeur.

## Exemple

```basic
10 REM INK, BORDER et SPEED INK
20 MODE 1:INK 0,0:BORDER 0:INK 1,24
30 PRINT "UN TEXTE JAUNE"
40 INK 2,6,24:SPEED INK 25,25
50 PEN 2:PRINT "UN TEXTE QUI CLIGNOTE":PEN 1
60 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
70 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
80 GOTO 20
```

**Ce que vous verrez :** sur fond noir, une ligne jaune, puis une ligne qui passe du rouge au jaune deux fois par seconde.

## Sur la cartouche GX4000

Oui.

## Voir aussi

PEN, PAPER, MODE.
