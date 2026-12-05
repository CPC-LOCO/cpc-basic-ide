# DEFINT, DEFREAL, DEFSTR

**Rôle :** choisissent le genre des variables sans signe, selon leur première lettre.

**Écriture :**

```
DEFINT lettres
DEFREAL lettres
DEFSTR lettres
```

## Ce qu'il faut savoir

- Attention : `X=7/2` donne 3 même si X est à virgule, car 7 et 2 sont deux entiers (la division reste entière) ; écrivez plutôt `X=7:X=X/2`.

- Les lettres s'écrivent seules ou en intervalles : `DEFINT A-C, X`.
- **DEFINT** : nombres entiers ; **DEFREAL** : nombres à virgule ; **DEFSTR** : textes (`DEFSTR N` : N veut dire N$).
- Ils valent pour tout le programme et passent avant le réglage F8.
- Un signe écrit (`A%`, `A!`, `A$`) passe toujours avant.

## Exemple

```basic
10 REM DEFREAL et DEFSTR
20 MODE 1
30 DEFREAL X:DEFSTR N
40 X=7:X=X/2:N="SEPT DEMI"
50 PRINT N;" =";X
60 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
70 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
80 GOTO 20
```

**Ce que vous verrez :** « SEPT DEMI = 3.5 ».

## Sur la cartouche GX4000

Oui.

## Voir aussi

Les variables, DECLARE ★.
