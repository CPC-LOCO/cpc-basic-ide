# DEFTYPO ★

> ★ : ajout du projet (n'existe pas dans le Locomotive BASIC).

**Rôle :** redessine un petit caractère de TYPO, comme SYMBOL pour les caractères normaux.

**Écriture :**

```
DEFTYPO "caractère", lignes 1-2, lignes 3-4, lignes 5-6
```

## Les valeurs

| Valeur | Ce que c'est | Permis |
|---|---|---|
| `"caractère"` | le petit caractère à redessiner (le premier du texte) | de l'espace à `z`, avec à é ù |
| les trois nombres | 6 lignes de 4 points, deux lignes par nombre : le premier chiffre de `&XY` pour la ligne du haut, le second pour celle du dessous ; dans un chiffre, &8 est le point de gauche, &1 celui de droite | 0 à 255 |

## Ce qu'il faut savoir

- Le nouveau dessin reste jusqu'à la fin du programme.
- Un caractère hors de la fonte (ou un texte vide) est ignoré.

## Exemple

```basic
10 REM DEFTYPO : trois coeurs a la place de ###
20 MODE 1:INK 0,1:INK 1,24
30 DEFTYPO "#",&AE,&E4,&00
40 GRAPHICS PEN 1:TYPO "J'aime TYPO ###",0,380
50 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
60 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
70 GOTO 20
```

**Ce que vous verrez :** en haut de l'écran, « J'aime TYPO » suivi de trois petits cœurs.

## Sur la cartouche GX4000

Oui.

## Voir aussi

TYPO ★, SYMBOL.
