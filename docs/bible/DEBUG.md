# DEBUG ★

> ★ : ajout du projet (n'existe pas dans le Locomotive BASIC).

**Rôle :** montre la valeur des variables à un endroit du programme, pour la mise au point.

**Écriture :**

```
DEBUG
DEBUG variable [, variable ...]
```

## Ce qu'il faut savoir

- DEBUG ne fait quelque chose que si le réglage **F2 « Mise au point (DEBUG) »** de l'éditeur est coché ; décoché, les DEBUG sont ignorés et n'ajoutent rien au programme : on peut les laisser.
- `DEBUG` seul montre toutes les variables, par ordre alphabétique ; `DEBUG A,B$` seulement celles-là, dans l'ordre écrit.
- L'affichage commence par « DEBUG ligne N », puis s'arrête : **ESPACE** continue, **S** arrête ce DEBUG et tous les suivants.
- F4 (liste des variables) montre aussi toutes les variables du programme, sans le lancer.

## Exemple

```basic
10 REM DEBUG : voir les variables pendant la boucle (cochez F2)
20 MODE 1:NOM$="CPC"
30 FOR I=1 TO 3
40 SCORE=I*10
50 DEBUG I,SCORE,NOM$
60 NEXT
70 PRINT "FIN"
80 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
90 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
100 GOTO 20
```

**Ce que vous verrez :** avec F2 coché, trois arrêts « DEBUG ligne 50 » avec I= 1  SCORE= 10  NOM$="CPC", puis I= 2… ; sans F2, seulement « FIN ».

## Sur la cartouche GX4000

Oui.

## Voir aussi

TRON, la liste des variables (F4).
