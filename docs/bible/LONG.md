# LONG ★

> ★ : ajout du projet (n'existe pas dans le Locomotive BASIC).

**Rôle :** déclare des entiers longs, de -2147483648 à 2147483647 (4 octets).

**Écriture :**

```
LONG nom [, nom ...]
```

## Ce qu'il faut savoir

- LONG vaut pour tout le programme : `LONG SCORE` fait de SCORE un entier long partout. `SCORE%` reste un entier normal.
- Tous les calculs marchent : + - * / \ MOD, ABS, SGN, comparaisons, tableaux, FOR, READ, INPUT, STR$, VAL.
- Un calcul qui dépasse les limites repart de l'autre côté, sans message.
- Un long rangé dans un entier normal qui ne peut pas le contenir arrête le programme avec « Overflow ».
- PRINT écrit tous les chiffres (le vrai BASIC passerait aux nombres à virgule au-delà de 9 chiffres).

## Exemple

```basic
10 REM LONG : un score qui depasse 32767
20 MODE 1
30 LONG SCORE
40 SCORE=0
50 FOR I=1 TO 10:SCORE=SCORE+12345:NEXT
60 PRINT "SCORE :";SCORE
70 PRINT "FOIS 1000 :";SCORE*1000
80 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
90 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
100 GOTO 20
```

**Ce que vous verrez :** « SCORE : 123450 » puis « FOIS 1000 : 123450000 ».

## Sur la cartouche GX4000

Oui.

## Voir aussi

BYTE ★, les variables.
