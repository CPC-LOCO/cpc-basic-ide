# DI, EI

**Rôle :** DI retient les appels des minuteries (AFTER, EVERY) et de ON SQ ; EI les laisse partir de nouveau.

**Écriture :**

```
DI
EI
```

## Ce qu'il faut savoir

- Entre DI et EI, les appels attendent : rien n'est perdu.
- Pratique pour qu'un sous-programme ne vienne pas couper un PRINT en deux (par exemple entre un LOCATE et son PRINT).
- ESC n'est pas retenue par DI.

## Exemple

```basic
10 REM DI et EI : un affichage que la minuterie ne coupe pas
20 MODE 1
30 EVERY 5 GOSUB 200
40 DI:LOCATE 1,10:PRINT "CETTE LIGNE N'EST JAMAIS COUPEE";:EI
50 IF INKEY(47) THEN 40
60 WHILE INKEY(47)=0:WEND
70 R=REMAIN(0)
80 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
90 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
100 GOTO 20
200 LOCATE 1,3:PRINT "TIC";:RETURN
```

**Ce que vous verrez :** « TIC » en haut et la phrase au milieu, toujours à leur place.

## Sur la cartouche GX4000

Oui.

## Voir aussi

AFTER, EVERY, ON SQ GOSUB.
