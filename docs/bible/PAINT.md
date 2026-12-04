# PAINT ★

> ★ : commande ajoutée par le projet (elle n'existe pas dans le Locomotive BASIC).

**Rôle :** colorie une zone d'une seule couleur : la couleur qui est sous le curseur graphique, et seulement les points de cette couleur qui se touchent.

**Écriture :**

```
PAINT encre
```

## Les valeurs

| Valeur | Ce que c'est | Permis |
|---|---|---|
| `encre` | la nouvelle encre de la zone | 0 à 15 |

## Ce qu'il faut savoir

- Toute autre couleur arrête la peinture (FILL, lui, ne s'arrête que sur le stylo du dessin).
- La peinture passe par le haut, le bas, la gauche et la droite, jamais par un coin : un trait en diagonale ferme une zone.
- Rien ne change si la zone a déjà la bonne encre ; le curseur graphique ne bouge pas ; la peinture reste dans la fenêtre graphique.

## Exemple

```basic
10 REM PAINT : seul le triangle du haut change de couleur
20 MODE 1:INK 0,1:INK 1,24:INK 2,20:INK 3,6
30 MOVE 200,100:DRAW 440,100,1:DRAW 440,300:DRAW 200,300:DRAW 200,100
40 MOVE 200,100:DRAW 440,300,2
50 MOVE 260,260:PAINT 3
60 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
70 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
80 GOTO 20
```

**Ce que vous verrez :** un carré bordé de jaune, coupé en deux par une diagonale bleu clair ; seul le triangle du haut à gauche est rouge.

## Sur la cartouche GX4000

Oui.

## Voir aussi

FILL, MOVE.
