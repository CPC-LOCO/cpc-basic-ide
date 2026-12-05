# TRON, TROFF

**Rôle :** TRON affiche le numéro de chaque ligne exécutée, entre crochets ; TROFF arrête cet affichage.

**Écriture :**

```
TRON
TROFF
```

## Ce qu'il faut savoir

- Pratique pour suivre le chemin d'un programme qui ne fait pas ce qu'on attend.
- Le numéro n'est affiché qu'une fois quand une boucle revient dans la même ligne.
- Seuls les programmes qui contiennent TRON reçoivent ce suivi (6 octets par ligne).

## Exemple

```basic
10 REM TRON : le chemin du programme
20 MODE 1
30 TRON
40 FOR I=1 TO 2:PRINT I;:NEXT
50 GOSUB 100
60 TROFF
70 PRINT:PRINT "SUIVI ARRETE"
80 GOTO 200
100 PRINT "SOUS-PROGRAMME":RETURN
200 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
210 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
220 GOTO 20
```

**Ce que vous verrez :** « [40] 1  2 [50][100]SOUS-PROGRAMME », puis « [60] » et « SUIVI ARRETE ».

## Sur la cartouche GX4000

Oui.

## Voir aussi

DEBUG ★.
