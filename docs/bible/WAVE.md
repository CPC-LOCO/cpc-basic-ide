# WAVE ★

> ★ : ajout du projet (n'existe pas dans le Locomotive BASIC).

**Rôle :** joue des bruits de vagues.

**Écriture :**

```
WAVE son [, envers]
```

## Les sons

| Son | Ce que c'est |
|---|---|
| 1 | une petite vague |
| 2 | une vague moyenne |
| 3 | une grosse vague |
| 4 | un gros plouf (quelqu'un ou quelque chose qui tombe dans l'eau) |

`envers` (facultatif) : 1 joue le même son à l'envers, de la fin vers le début.

Pour la mer, mélangez les trois vagues au hasard : `WAVE 1+INT(RND*3)` (sans INT, l'arrondi donne parfois 4, le plouf).

## Ce qu'il faut savoir

- Le son part et le programme continue tout de suite.
- Les effets sonores ★ (VROOM, BOOM, SHOT, FALL, WAVE) prennent des numéros d'enveloppes ENV et ENT parmi ceux que votre programme n'utilise pas : si le programme en écrit trop, le compilateur dit lesquels sont encore libres.
- Les sons ont été choisis à l'oreille par l'auteur du projet.

## Exemple

```basic
10 REM WAVE : tous les sons, un par appui sur ESPACE
20 MODE 1
30 FOR S=1 TO 4
40 LOCATE 1,3:PRINT "WAVE";S
50 WAVE S
60 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
70 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
80 NEXT
90 GOTO 20
```

**Ce que vous verrez :** le numéro du son en cours ; vous entendrez chacun des sons, un appui sur ESPACE entre deux.

## Sur la cartouche GX4000

Oui.

## Voir aussi

BOOM ★, SHOT ★, FALL ★, VROOM ★, SOUND.
