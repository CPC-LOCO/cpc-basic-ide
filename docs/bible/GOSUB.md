# GOSUB, RETURN

**Rôle :** GOSUB va à un sous-programme ; RETURN y met fin et revient juste après le GOSUB.

**Écriture :**

```
GOSUB numéro de ligne
RETURN
```

## Ce qu'il faut savoir

- Un sous-programme évite d'écrire plusieurs fois les mêmes lignes (par exemple l'attente de la barre d'espace).
- Un sous-programme peut en appeler un autre.
- `GO SUB` en deux mots est accepté.
- Un RETURN sans GOSUB en cours arrête le programme avec « Unexpected RETURN in N » (ON ERROR GOTO peut l'intercepter).
- Pensez à mettre END ou un GOTO avant le premier sous-programme, pour ne pas y entrer par erreur.

## Exemple

```basic
10 REM GOSUB : le meme sous-programme appele trois fois
20 MODE 1
30 T$="PREMIER":GOSUB 100
40 T$="DEUXIEME":GOSUB 100
50 T$="TROISIEME":GOSUB 100
60 GOTO 20
100 PRINT T$;" APPEL"
110 PRINT "APPUYEZ SUR ESPACE"
120 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
130 RETURN
```

**Ce que vous verrez :** « PREMIER APPEL », puis après ESPACE « DEUXIEME APPEL », puis « TROISIEME APPEL », et tout recommence.

## Sur la cartouche GX4000

Oui.

## Voir aussi

GOTO, ON, END.
