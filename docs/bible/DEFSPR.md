# DEFSPR ★

> ★ : commande ajoutée par le projet (elle n'existe pas dans le Locomotive BASIC).

**Rôle :** dessine l'image d'un sprite, ligne par ligne.

**Écriture :**

```
DEFSPR numéro, "ligne", "ligne", ...
```

## Les valeurs

| Valeur | Ce que c'est | Permis |
|---|---|---|
| `numéro` | le numéro du sprite | 1 à 16 |
| `"ligne"` | une ligne de points, de gauche à droite, écrite en clair entre guillemets | `0` à `9` et `A` à `F` : l'encre du point ; `.` : le décor reste visible |

## Ce qu'il faut savoir

- Un sprite fait au plus 16 points de large sur 16 lignes ; toutes les lignes ont la même longueur.
- Plusieurs DEFSPR du même numéro qui se suivent s'ajoutent, de haut en bas (pratique pour les grands dessins).
- L'éditeur de sprites (menu Outils) dessine à la souris et écrit les lignes DEFSPR pour vous.
- DEFSPR ne montre rien : c'est SPRITE qui montre le sprite.

## Exemple

```basic
10 REM DEFSPR : un envahisseur de 8 x 6 points
20 MODE 1:INK 0,1:INK 1,24:INK 2,20:INK 3,6
30 DEFSPR 1,"..3333..",".333333.","33.33.33","33333333",".3.33.3.","3......3"
40 SPRITE 1,156,96
50 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
60 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
70 GOTO 20
```

**Ce que vous verrez :** un petit envahisseur rouge au centre de l'écran.

## Sur la cartouche GX4000

Oui.

## Erreurs possibles

| Ce qui est écrit | Message |
|---|---|
| `DEFSPR 1` | « DEFSPR s'écrit DEFSPR numéro (1 à 16), puis les lignes du dessin entre guillemets, par exemple DEFSPR 1, "..33..", ".3333.". » |

## Voir aussi

SPRITE ★, COLLIDE ★.
