# ISIN, ICOS ★

> ★ : ajout du projet (n'existe pas dans le Locomotive BASIC).

**Rôle :** sinus et cosinus rapides, en nombres entiers.

**Écriture :**

```
ISIN(angle, échelle)
ICOS(angle, échelle)
```

## Ce qu'il faut savoir

- Le résultat est sinus (ou cosinus) × échelle, arrondi : `ICOS(0,100)` = 100, `ISIN(30,100)` = 50.
- L'angle est en degrés, au degré près, n'importe quel entier (370 = 10) ; DEG et RAD n'y changent rien.
- Bien plus rapides que SIN et COS : idéal pour les mouvements et les dessins d'un jeu.

## Exemple

```basic
10 REM ISIN et ICOS : un point qui tourne
20 MODE 1
30 FOR A=0 TO 720 STEP 5
40 FRAME:PLOT 320+ICOS(A-5,150),200+ISIN(A-5,150),0:PLOT 320+ICOS(A,150),200+ISIN(A,150),1
50 NEXT
60 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
70 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
80 GOTO 20
```

**Ce que vous verrez :** un point jaune qui fait deux tours de cercle au milieu de l'écran.

## Sur la cartouche GX4000

Oui.

## Voir aussi

SIN, ELLIPSE ★.
