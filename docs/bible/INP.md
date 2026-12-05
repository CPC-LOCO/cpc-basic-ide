# INP, OUT, WAIT

**Rôle :** lisent et écrivent les ports de la machine (les circuits du CPC).

**Écriture :**

```
INP(port)
OUT port, valeur
WAIT port, masque [, inversion]
```

## Ce qu'il faut savoir

- Réservé aux connaisseurs du matériel : un mauvais OUT peut dérégler l'écran ou le son.
- WAIT attend que `(INP(port) XOR inversion) AND masque` ne vaille plus 0 ; ESC ne l'interrompt pas.
- Valeur, masque et inversion vont de 0 à 255.

## Exemple

```basic
10 REM WAIT et INP : attendre le debut de chaque image (port &F500, bit 0)
20 MODE 1:INK 0,1:INK 1,24
30 FOR X=0 TO 600 STEP 4
40 WAIT &F500,1
50 PLOT X-4,200,0:PLOT X,200,1
60 NEXT
70 PRINT "INP(&F500) AND 1 :";INP(&F500) AND 1
80 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
90 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
100 GOTO 20
```

**Ce que vous verrez :** un point jaune qui traverse l'écran à vitesse régulière (une avance par image, comme avec FRAME), puis le résultat de INP, 0 ou 1.

## Sur la cartouche GX4000

Oui.

## Voir aussi

PEEK, POKE, BORDER.
