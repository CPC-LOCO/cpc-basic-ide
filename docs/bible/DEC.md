# DEC$

**Rôle :** change un nombre en texte selon un modèle, comme PRINT USING.

**Écriture :**

```
DEC$(nombre, modèle)
```

## Ce qu'il faut savoir

- Le modèle utilise les signes de PRINT USING pour les nombres (`#`, `.`, `,`, `+`, `-`, `$$`, `**`, `^^^^`).
- Un modèle sans emplacement de nombre arrête le programme avec « Improper argument ».

## Exemple

```basic
10 REM DEC$ : un prix en texte
20 MODE 1
30 P$=DEC$(1234.5,"$$#,###.##")
40 PRINT "PRIX :";P$
50 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
60 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
70 GOTO 20
```

**Ce que vous verrez :** « PRIX : $1,234.50 » (avec un espace devant, comme le vrai BASIC).

## Sur la cartouche GX4000

Oui.

## Voir aussi

PRINT USING, STR$.
