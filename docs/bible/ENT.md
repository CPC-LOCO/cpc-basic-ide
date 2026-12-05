# ENT

**Rôle :** décrit une enveloppe de ton : comment la hauteur d'un son change pendant qu'il joue (sirène, vibrato…).

**Écriture :**

```
ENT numéro, nombre de pas, écart, durée d'un pas [, nombre, écart, durée ...]
```

## Les valeurs

| Valeur | Ce que c'est | Permis |
|---|---|---|
| `numéro` | le numéro de l'enveloppe (négatif : elle se répète tant que le son dure) | -15 à 15 |
| `nombre de pas` | combien de fois la période change | 0 à 239 |
| `écart` | de combien la période change à chaque pas (positif : le son descend) | -128 à 127 |
| `durée d'un pas` | en centièmes de seconde | 0 à 255 |

## Ce qu'il faut savoir

- Jusqu'à 5 parties de trois nombres.
- Avec un numéro négatif dans ENT et la valeur positive dans SOUND, l'enveloppe se répète : idéal pour une sirène.
- Les effets sonores ★ (VROOM, BOOM, SHOT, FALL, WAVE) prennent des numéros d'enveloppes ENV et ENT parmi ceux que votre programme n'utilise pas : si le programme en écrit trop, le compilateur dit lesquels sont encore libres.

## Exemple

```basic
10 REM ENT : une sirene
20 MODE 1
30 ENT -1,20,-5,2,20,5,2
40 SOUND 1,300,300,12,0,1
50 PRINT "UNE SIRENE PENDANT 3 SECONDES"
60 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
70 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
80 GOTO 20
```

**Ce que vous verrez :** le message ; vous entendrez un son qui monte et descend sans arrêt pendant 3 secondes.

## Sur la cartouche GX4000

Oui.

## Voir aussi

SOUND, ENV.
