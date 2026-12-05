# CALL

**Rôle :** lance une routine en langage machine (assembleur Z80) rangée dans la mémoire.

**Écriture :**

```
CALL adresse [, valeur, valeur ...]
```

## Ce qu'il faut savoir

- Les valeurs sont passées comme le fait le Locomotive BASIC : A = le nombre de valeurs, IX pointe sur la liste, et DE = la dernière valeur. Un texte passe l'adresse de sa fiche (comme `@A$`).
- Les commandes RSX (`|NOM, valeurs`) suivent la même règle.
- Une adresse peut s'écrire en hexadécimal : `CALL &A000`.
- La routine doit finir par RET.
- Les routines de la ROM du CPC marchent depuis un programme compilé, sauf sur la cartouche GX4000, qui n'a pas de ROM d'Amstrad.

## Exemple

```basic
10 REM CALL : une routine de 7 octets qui appelle la ROM pour changer la couleur du bord
20 MODE 1:BORDER 1
30 MEMORY &9FFF
40 FOR I=0 TO 6:READ B:POKE &A000+I,B:NEXT
50 DATA &01,6,6,&CD,&38,&BC,&C9
60 PRINT "LD BC,&0606 : CALL &BC38 : RET"
70 CALL &A000
80 RESTORE
90 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
100 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
110 GOTO 20
```

**Ce que vous verrez :** le bord de l'écran, bleu foncé au départ, devient rouge quand la routine est appelée (SCR SET BORDER, &BC38, avec la couleur 6 dans B et C).

## Sur la cartouche GX4000

Oui pour vos propres routines ; les adresses de la ROM du CPC sont presque toutes sans effet.

## Voir aussi

POKE, PEEK, MEMORY, l'assembleur seul (menu Assembleur), les bibliothèques (Maj+F4).
