# UPPER$, LOWER$

**Rôle :** UPPER$ met un texte en majuscules, LOWER$ en minuscules.

**Écriture :**

```
UPPER$(texte)
LOWER$(texte)
```

## Ce qu'il faut savoir

- Pratique pour comparer une réponse sans se soucier des majuscules : `IF UPPER$(R$)="OUI" THEN …`.

## Exemple

```basic
10 REM UPPER$ et LOWER$
20 MODE 1
30 A$="Amstrad CPC"
40 PRINT UPPER$(A$)
50 PRINT LOWER$(A$)
60 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
70 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
80 GOTO 20
```

**Ce que vous verrez :** « AMSTRAD CPC » puis « amstrad cpc ».

## Sur la cartouche GX4000

Oui.

## Voir aussi

INSTR, les textes.
