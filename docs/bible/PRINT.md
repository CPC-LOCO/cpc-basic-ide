# PRINT, ?

**Rôle :** écrit des textes et des nombres à l'écran, au curseur.

**Écriture :**

```
PRINT [#fenêtre,] [élément [; ou , élément ...]] [; ou ,]
? ...
```

## Ce qu'il faut savoir

- `?` est une façon courte d'écrire PRINT.
- **`;`** colle l'élément suivant ; **`,`** passe à la zone suivante (tous les 13 caractères au départ, voir ZONE).
- Sans `;` ni `,` à la fin, PRINT passe à la ligne ; avec, le prochain PRINT continue sur la même ligne.
- Un nombre s'écrit avec un espace (ou un « - ») devant et un espace derrière : `PRINT 5` écrit «  5 ».
- Un élément qui ne tient plus sur la ligne passe entier à la ligne suivante, comme sur le CPC.
- `#fenêtre` (0 à 7) écrit dans une fenêtre de texte (voir WINDOW) ; #8 est l'imprimante, #9 la disquette ou la cassette.
- Les lettres accentuées s'écrivent comme sur le CPC du pays choisi (F7 dans l'éditeur).

## Exemple

```basic
10 REM PRINT : point-virgule, virgule et fin de ligne
20 MODE 1:A=5
30 PRINT "A VAUT";A
40 PRINT "UN","DEUX","TROIS"
50 PRINT "SUR ";:PRINT "LA MEME LIGNE"
60 ? "AVEC LE POINT D'INTERROGATION"
70 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
80 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
90 GOTO 20
```

**Ce que vous verrez :** quatre lignes. 1 : A VAUT 5. 2 : UN, DEUX et TROIS, bien espacés. 3 : SUR LA MEME LIGNE, écrit par deux PRINT. 4 : AVEC LE POINT D'INTERROGATION, écrit avec ? au lieu de PRINT.

## Sur la cartouche GX4000

Oui.

## Voir aussi

PRINT USING, LOCATE, TAB, ZONE, WINDOW, TYPO ★.
