# OPENOUT, PRINT #9, WRITE #9, CLOSEOUT

**Rôle :** créent un fichier de données sur la disquette ou la cassette, et y écrivent.

**Écriture :**

```
OPENOUT "nom"
PRINT #9, ...
WRITE #9, valeur [, valeur ...]
CLOSEOUT
```

## Ce qu'il faut savoir

- OPENOUT crée le fichier ; un fichier du même nom devient une copie `.BAK`.
- `PRINT #9` écrit comme PRINT à l'écran (zones, `;`, PRINT USING…) ; `WRITE #9` écrit des valeurs séparées par des virgules, les textes entre guillemets : c'est la forme la plus sûre à relire avec `INPUT #9`.
- **CLOSEOUT est indispensable :** sans lui, la fin des données reste en mémoire et n'est pas écrite.
- Un seul fichier ouvert en écriture à la fois (et un en lecture).
- Avec « ! » devant le nom (`"!NOM"`), la cassette ne montre pas ses messages (« Press PLAY then any key »…).

## Exemple

```basic
10 REM OPENOUT : enregistrer trois scores
20 MODE 1
30 OPENOUT "SCORES"
40 WRITE #9,"ANNE",1200
50 WRITE #9,"BOB",950
60 WRITE #9,"CHLOE",1500
70 CLOSEOUT
80 PRINT "FICHIER SCORES ENREGISTRE"
90 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
100 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
110 GOTO 20
```

**Ce que vous verrez :** « FICHIER SCORES ENREGISTRE » ; sur la disquette, un fichier SCORES (voir CAT). L'exemple de OPENIN le relit.

## Sur la cartouche GX4000

Non : la console n'a ni lecteur de disquette ni cassette (accepté, mais sans effet).

## Voir aussi

OPENIN, CAT, SAVE.
