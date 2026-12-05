# Les textes (chaînes de caractères)

**Rôle :** un texte est une suite de 0 à 255 caractères, rangée dans une variable qui finit par `$`.

**Écriture :**

```
A$ = "BONJOUR"
A$ = B$ + " " + C$
IF A$ < B$ THEN ...
```

## Ce qu'il faut savoir

- Un texte s'écrit entre guillemets ; le guillemet de fin peut manquer en fin de ligne, comme sur le CPC.
- **`+`** colle deux textes : `"CPC" + "6128"` donne `"CPC6128"`.
- Les comparaisons (`=`, `<>`, `<`, `>`, `<=`, `>=`) suivent l'ordre des codes des caractères : `"A" < "B"`, et les majuscules passent avant les minuscules.
- Un texte et un nombre ne se mélangent pas : STR$ et VAL passent de l'un à l'autre.
- Les lettres accentuées sont celles du CPC choisi (F7) : à, é, ù… sur le CPC français.
- Tableaux de textes : `DIM N$(10)`.

## Exemple

```basic
10 REM Textes : coller et comparer
20 MODE 1
30 A$="AMSTRAD":B$="CPC"
40 C$=A$+" "+B$
50 PRINT C$;" FAIT";LEN(C$);"CARACTERES"
60 IF A$<B$ THEN PRINT A$;" EST AVANT ";B$
70 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
80 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
90 GOTO 20
```

**Ce que vous verrez :** « AMSTRAD CPC FAIT 11 CARACTERES » puis « AMSTRAD EST AVANT CPC ».

## Sur la cartouche GX4000

Oui.

## Voir aussi

LEN, LEFT$, MID$, INSTR, STR$, les variables.
