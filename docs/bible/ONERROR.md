# ON ERROR GOTO, RESUME, ERROR, ERR, ERL, DERR

**Rôle :** reprennent la main quand une erreur arrive pendant le programme, au lieu de s'arrêter.

**Écriture :**

```
ON ERROR GOTO numéro de ligne
ON ERROR GOTO 0
RESUME
RESUME NEXT
RESUME numéro de ligne
ERROR numéro
ERR
ERL
DERR
```

## Ce qu'il faut savoir

- `ON ERROR GOTO ligne` : en cas d'erreur, le programme va à cette ligne ; `ON ERROR GOTO 0` remet l'arrêt normal avec message.
- Dans les lignes de traitement de l'erreur : **ERR** donne son numéro (par exemple 3 pour « Unexpected RETURN », 5 pour « Improper argument », 11 pour « Division by zero ») et **ERL** le numéro de la ligne.
- **RESUME** refait l'instruction qui a causé l'erreur ; **RESUME NEXT** passe à la suivante ; **RESUME ligne** continue à une ligne donnée.
- **ERROR numéro** provoque une erreur exprès (pratique pour essayer son traitement).
- **DERR** donne le numéro de la dernière erreur de disquette ou de cassette.
- Les messages restent en anglais, comme sur le CPC.

## Exemple

```basic
10 REM ON ERROR GOTO : une division par zero qui n'arrete pas le programme
20 MODE 1:ON ERROR GOTO 100
30 FOR D=2 TO -2 STEP -1
40 PRINT "10 /";D;"=";10/D
50 NEXT
60 GOTO 200
100 PRINT "ERREUR";ERR;"LIGNE";ERL
110 RESUME NEXT
200 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
210 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
220 GOTO 20
```

**Ce que vous verrez :** les divisions par 2, 1, -1 et -2 ; pour la division par 0, « 10 / 0 = » est suivi de « ERREUR 11 LIGNE 40 », et le programme continue.

## Sur la cartouche GX4000

Oui (DERR vaut toujours 0 : la console n'a ni disquette ni cassette).

## Voir aussi

STOP, ON BREAK.
