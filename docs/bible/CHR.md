# CHR$, ASC

**Rôle :** CHR$ donne le caractère d'un code ; ASC donne le code du premier caractère d'un texte.

**Écriture :**

```
CHR$(code)
ASC(texte)
```

## Ce qu'il faut savoir

- Les codes vont de 0 à 255 ; de 32 à 126, ce sont les lettres, chiffres et signes ; au-dessus, les dessins du CPC (planche des caractères : menu Aide).
- Les codes 0 à 31 sont des commandes d'écran : `CHR$(7)` fait un bip, `CHR$(12)` efface l'écran.
- ASC d'un texte vide arrête le programme avec « Improper argument ».

## Exemple

```basic
10 REM CHR$ et ASC : quelques dessins du CPC
20 MODE 1
30 PRINT "CODE DE A :";ASC("A")
40 FOR C=224 TO 239:PRINT CHR$(C);" ";:NEXT
50 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
60 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
70 GOTO 20
```

**Ce que vous verrez :** « CODE DE A : 65 », puis seize petits dessins du CPC (bonshommes, cartes…).

## Sur la cartouche GX4000

Oui.

## Voir aussi

STRING$, la planche des caractères (menu Aide).
