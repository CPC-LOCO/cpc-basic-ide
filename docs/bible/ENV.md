# ENV

**Rôle :** décrit une enveloppe de volume : comment le volume d'un son change pendant qu'il joue.

**Écriture :**

```
ENV numéro, nombre de pas, écart, durée d'un pas [, nombre, écart, durée ...]
```

## Les valeurs

| Valeur | Ce que c'est | Permis |
|---|---|---|
| `numéro` | le numéro de l'enveloppe, donné ensuite à SOUND | 1 à 15 |
| `nombre de pas` | combien de fois le volume change | 0 à 127 |
| `écart` | de combien il change à chaque pas | -128 à 127 |
| `durée d'un pas` | en centièmes de seconde | 0 à 255 |

## Ce qu'il faut savoir

- Jusqu'à 5 parties de trois nombres, jouées l'une après l'autre.
- Exemple de son qui s'éteint doucement : `ENV 1,15,-1,10` (15 pas, le volume baisse de 1 tous les 10 centièmes).
- Les effets sonores ★ (VROOM, BOOM, SHOT, FALL, WAVE) prennent des numéros d'enveloppes ENV et ENT parmi ceux que votre programme n'utilise pas : si le programme en écrit trop, le compilateur dit lesquels sont encore libres.

## Exemple

```basic
10 REM ENV : une note qui monte puis s'eteint
20 MODE 1
30 ENV 1,12,1,3,12,-1,6
40 SOUND 1,284,0,0,1
50 PRINT "UNE NOTE QUI ENFLE PUIS S'ETEINT"
60 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
70 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
80 GOTO 20
```

**Ce que vous verrez :** le message ; vous entendrez une note qui part de rien, devient forte, puis s'éteint doucement.

## Sur la cartouche GX4000

Oui.

## Voir aussi

SOUND, ENT.
