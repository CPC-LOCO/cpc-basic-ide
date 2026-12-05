# RELEASE

**Rôle :** libère les sons retenus (envoyés par SOUND avec +64 dans le canal).

**Écriture :**

```
RELEASE canaux
```

## Ce qu'il faut savoir

- `canaux` : 1 canal A, 2 canal B, 4 canal C, additionnés (7 = les trois), de 0 à 7.
- Un son retenu attend dans la file jusqu'à RELEASE : on prépare plusieurs sons, puis on les lance d'un coup, au bon moment.

## Exemple

```basic
10 REM RELEASE : trois notes preparees, lancees ensemble
20 MODE 1
30 SOUND 1+64,478,100:SOUND 2+64,379,100:SOUND 4+64,319,100
40 PRINT "LES NOTES ATTENDENT... APPUYEZ SUR ESPACE"
50 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
60 RELEASE 7
70 PRINT "LIBEREES !"
80 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
90 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
100 GOTO 20
```

**Ce que vous verrez :** rien ne se fait entendre jusqu'à l'appui sur ESPACE ; alors un accord de trois notes part, et « LIBEREES ! » s'affiche.

## Sur la cartouche GX4000

Oui.

## Voir aussi

SOUND, SQ.
