# Les variables

**Rôle :** une variable garde une valeur sous un nom : un nombre ou un texte.

## Les genres de variables

| Nom | Genre | Valeurs |
|---|---|---|
| `A`, `SCORE` (sans signe) | nombre entier (voir ci-dessous) | -32768 à 32767 |
| `A%` | nombre entier | -32768 à 32767 |
| `A!` | nombre à virgule | environ ±1,7 × 10^38, 9 chiffres |
| `A$` | texte | 0 à 255 caractères |
| `BYTE A` ★ | octet | 0 à 255 |
| `LONG A` ★ | entier long | -2147483648 à 2147483647 |

## Ce qu'il faut savoir

- **Différence avec le Locomotive BASIC :** une variable sans signe est un **entier**, parce que c'est bien plus rapide. Le réglage **F8** de l'éditeur (« Variables sans signe : à virgule ») la rend à virgule, comme sur le CPC.
- La division `/` entre deux entiers reste entière (7/2 = 3), toujours pour la vitesse. Pour un résultat à virgule : `CREAL(A)/B`, une variable `A!`, ou le réglage F8.
- Un calcul entier qui dépasse 32767 repart de l'autre côté, sans message (200*200 = -25536).
- Le nom peut être long ; il ne peut pas être un mot du langage (PRINT, BOX…).
- DEFINT, DEFREAL et DEFSTR choisissent le genre selon la première lettre ; OPTION EXPLICIT ★ oblige à déclarer chaque variable.
- F4 montre la liste de toutes les variables du programme.

## Exemple

```basic
10 REM Les genres de variables
20 MODE 1
30 A=7:B%=2:C!=7:N$="CPC"
40 PRINT "ENTIER : 7/2 =";A/B%
50 PRINT "A VIRGULE : 7/2 =";C!/2
60 PRINT "TEXTE : ";N$+" 6128"
70 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
80 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
90 GOTO 20
```

**Ce que vous verrez :** « ENTIER : 7/2 = 3 », « A VIRGULE : 7/2 = 3.5 », « TEXTE : CPC 6128 ».

## Voir aussi

LET, DIM, BYTE ★, LONG ★, DECLARE ★, DEFINT.
