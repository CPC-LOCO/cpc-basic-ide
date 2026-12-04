# TEST, TESTR

**Rôle :** donnent l'encre (le numéro du stylo) d'un point de l'écran. TEST regarde une position donnée, TESTR un écart du curseur graphique.

**Écriture :**

```
TEST(x, y)
TESTR(écartx, écarty)
```

## Ce qu'il faut savoir

- Le résultat va de 0 à 15 (0 à 3 en MODE 1, 0 et 1 en MODE 2).
- Le curseur graphique va au point regardé.
- Un point hors de la fenêtre graphique donne l'encre de GRAPHICS PAPER.
- Pratique dans un jeu pour savoir si un personnage touche un mur d'une certaine couleur.

## Exemple

```basic
10 REM TEST : quelle encre sous le point ?
20 MODE 1:INK 0,1:INK 1,24:INK 2,20:INK 3,6
30 MOVE 200,200:DRAW 440,200,3
40 PRINT "SUR LE TRAIT :";TEST(300,200)
50 PRINT "A COTE :";TEST(300,250)
60 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
70 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
80 GOTO 20
```

**Ce que vous verrez :** un trait rouge, et en haut « SUR LE TRAIT : 3 » puis « A COTE : 0 ».

## Sur la cartouche GX4000

Oui.

## Voir aussi

PLOT, XPOS, COLLIDE ★.
