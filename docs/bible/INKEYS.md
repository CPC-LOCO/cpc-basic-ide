# INKEY$

**Rôle :** donne la touche tapée, sous forme de texte, sans attendre.

**Écriture :**

```
INKEY$
```

## Ce qu'il faut savoir

- S'il n'y a pas de touche en attente, INKEY$ est un texte vide `""` : le programme ne s'arrête pas.
- Il rend la lettre tapée (`"a"` ou `"A"` selon SHIFT et CAPS LOCK), ou un code spécial pour les flèches (de CHR$(240) à CHR$(243)).
- Pour attendre une touche : `10 K$=INKEY$:IF K$="" THEN 10`.
- Pour un jeu, INKEY (sans $) est souvent mieux : il lit plusieurs touches à la fois.

## Exemple

```basic
10 REM INKEY$ : ecrire le code de chaque touche tapee
20 MODE 1:PRINT "TAPEZ DES TOUCHES (ESPACE : FIN)"
30 K$=INKEY$:IF K$="" THEN 30
40 IF K$=" " THEN 70
50 PRINT K$;" : CODE";ASC(K$)
60 GOTO 30
70 PRINT "FIN"
80 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
90 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
100 GOTO 20
```

**Ce que vous verrez :** pour chaque touche, la lettre et son code ; ESPACE arrête.

## Sur la cartouche GX4000

Oui, à la manette : tir 1 = barre d'espace (47), tir 2 = ENTRÉE (18), flèches = flèches du clavier. Les autres touches lues par INKEY reçoivent un bouton libre (le compilateur dit lequel).

## Voir aussi

INKEY, INPUT, CLIC ★.
