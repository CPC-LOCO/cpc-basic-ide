# DATA, READ, RESTORE

**Rôle :** DATA range des nombres et des textes dans le programme ; READ les lit dans l'ordre ; RESTORE repart au début.

**Écriture :**

```
DATA valeur [, valeur ...]
READ variable [, variable ...]
RESTORE [numéro de ligne]
```

## Ce qu'il faut savoir

- Les DATA peuvent être n'importe où dans le programme (même après END) ; ils sont lus dans l'ordre des lignes.
- Un texte peut s'écrire avec ou sans guillemets (`DATA BONJOUR` ou `DATA "BONJOUR, TOI"` s'il contient une virgule).
- Nombres en hexadécimal (`&C9`) et à virgule permis.
- `RESTORE 200` repart au premier DATA de la ligne 200 ou après.
- Plus rien à lire : le programme s'arrête avec « DATA exhausted ».
- Pratique pour les dessins de sprites, les niveaux d'un jeu, les notes d'une musique.

## Exemple

```basic
10 REM DATA et READ : des fruits et leurs prix
20 MODE 1:RESTORE
30 FOR I=1 TO 3
40 READ F$,P
50 PRINT F$;P;"EUROS"
60 NEXT
70 DATA POMME,2,POIRE,3,"CERISES, LE KILO",8
80 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
90 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
100 GOTO 20
```

**Ce que vous verrez :** « POMME 2 EUROS », « POIRE 3 EUROS », « CERISES, LE KILO 8 EUROS ».

## Sur la cartouche GX4000

Oui.

## Voir aussi

DIM, DEFSPR ★.
