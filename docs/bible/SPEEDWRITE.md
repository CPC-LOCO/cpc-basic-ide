# SPEED WRITE

**Rôle :** choisit la vitesse d'écriture sur cassette.

**Écriture :**

```
SPEED WRITE 0
SPEED WRITE 1
```

## Ce qu'il faut savoir

- 0 : 1000 bauds (lent, le plus sûr) ; 1 : 2000 bauds (deux fois plus rapide).
- Sans effet sur la disquette.

## Exemple

```basic
10 REM SPEED WRITE : enregistrer vite sur cassette
20 MODE 1
30 SPEED WRITE 1
40 PRINT "LES FICHIERS DE CASSETTE SERONT ECRITS A 2000 BAUDS"
50 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
60 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
70 GOTO 20
```

**Ce que vous verrez :** le message ; les prochains enregistrements sur cassette iront deux fois plus vite.

## Sur la cartouche GX4000

Non : la console n'a ni lecteur de disquette ni cassette (accepté, mais sans effet).

## Voir aussi

SAVE, OPENOUT.
