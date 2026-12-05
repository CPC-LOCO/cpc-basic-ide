# LEN

**Rôle :** donne le nombre de caractères d'un texte.

**Écriture :**

```
LEN(texte)
```

## Ce qu'il faut savoir

- Un texte vide `""` a une longueur de 0 ; le plus long en a 255.

## Exemple

```basic
10 REM LEN : la longueur d'un prenom
20 MODE 1
30 INPUT "VOTRE PRENOM";P$
40 PRINT P$;" A";LEN(P$);"LETTRES"
50 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
60 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
70 GOTO 20
```

**Ce que vous verrez :** le prénom tapé, suivi de son nombre de lettres.

## Sur la cartouche GX4000

Oui.

## Voir aussi

LEFT$, MID$, les textes.
