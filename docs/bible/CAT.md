# CAT

**Rôle :** affiche la liste des fichiers de la disquette (ou de la cassette).

**Écriture :**

```
CAT
```

## Ce qu'il faut savoir

- Comme sur le CPC : les noms, leur taille, et la place libre.
- Refusé (« File already open ») si un fichier est ouvert en lecture.
- Pour une liste choisie, la commande AMSDOS `|DIR,"*.DAT"` existe aussi.

## Exemple

```basic
10 REM CAT : les fichiers de la disquette
20 MODE 2
30 CAT
40 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
50 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
60 GOTO 20
```

**Ce que vous verrez :** la liste des fichiers de la disquette, comme avec CAT dans le vrai BASIC.

## Sur la cartouche GX4000

Non : la console n'a ni lecteur de disquette ni cassette (accepté, mais sans effet).

## Voir aussi

Les commandes AMSDOS, OPENIN, LOAD.
