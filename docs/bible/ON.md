# ON … GOTO, ON … GOSUB

**Rôle :** va à une ligne choisie dans une liste, selon une valeur : 1 pour la première ligne, 2 pour la deuxième…

**Écriture :**

```
ON valeur GOTO ligne, ligne, ...
ON valeur GOSUB ligne, ligne, ...
```

## Ce qu'il faut savoir

- Si la valeur vaut 0, ou plus que le nombre de lignes de la liste, le programme continue simplement à l'instruction suivante.
- Une valeur négative ou plus grande que 255 arrête le programme avec « Improper argument », comme le vrai BASIC.
- Pour plusieurs cas, SELECT CASE ★ est souvent plus lisible.

## Exemple

```basic
10 REM ON GOSUB : un message selon la touche 1, 2 ou 3
20 MODE 1:PRINT "TAPEZ 1, 2 OU 3"
30 K$=INKEY$:IF K$="" THEN 30
40 ON VAL(K$) GOSUB 100,110,120
50 GOTO 30
100 PRINT "UN":RETURN
110 PRINT "DEUX":RETURN
120 PRINT "TROIS":RETURN
```

**Ce que vous verrez :** « UN », « DEUX » ou « TROIS » selon le chiffre tapé ; les autres touches ne font rien.

## Sur la cartouche GX4000

Oui (avec la manette, les touches sont remplacées par des boutons).

## Voir aussi

GOSUB, GOTO, SELECT ★.
