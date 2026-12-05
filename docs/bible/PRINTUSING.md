# PRINT USING

**Rôle :** écrit des nombres ou des textes selon un modèle : nombre de chiffres, virgule, signe…

**Écriture :**

```
PRINT [#fenêtre,] USING modèle; valeur [; valeur ...]
```

## Les signes du modèle

| Signe | Effet |
|---|---|
| `#` | un chiffre |
| `.` | la place du point décimal |
| `,` (avant le point) | des virgules tous les 3 chiffres |
| `+` | le signe, devant ou derrière |
| `-` (derrière) | un « - » derrière les nombres négatifs |
| `$$` | un « $ » collé au nombre |
| `**` | des étoiles à la place des espaces devant |
| `^^^^` | l'écriture scientifique (1.5E+03) |
| `!` | le premier caractère d'un texte |
| `\  \` | autant de caractères que la largeur entre les deux `\` |
| `&` | le texte entier |

## Ce qu'il faut savoir

- Le modèle peut être dans une variable : `F$="###.##":PRINT USING F$;X`.
- Un nombre trop grand pour le modèle est écrit avec un « % » devant.
- Avec plusieurs valeurs, le modèle est repris pour chacune.
- DEC$ (BASIC 1.1) rend le même résultat sous forme de texte.

## Exemple

```basic
10 REM PRINT USING : des prix bien alignes
20 MODE 1
30 FOR I=1 TO 4
40 READ P!
50 PRINT USING "PRIX : ####.## EUROS";P!
60 NEXT
70 RESTORE
80 DATA 3.5,12.25,150,1999.9
90 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
100 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
110 GOTO 20
```

**Ce que vous verrez :** quatre prix alignés à la virgule : «    3.50 », «   12.25 », «  150.00 », « 1999.90 ».

## Sur la cartouche GX4000

Oui.

## Voir aussi

PRINT, DEC$, STR$.
