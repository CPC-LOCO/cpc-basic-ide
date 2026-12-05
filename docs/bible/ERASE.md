# ERASE

**Rôle :** efface un tableau et rend sa place dans la mémoire.

**Écriture :**

```
ERASE nom [, nom ...]
```

## Ce qu'il faut savoir

- Après ERASE, le tableau peut être recréé par DIM (avec le même nombre de dimensions).
- Effacer un tableau jamais créé ou déjà effacé arrête le programme avec « Improper argument ».
- On écrit le nom seul, sans parenthèses : `ERASE T`.

## Exemple

```basic
10 REM ERASE : la memoire libre avant et apres
20 MODE 1
30 DIM T(1000)
40 PRINT "AVEC LE TABLEAU :";FRE(0)
50 ERASE T
60 PRINT "APRES ERASE :";FRE(0)
70 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
80 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
90 GOTO 20
```

**Ce que vous verrez :** deux nombres ; le deuxième est plus grand d'environ 2000 (1001 cases de 2 octets rendues).

## Sur la cartouche GX4000

Oui.

## Voir aussi

DIM, FRE.
