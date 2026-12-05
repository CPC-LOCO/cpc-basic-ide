# MEMORY, HIMEM, FRE, CLEAR

**Rôle :** gèrent la mémoire libre du programme.

**Écriture :**

```
MEMORY adresse
HIMEM
FRE(0)
FRE("")
CLEAR
```

## Ce qu'il faut savoir

- **MEMORY adresse :** abaisse la limite de la mémoire libre ; ce qui est au-dessus vous est réservé (routines en langage machine, écrans, musiques chargés par LOAD). Trop haut ou trop bas : « Memory full », comme sur le CPC.
- **HIMEM :** le dernier octet de la mémoire libre (42619 au départ, comme le CPC avec la disquette).
- **FRE(0) :** la place libre pour les tableaux et les textes ; **FRE("")** fait d'abord le ménage des textes. Le nombre n'est pas celui du vrai CPC : un programme compilé n'est pas rangé comme un programme BASIC.
- **CLEAR :** remet toutes les variables à 0, efface les tableaux et les textes.
- Un programme trop gros pour la mémoire du CPC est refusé dès la compilation.

## Exemple

```basic
10 REM MEMORY et HIMEM
20 MODE 1
30 PRINT "HIMEM AU DEPART :";HIMEM
40 MEMORY &9FFF
50 PRINT "APRES MEMORY &9FFF :";HIMEM
60 PRINT "PLACE LIBRE :";FRE(0)
70 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
80 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
90 GOTO 20
```

**Ce que vous verrez :** « HIMEM AU DEPART : 42619 », « APRES MEMORY &9FFF : 40959 », puis la place libre. (Au retour au début, HIMEM vaut déjà 40959.)

## Sur la cartouche GX4000

Oui.

## Voir aussi

POKE, CALL, LOAD, DIM.
