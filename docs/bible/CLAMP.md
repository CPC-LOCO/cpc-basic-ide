# CLAMP ★

> ★ : ajout du projet (n'existe pas dans le Locomotive BASIC).

**Rôle :** garde une valeur entre deux bornes.

**Écriture :**

```
CLAMP(valeur, min, max)
```

## Ce qu'il faut savoir

- Le résultat est min si la valeur est plus petite, max si elle est plus grande, sinon la valeur elle-même.
- Pratique pour qu'un personnage ne sorte pas de l'écran : `X=CLAMP(X,0,319)`.

## Exemple

```basic
10 REM CLAMP : garder X entre 0 et 100
20 MODE 1
30 PRINT CLAMP(-20,0,100);CLAMP(50,0,100);CLAMP(250,0,100)
40 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
50 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
60 GOTO 20
```

**Ce que vous verrez :** «  0  50  100 ».

## Sur la cartouche GX4000

Oui.

## Voir aussi

MIN, MAX.
