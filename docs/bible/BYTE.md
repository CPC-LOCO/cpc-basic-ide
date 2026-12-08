# BYTE ★

> ★ : ajout du projet (n'existe pas dans le Locomotive BASIC).

**Rôle :** déclare des variables ou des tableaux d'octets : des nombres de 0 à 255, sur un seul octet.

**Écriture :**

```
BYTE nom [, nom ...]
```

## Ce qu'il faut savoir

- À écrire avant la première utilisation du nom.
- `BYTE T` puis `DIM T(100)` : un tableau d'octets, deux fois plus petit qu'un tableau d'entiers.
- Un calcul trop grand ne garde que l'octet du bas (300 donne 44) ; un nombre écrit hors de 0 à 255 est refusé par le compilateur.
- Les calculs sur les octets sont rapides : pratique pour les cartes de jeux, les positions à l'écran, les couleurs.

## Exemple

```basic
10 REM BYTE : un octet repart a 0 apres 255
20 MODE 1
30 BYTE C:BYTE CARTE
40 DIM CARTE(9)
50 C=250
60 FOR I=1 TO 8:PRINT C;:C=C+1:NEXT
70 CARTE(3)=200:PRINT:PRINT "CARTE(3) =";CARTE(3)
80 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
90 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
100 GOTO 50
```

**Ce que vous verrez :** 250 251 252 253 254 255 0 1 (après 255, l'octet repart à 0), puis CARTE(3) = 200. ESPACE revient à la ligne 50 : pas à la ligne 40, car refaire DIM d'un tableau déjà créé arrêterait le programme.

## Sur la cartouche GX4000

Oui.

## Voir aussi

LONG ★, DIM, les variables.
