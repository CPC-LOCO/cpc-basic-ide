# TAG, TAGOFF

**Rôle :** TAG fait écrire PRINT au curseur graphique, au point près ; TAGOFF revient au curseur du texte.

**Écriture :**

```
TAG [#fenêtre]
TAGOFF [#fenêtre]
```

## Ce qu'il faut savoir

- Avec TAG, le texte se place avec MOVE (coin en haut à gauche du premier caractère), n'importe où à l'écran.
- Terminez le PRINT par `;` : sinon les signes de fin de ligne s'écrivent comme des caractères.
- Pour beaucoup de petit texte rapide, voir TYPO ★.

## Exemple

```basic
10 REM TAG : un texte qui descend en biais
20 MODE 1
30 TAG
40 FOR I=0 TO 9:MOVE 40+I*40,380-I*30:PRINT "CPC";:NEXT
50 TAGOFF
60 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
70 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
80 GOTO 20
```

**Ce que vous verrez :** dix fois « CPC », en escalier qui descend vers la droite, à des places qui ne suivent pas les lignes du texte.

## Sur la cartouche GX4000

Non (accepté, mais sans effet).

## Voir aussi

MOVE, TYPO ★, PRINT.
