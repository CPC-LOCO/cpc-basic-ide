# FOR … TO … STEP … NEXT

**Rôle :** répète des instructions en comptant.

**Écriture :**

```
FOR variable = départ TO fin [STEP pas]
  instructions
NEXT [variable]
```

## Ce qu'il faut savoir

- Sans STEP, on compte de 1 en 1 ; STEP peut être négatif pour compter à l'envers (`FOR I=10 TO 1 STEP -1`).
- Le départ, la fin et le pas peuvent être des nombres, des variables ou des calculs.
- Comme sur le CPC, les instructions sont faites au moins une fois.
- EXIT ★ sort de la boucle, CONTINUE ★ passe tout de suite au tour suivant.
- Avec le réglage F8 (variables à virgule), une boucle d'attente `FOR K=1 TO 30000` devient lente : écrivez `FOR K%=1 TO 30000`.

## Exemple

```basic
10 REM FOR : une table de multiplication
20 MODE 1:N=RANDOM(2,9)
30 FOR I=1 TO 10
40 PRINT I;"X";N;"=";I*N
50 NEXT I
60 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
70 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
80 GOTO 20
```

**Ce que vous verrez :** la table de multiplication d'un nombre tiré au hasard de 2 à 9, sur dix lignes.

## Sur la cartouche GX4000

Oui.

## Voir aussi

WHILE, REPEAT ★, DO ★, EXIT ★.
