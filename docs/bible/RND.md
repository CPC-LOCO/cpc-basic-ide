# RND, RANDOMIZE

**Rôle :** RND donne un nombre au hasard entre 0 et 1 ; RANDOMIZE choisit le départ du hasard.

**Écriture :**

```
RND[(valeur)]
RANDOMIZE [graine]
```

## Ce qu'il faut savoir

- `RND` donne un nombre à virgule de 0 (compris) à 1 (pas compris) : `INT(RND*6)+1` donne un dé de 1 à 6.
- `RANDOMIZE graine` : la même graine redonne la même suite (pratique pour essayer un jeu) ; `RANDOMIZE TIME` part de l'horloge.
- Pour un entier entre deux bornes, RANDOM ★ est plus simple et bien plus rapide.

## Exemple

```basic
10 REM RND : dix des
20 MODE 1:RANDOMIZE TIME
30 FOR I=1 TO 10:PRINT INT(RND*6)+1;:NEXT
40 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
50 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
60 GOTO 20
```

**Ce que vous verrez :** dix nombres de 1 à 6, différents à chaque fois.

## Sur la cartouche GX4000

Oui.

## Voir aussi

RANDOM ★.
