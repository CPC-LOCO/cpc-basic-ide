# SAVE

**Rôle :** enregistre une partie de la mémoire dans un fichier binaire (un écran, des données, une routine).

**Écriture :**

```
SAVE "nom", B, adresse, longueur [, adresse de lancement]
```

## Ce qu'il faut savoir

- Seule la forme `,B` (binaire) est acceptée : un programme compilé n'a plus de programme BASIC à enregistrer (`SAVE "nom"` seul est refusé avec une explication).
- L'écran est en `&C000`, sur `&4000` octets : `SAVE "ECRAN",B,&C000,&4000` enregistre une image.
- AMSDOS ajoute `.BIN` au nom et garde l'ancien fichier en `.BAK`.
- Avec « ! » devant le nom (`"!NOM"`), la cassette ne montre pas ses messages (« Press PLAY then any key »…).

## Exemple

```basic
10 REM SAVE puis LOAD : l'ecran enregistre, efface, puis recharge
20 MODE 1:INK 0,1:INK 1,24:INK 2,20:INK 3,6
30 CIRCLE 160,100,80,3,2:PRINT "UNE IMAGE"
40 SAVE "ECRAN",B,&C000,&4000
50 CLS:PRINT "ECRAN EFFACE... APPUYEZ SUR ESPACE"
60 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
70 LOAD "ECRAN",&C000
80 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
90 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
100 GOTO 20
```

**Ce que vous verrez :** un disque bleu clair bordé de rouge et « UNE IMAGE » ; l'écran est effacé ; après ESPACE, l'image revient à l'identique.

## Sur la cartouche GX4000

Non : la console n'a ni lecteur de disquette ni cassette (accepté, mais sans effet).

## Voir aussi

LOAD, MEMORY.
