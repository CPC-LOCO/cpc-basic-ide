# FALL ★

> ★ : ajout du projet (n'existe pas dans le Locomotive BASIC).

**Rôle :** joue une chute.

**Écriture :**

```
FALL son
```

## Les sons

| Son | Ce que c'est |
|---|---|
| 1 | une chute dans le vide, puis le sol |
| 2 | une vie perdue |

## Ce qu'il faut savoir

- Le son part et le programme continue tout de suite.
- Les effets sonores ★ (VROOM, BOOM, SHOT, FALL, WAVE) prennent des numéros d'enveloppes ENV et ENT parmi ceux que votre programme n'utilise pas : si le programme en écrit trop, le compilateur dit lesquels sont encore libres.
- Les sons ont été choisis à l'oreille par l'auteur du projet.

## Exemple

```basic
10 REM FALL : tous les sons, un par appui sur ESPACE
20 MODE 1
30 FOR S=1 TO 2
40 LOCATE 1,3:PRINT "FALL";S
50 FALL S
60 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
70 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
80 NEXT
90 GOTO 20
```

**Ce que vous verrez :** le numéro du son en cours ; vous entendrez chacun des sons, un appui sur ESPACE entre deux.

## Sur la cartouche GX4000

Oui.

## Voir aussi

BOOM ★, SHOT ★, VROOM ★, WAVE ★, SOUND.
