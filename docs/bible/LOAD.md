# LOAD

**Rôle :** charge un fichier binaire dans la mémoire (un écran, une musique, une routine).

**Écriture :**

```
LOAD "nom" [, adresse]
```

## Ce qu'il faut savoir

- Sans adresse, le fichier va à l'adresse où il a été enregistré.
- On ne charge qu'au-dessus de la limite de MEMORY (ou dans l'écran, `&C000`) : sinon « Memory full », comme sur le CPC.
- **Pratique :** un fichier `nom.BIN` posé dans le dossier du programme est mis tout seul sur la disquette, la cassette ou la cartouche par F5 ou Ctrl+F5 (par exemple un écran dessiné avec un autre logiciel).
- Seuls les fichiers binaires se chargent : un programme BASIC ou un fichier texte donne « File type error ».
- Avec « ! » devant le nom (`"!NOM"`), la cassette ne montre pas ses messages (« Press PLAY then any key »…).

## Exemple

Voir l'exemple de SAVE, qui enregistre l'écran puis le recharge avec `LOAD "ECRAN",&C000`.

```basic
10 REM LOAD : charger une image ECRAN.BIN posee dans le dossier du programme
20 MODE 1:ON ERROR GOTO 100
30 LOAD "ECRAN",&C000
40 GOTO 200
100 PRINT "PAS D'IMAGE ECRAN.BIN":RESUME 200
200 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
210 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
220 GOTO 20
```

**Ce que vous verrez :** l'image ECRAN.BIN si elle existe (par exemple celle enregistrée par l'exemple de SAVE), sinon « PAS D'IMAGE ECRAN.BIN ».

## Sur la cartouche GX4000

Oui : les fichiers `.BIN` du dossier sont rangés dans la cartouche, et LOAD les en sort.

## Voir aussi

SAVE, MEMORY, RUN, PACK (UNPACK).
