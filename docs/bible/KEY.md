# KEY, KEY DEF, SPEED KEY

**Rôle :** KEY met un texte sur une touche de fonction ; KEY DEF change ce que fait une touche ; SPEED KEY règle la répétition des touches.

**Écriture :**

```
KEY numéro, texte
KEY DEF touche, répétition [, normal [, shift [, ctrl]]]
SPEED KEY délai, intervalle
```

## Les valeurs

| Valeur | Ce que c'est | Permis |
|---|---|---|
| `numéro` (KEY) | la touche de fonction (les touches f0 à f9 du pavé numérique sont 0 à 9) | 0 à 31, ou 128 à 159 |
| `touche` (KEY DEF) | le numéro de la touche (comme INKEY) | 0 à 79 |
| `répétition` | 1 la touche se répète en restant appuyée, 0 non | 0 ou 1 |
| `normal, shift, ctrl` | le code donné seul, avec SHIFT, avec CTRL | 0 à 255 |
| `délai, intervalle` | avant la première répétition, puis entre deux, en 50es de seconde | 1 à 255 |

## Ce qu'il faut savoir

- À la fin du programme compilé, le CPC redémarre : les touches redeviennent normales.

## Exemple

```basic
10 REM KEY DEF : la touche A ecrit un B
20 MODE 1
30 KEY DEF 69,1,66,66
40 SPEED KEY 10,2
50 PRINT "TAPEZ SUR A, PUIS ENTREE"
60 LINE INPUT "";T$
70 PRINT "VOUS AVEZ ECRIT : ";T$
80 KEY DEF 69,1,97,65
90 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
100 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
110 GOTO 20
```

**Ce que vous verrez :** la touche A écrit des B, et se répète très vite en restant appuyée ; après ENTRÉE, le texte tapé est recopié.

## Sur la cartouche GX4000

Non (accepté, mais sans effet : la console n'a pas de clavier).

## Voir aussi

INKEY, INKEY$.
