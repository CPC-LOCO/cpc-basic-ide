# PEEK, POKE

**Rôle :** PEEK lit un octet de la mémoire ; POKE en écrit un.

**Écriture :**

```
PEEK(adresse)
POKE adresse, valeur
```

## Ce qu'il faut savoir

- L'adresse va de 0 à 65535 (`&C000` en hexadécimal) ; la valeur de 0 à 255.
- Une valeur calculée hors de 0 à 255 arrête le programme avec « Improper argument ».
- Écrire au mauvais endroit peut arrêter l'ordinateur : réservez d'abord une place avec MEMORY, ou utilisez la zone &0400 à &2FFF, réservée au programmeur.
- `@A` donne l'adresse de la variable A (pour la lire ou l'écrire avec PEEK et POKE).
- Sur la cartouche GX4000, la mémoire n'est pas rangée comme sur le CPC : les adresses du CPC n'y ont pas le même sens.

## Exemple

```basic
10 REM POKE dans l'ecran : des octets colores en haut a gauche
20 MODE 1
30 FOR I=0 TO 79:POKE &C000+I,I*3:NEXT
40 LOCATE 1,5:PRINT "OCTET 10 :";PEEK(&C000+10)
50 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
60 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
70 GOTO 20
```

**Ce que vous verrez :** une fine bande de points de toutes les couleurs sur la première ligne de l'écran, et « OCTET 10 : 30 ».

## Sur la cartouche GX4000

Oui, mais avec une mémoire rangée autrement.

## Voir aussi

MEMORY, CALL, INP.
