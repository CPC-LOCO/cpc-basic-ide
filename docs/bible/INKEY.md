# INKEY, CLEAR INPUT

**Rôle :** INKEY dit si une touche précise est appuyée en ce moment ; CLEAR INPUT oublie les touches tapées en attente.

**Écriture :**

```
INKEY(numéro de touche)
CLEAR INPUT
```

## Ce qu'il faut savoir

- INKEY vaut **-1** si la touche n'est pas appuyée, **0** si elle l'est (32 avec SHIFT, 128 avec CTRL).
- Il regarde la touche elle-même, pas la lettre : c'est la bonne façon de lire le clavier dans un jeu (plusieurs touches à la fois, sans attendre).
- Numéros utiles : 47 barre d'espace, 18 ENTRÉE, 0 flèche haut, 2 flèche bas, 8 flèche gauche, 1 flèche droite, 66 ESC.
- `WHILE INKEY(47):WEND` attend l'appui sur ESPACE ; `WHILE INKEY(47)=0:WEND` attend qu'elle soit relâchée.

## Exemple

```basic
10 REM INKEY : deplacer une etoile avec les fleches
20 MODE 1:X=20:Y=12
30 LOCATE X,Y:PRINT "*";
40 FRAME:FRAME
50 LOCATE X,Y:PRINT " ";
60 IF INKEY(8)=0 AND X>1 THEN X=X-1
70 IF INKEY(1)=0 AND X<40 THEN X=X+1
80 IF INKEY(0)=0 AND Y>1 THEN Y=Y-1
90 IF INKEY(2)=0 AND Y<24 THEN Y=Y+1
100 GOTO 30
```

**Ce que vous verrez :** une étoile au milieu de l'écran, qui se déplace avec les flèches, même en diagonale (deux flèches à la fois).

## Sur la cartouche GX4000

Oui, à la manette : tir 1 = barre d'espace (47), tir 2 = ENTRÉE (18), flèches = flèches du clavier. Les autres touches lues par INKEY reçoivent un bouton libre (le compilateur dit lequel).

## Voir aussi

INKEY$, JOY, CLIC ★.
