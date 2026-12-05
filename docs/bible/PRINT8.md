# PRINT #8, WIDTH

**Rôle :** écrivent sur l'imprimante.

**Écriture :**

```
PRINT #8, ...
WIDTH largeur
```

## Ce qu'il faut savoir

- `PRINT #8` et `WRITE #8` écrivent sur l'imprimante branchée au CPC.
- **WIDTH** règle la largeur de la ligne de l'imprimante (1 à 255) ; `POS(#8)` donne sa colonne.
- Sans imprimante, le CPC attend : à n'utiliser qu'avec une imprimante branchée (ou simulée par l'émulateur).

## Exemple

```basic
10 REM PRINT #8 : une ligne sur l'imprimante
20 MODE 1
30 PRINT "IMPRESSION..."
40 WIDTH 80
50 PRINT #8,"BONJOUR DEPUIS CPC BASIC IDE"
60 PRINT "FINI"
70 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
80 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
90 GOTO 20
```

**Ce que vous verrez :** « IMPRESSION... » puis « FINI », et une ligne sur l'imprimante. Sans imprimante branchée, le programme reste arrêté sur la ligne 50.

## Sur la cartouche GX4000

Non.

## Voir aussi

PRINT.
