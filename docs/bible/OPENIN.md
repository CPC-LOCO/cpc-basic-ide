# OPENIN, INPUT #9, LINE INPUT #9, EOF, CLOSEIN

**Rôle :** ouvrent un fichier de données et le lisent.

**Écriture :**

```
OPENIN "nom"
INPUT #9, variable [, variable ...]
LINE INPUT #9, variable$
EOF
CLOSEIN
```

## Ce qu'il faut savoir

- `INPUT #9` lit comme INPUT au clavier : les valeurs sont séparées par des virgules ; `LINE INPUT #9` lit une ligne entière.
- **EOF** vaut -1 (vrai) quand tout le fichier est lu, 0 sinon : `WHILE NOT EOF … WEND`.
- Un fichier absent : AMSDOS écrit « not found » et le programme s'arrête ; avec ON ERROR GOTO, c'est l'erreur 32, et le programme peut continuer.
- Fermez le fichier avec CLOSEIN quand c'est fini.
- Avec « ! » devant le nom (`"!NOM"`), la cassette ne montre pas ses messages (« Press PLAY then any key »…).

## Exemple

```basic
10 REM OPENIN : relire les scores (lancez d'abord l'exemple de OPENOUT)
20 MODE 1:ON ERROR GOTO 100
30 OPENIN "SCORES"
40 WHILE NOT EOF
50 INPUT #9,N$,S
60 PRINT N$;" :";S
70 WEND
80 CLOSEIN
90 GOTO 200
100 PRINT "PAS DE FICHIER SCORES":RESUME 200
200 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
210 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
220 GOTO 20
```

**Ce que vous verrez :** « ANNE : 1200 », « BOB : 950 », « CHLOE : 1500 » ; ou « PAS DE FICHIER SCORES » si le fichier n'existe pas encore.

## Sur la cartouche GX4000

Non : la console n'a ni lecteur de disquette ni cassette (accepté, mais sans effet).

## Voir aussi

OPENOUT, ON ERROR GOTO, LOAD.
