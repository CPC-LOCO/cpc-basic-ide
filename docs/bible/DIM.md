# DIM

**Rôle :** crée un tableau : plusieurs cases sous un même nom, repérées par un numéro.

**Écriture :**

```
DIM nom(taille [, taille ...]) [, nom(taille) ...]
```

## Ce qu'il faut savoir

- `DIM T(10)` crée les cases T(0) à T(10), toutes à 0 (ou vides pour un texte).
- Plusieurs dimensions : `DIM CARTE(20,10)`. La taille peut être calculée : `DIM T(N)`.
- Un tableau utilisé sans DIM reçoit les cases 0 à 10, comme sur le CPC.
- Un numéro de case hors du tableau arrête le programme avec « Subscript out of range » ; un deuxième DIM du même tableau, avec « Array already dimensioned ».
- Les tableaux sont créés pendant le programme, dans la mémoire libre : la disquette ne grossit pas.
- `BYTE T` avant `DIM T(100)` ★ : un tableau d'octets (0 à 255), deux fois plus petit.
- Le tableau `T()` et la variable `T` sont deux choses différentes.

## Exemple

```basic
10 REM DIM : un tableau de 5 scores
20 MODE 1
30 DIM S(4):DIM N$(4)
40 FOR I=0 TO 4:S(I)=RANDOM(0,100):READ N$(I):NEXT
50 FOR I=0 TO 4:PRINT N$(I);S(I):NEXT
60 RESTORE:ERASE S,N$
70 DATA ANNE,BOB,CHLOE,DAVID,EMMA
80 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
90 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
100 GOTO 20
```

**Ce que vous verrez :** cinq prénoms, chacun avec un score tiré au hasard de 0 à 100.

## Sur la cartouche GX4000

Oui.

## Voir aussi

ERASE, BYTE ★, READ, les variables.
