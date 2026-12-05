# LINE INPUT

**Rôle :** comme INPUT, mais pour une ligne entière de texte, virgules comprises.

**Écriture :**

```
LINE INPUT [#fenêtre,] [;] ["question" ; ou ,] variable$
```

## Ce qu'il faut savoir

- Une seule variable, de texte.
- Toute la ligne tapée y va, avec ses virgules et ses guillemets (INPUT, lui, coupe aux virgules).

## Exemple

```basic
10 REM LINE INPUT : une phrase avec des virgules
20 MODE 1
30 LINE INPUT "UNE PHRASE";P$
40 PRINT "VOUS AVEZ ECRIT : ";P$
50 PRINT "SOIT";LEN(P$);"CARACTERES"
60 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
70 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
80 GOTO 20
```

**Ce que vous verrez :** la phrase tapée recopiée entière, virgules comprises, et son nombre de caractères.

## Sur la cartouche GX4000

Oui, à la manette (comme INPUT).

## Voir aussi

INPUT, ACCEPT ★.
