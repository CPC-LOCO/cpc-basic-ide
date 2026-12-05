# CURSOR

**Rôle :** montre ou cache le curseur du texte.

**Écriture :**

```
CURSOR système [, utilisateur]
CURSOR , utilisateur
```

## Ce qu'il faut savoir

- Le curseur n'est visible que si les deux valeurs valent 1.
- `CURSOR 1` le montre pendant les attentes (par exemple pendant INKEY$) ; `CURSOR 0` le cache.

## Exemple

```basic
10 REM CURSOR : le curseur visible pendant l'attente
20 MODE 1:CURSOR 1,1
30 PRINT "LE CURSEUR EST VISIBLE : ";
40 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
50 CURSOR 0:PRINT:PRINT "LE CURSEUR EST CACHE"
60 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
70 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
80 GOTO 20
```

**Ce que vous verrez :** un carré de curseur après le texte, qui disparaît après l'appui sur ESPACE.

## Sur la cartouche GX4000

Non (accepté, mais sans effet).

## Voir aussi

LOCATE, INKEY$.
