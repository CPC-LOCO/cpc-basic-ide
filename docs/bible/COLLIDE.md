# COLLIDE ★

> ★ : commande ajoutée par le projet (elle n'existe pas dans le Locomotive BASIC).

**Rôle :** dit si deux sprites se touchent.

**Écriture :**

```
COLLIDE(sprite, sprite)
```

## Ce qu'il faut savoir

- Le résultat est -1 (vrai) si les deux sprites sont montrés et que leurs rectangles se touchent ou se chevauchent, sinon 0 (faux) : `IF COLLIDE(1,2) THEN ...`.
- Ce sont les rectangles des sprites qui comptent, pas leurs points : c'est très rapide et suffisant pour la plupart des jeux.
- Un sprite caché ou jamais montré ne touche rien.

## Exemple

```basic
10 REM COLLIDE : deux envahisseurs s'arretent au contact
20 SPRITE 1:SPRITE 2:MODE 1:INK 0,1:INK 1,24:INK 2,20:INK 3,6
30 DEFSPR 1,"..3333..",".333333.","33.33.33","33333333",".3.33.3.","3......3"
40 DEFSPR 2,"..2222..",".222222.","22.22.22","22222222",".2.22.2.","2......2"
50 X=0:Y=300
60 WHILE COLLIDE(1,2)=0
70 FRAME:SPRITE 1,X,97:SPRITE 2,Y,97:X=X+2:Y=Y-2
80 WEND
90 LOCATE 1,1:PRINT "CONTACT !"
100 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
110 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
120 GOTO 20
```

**Ce que vous verrez :** un envahisseur rouge et un bleu clair avancent l'un vers l'autre, s'arrêtent en se touchant au milieu, et « CONTACT ! » s'affiche.

## Sur la cartouche GX4000

Oui.

## Voir aussi

SPRITE ★, DEFSPR ★, TEST.
