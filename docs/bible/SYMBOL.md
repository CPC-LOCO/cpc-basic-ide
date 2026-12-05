# SYMBOL, SYMBOL AFTER

**Rôle :** redessinent des caractères : 8 lignes de 8 points.

**Écriture :**

```
SYMBOL caractère, ligne1 [, ligne2, ... ligne8]
SYMBOL AFTER premier
```

## Ce qu'il faut savoir

- Chaque ligne est un nombre de 0 à 255 : ses 8 chiffres binaires sont les 8 points, de gauche à droite (`&X00111100`).
- Seuls les caractères à partir du numéro donné par SYMBOL AFTER peuvent être redessinés (240 au départ).
- L'éditeur de caractères (menu Outils) dessine à la souris et écrit la ligne SYMBOL pour vous.

## Exemple

```basic
10 REM SYMBOL : un coeur a la place du caractere 240
20 MODE 1
30 SYMBOL AFTER 240
40 SYMBOL 240,&X01101100,&X11111110,&X11111110,&X11111110,&X01111100,&X00111000,&X00010000,0
50 PRINT "J'AIME LE CPC ";CHR$(240)
60 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
70 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
80 GOTO 20
```

**Ce que vous verrez :** « J'AIME LE CPC » suivi d'un petit cœur.

## Sur la cartouche GX4000

Non : la console a son propre jeu de caractères.

## Voir aussi

CHR$, DEFTYPO ★.
