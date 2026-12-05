# RANDOM ★

> ★ : ajout du projet (n'existe pas dans le Locomotive BASIC).

**Rôle :** donne un nombre entier au hasard entre deux bornes, comprises.

**Écriture :**

```
RANDOM(min, max)
```

## Ce qu'il faut savoir

- `RANDOM(1,6)` : un dé de 1 à 6.
- Entiers seulement, sans calcul à virgule : bien plus court et plus rapide que RND.
- RANDOMIZE fixe le départ (même graine, même suite) ; sans lui, le départ vient de l'horloge du CPC.

## Exemple

```basic
10 REM RANDOM : cent points au hasard
20 MODE 1:CLS
30 FOR I=1 TO 100:PLOT RANDOM(0,639),RANDOM(0,399),RANDOM(1,3):NEXT
40 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
50 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
60 GOTO 20
```

**Ce que vous verrez :** cent points de trois couleurs, à des places différentes à chaque fois.

## Sur la cartouche GX4000

Oui.

## Voir aussi

RND, RANDOMIZE.
