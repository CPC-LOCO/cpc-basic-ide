# COPYCHR$

**Rôle :** lit le caractère écrit à l'écran sous le curseur d'une fenêtre.

**Écriture :**

```
COPYCHR$(#fenêtre)
```

## Ce qu'il faut savoir

- Rend un texte d'un caractère ; un caractère que le CPC ne reconnaît pas (dessin, couleurs mélangées) donne un texte vide.
- Pratique dans un jeu en caractères pour savoir ce qu'il y a à une place de l'écran.

## Exemple

```basic
10 REM COPYCHR$ : que lit-on en colonne 2 ?
20 MODE 1
30 PRINT "ABC"
40 LOCATE 2,1:C$=COPYCHR$(#0)
50 LOCATE 1,3:PRINT "EN COLONNE 2 : ";C$
60 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
70 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
80 GOTO 20
```

**Ce que vous verrez :** « ABC » puis « EN COLONNE 2 : B ».

## Sur la cartouche GX4000

Non.

## Voir aussi

LOCATE, PRINT.
