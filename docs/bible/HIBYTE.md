# HIBYTE, LOBYTE ★

> ★ : ajout du projet (n'existe pas dans le Locomotive BASIC).

**Rôle :** donnent l'octet fort ou l'octet faible d'un nombre de 16 bits.

**Écriture :**

```
HIBYTE(nombre)
LOBYTE(nombre)
```

## Ce qu'il faut savoir

- Le résultat va de 0 à 255 : `HIBYTE(&C050)` = &C0 (192), `LOBYTE(&C050)` = &50 (80).
- Pratique pour POKE une adresse en deux octets.

## Exemple

```basic
10 REM HIBYTE et LOBYTE
20 MODE 1:A=&C050
30 PRINT "OCTET FORT :";HIBYTE(A)
40 PRINT "OCTET FAIBLE :";LOBYTE(A)
50 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
60 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
70 GOTO 20
```

**Ce que vous verrez :** « OCTET FORT : 192 » puis « OCTET FAIBLE : 80 ».

## Sur la cartouche GX4000

Oui.

## Voir aussi

POKE, HEX$.
