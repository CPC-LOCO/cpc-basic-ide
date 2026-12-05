# WRITE

**Rôle :** écrit des valeurs séparées par des virgules, les textes entre guillemets : la forme que relit INPUT #9.

**Écriture :**

```
WRITE [#fenêtre,] valeur [, valeur ...]
```

## Ce qu'il faut savoir

- Les nombres sont écrits sans espace autour.
- Sert surtout à enregistrer des données dans un fichier (`WRITE #9`), qui se relisent ensuite avec `INPUT #9`.

## Exemple

```basic
10 REM WRITE : la difference avec PRINT
20 MODE 1:N$="CPC":A=6128
30 PRINT N$;A
40 WRITE N$,A
50 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
60 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
70 GOTO 20
```

**Ce que vous verrez :** « CPC 6128 » puis « "CPC",6128 ».

## Sur la cartouche GX4000

Oui (à l'écran ; la console n'a ni disquette ni cassette).

## Voir aussi

PRINT, INPUT, OPENOUT.
