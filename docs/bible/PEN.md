# PEN, PAPER

**Rôle :** PEN choisit l'encre des lettres, PAPER l'encre du fond des lettres.

**Écriture :**

```
PEN [#fenêtre,] stylo [, mode]
PAPER [#fenêtre,] fond
```

## Les valeurs

| Valeur | Ce que c'est | Permis |
|---|---|---|
| `stylo`, `fond` | un numéro d'encre (sa couleur se règle avec INK) | 0 à 15 (MODE 1 : 0 à 3, MODE 2 : 0 et 1) |
| `mode` | facultatif : 0 fond dessiné, 1 fond transparent (les lettres s'écrivent par-dessus ce qui est déjà là) | 0 ou 1 |

## Ce qu'il faut savoir

- Les numéros sont des encres, pas des couleurs : la couleur de chaque encre se change avec INK.
- Au départ : PEN 1, PAPER 0.

## Exemple

```basic
10 REM PEN et PAPER
20 MODE 1:INK 0,1:INK 1,24:INK 2,20:INK 3,6
30 PEN 1:PAPER 0:PRINT "JAUNE SUR BLEU"
40 PEN 3:PAPER 2:PRINT "ROUGE SUR BLEU CLAIR"
50 PEN 1:PAPER 0
60 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
70 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
80 GOTO 20
```

**Ce que vous verrez :** une ligne jaune sur fond bleu foncé, puis une ligne rouge sur fond bleu clair.

## Sur la cartouche GX4000

Oui.

## Voir aussi

INK, GRAPHICS PEN, WINDOW.
