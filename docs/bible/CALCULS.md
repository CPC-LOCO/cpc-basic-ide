# Les calculs : + - * / \ ^ MOD

**Rôle :** calculent avec des nombres.

**Écriture :**

```
a + b    a - b    a * b    a / b    a \ b    a ^ b    a MOD b
```

## Ce qu'il faut savoir

- **Ordre :** `^` d'abord, puis `*` `/` `\` `MOD`, puis `+` `-` ; les parenthèses changent l'ordre : `(2+3)*4` = 20.
- **`/` entre deux entiers reste entier** (7/2 = 3), pour la vitesse : c'est une différence voulue avec le vrai BASIC. Avec un nombre à virgule (une variable `A!`, `CREAL(A)/B`, ou le réglage F8), le résultat est à virgule.
- **`\`** : division entière, tronquée vers 0 (-7\2 = -3) ; **MOD** : le reste, avec le signe du nombre de gauche (-7 MOD 3 = -1).
- **`^`** : la puissance (2^10 = 1024), toujours à virgule.
- Un calcul entier qui dépasse -32768 à 32767 repart de l'autre côté sans message (200*200 = -25536) ; pour de grands nombres, LONG ★ ou les nombres à virgule.
- Une division par un 0 calculé arrête le programme avec « Division by zero » (ON ERROR GOTO peut l'intercepter) ; par un 0 écrit, le compilateur le refuse.
- Avec un nombre écrit en clair, `*`, `\` et `MOD` par 2, 4, 8… sont très rapides.

## Exemple

```basic
10 REM Les calculs
20 MODE 1:A=17:B=5:C!=17
30 PRINT "17 + 5 =";A+B;"  17 - 5 =";A-B
40 PRINT "17 * 5 =";A*B;"  17 / 5 =";A/B
50 PRINT "17 MOD 5 =";A MOD B;"  2 ^ 10 =";2^10
60 PRINT "17! / 5 =";C!/5
70 PRINT "(2 + 3) * 4 =";(2+3)*4
80 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
90 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
100 GOTO 20
```

**Ce que vous verrez :** « 17 + 5 = 22  17 - 5 = 12 », « 17 * 5 = 85  17 / 5 = 3 », « 17 MOD 5 = 2  2 ^ 10 = 1024 », « 17! / 5 = 3.4 », « (2 + 3) * 4 = 20 ».

## Sur la cartouche GX4000

Oui.

## Voir aussi

Les variables, INT, LONG ★, la logique (AND, OR).
