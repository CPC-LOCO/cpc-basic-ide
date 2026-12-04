# FILL

**Rôle :** remplit une zone à partir du curseur graphique, comme le BASIC du 6128.

**Écriture :**

```
FILL encre
```

## Les valeurs

| Valeur | Ce que c'est | Permis |
|---|---|---|
| `encre` | l'encre du remplissage | 0 à 15 |

## Ce qu'il faut savoir

- Le remplissage part du curseur graphique (placé par MOVE) et passe par le haut, le bas, la gauche et la droite.
- Il s'arrête seulement sur l'encre du stylo du dessin (GRAPHICS PEN) et sur sa propre encre : il recouvre toutes les autres couleurs.
- Il reste dans la fenêtre graphique ; le curseur graphique ne bouge pas.
- Pour ne colorier que la zone d'une seule couleur, utilisez plutôt PAINT ★.
- Un programme compilé l'apporte aussi sur le 464, et le remplit deux fois plus vite que le 6128.

## Exemple

```basic
10 REM FILL : un carre rempli depuis son centre
20 MODE 1:INK 0,1:INK 1,24:INK 2,20:INK 3,6
30 MOVE 200,100:DRAW 440,100,1:DRAW 440,300:DRAW 200,300:DRAW 200,100
40 MOVE 320,200:FILL 3
50 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
60 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
70 GOTO 20
```

**Ce que vous verrez :** un carré bordé de jaune, rempli de rouge.

## Sur la cartouche GX4000

Oui.

## Voir aussi

PAINT ★, MOVE, GRAPHICS PEN.
