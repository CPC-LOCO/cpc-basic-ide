# IF … THEN … ELSE, END IF

**Rôle :** fait une chose seulement si une condition est vraie, et une autre sinon.

**Écriture :**

```
IF condition THEN instructions [ELSE instructions]
```

Sur plusieurs lignes ★ :

```
IF condition THEN
  instructions
ELSE
  instructions
END IF
```

## Ce qu'il faut savoir

- **Sur une ligne (comme le Locomotive BASIC) :** tout le reste de la ligne appartient au IF.
- **Sur plusieurs lignes ★ :** THEN tout seul à la fin de la ligne ouvre un bloc, qui se ferme par `END IF` (ou `ENDIF`) ; ELSE est facultatif.
- Une condition : une comparaison (`=`, `<>`, `<`, `<=`, `>`, `>=`), plusieurs reliées par AND, OR, NOT, ou un nombre seul (vrai s'il n'est pas 0).
- Après THEN ou ELSE, un numéro de ligne seul vaut un GOTO : `IF A=1 THEN 100`.
- Un bloc ouvert et jamais fermé est signalé par le compilateur, avec la ligne où il a été ouvert.

## Exemple

```basic
10 REM IF sur une ligne, puis IF sur plusieurs lignes
20 MODE 1:A=RANDOM(1,10)
30 IF A>5 THEN PRINT A;"EST GRAND" ELSE PRINT A;"EST PETIT"
40 IF A MOD 2=0 THEN
50   PRINT "ET IL EST PAIR"
60 ELSE
70   PRINT "ET IL EST IMPAIR"
80 END IF
90 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
100 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
110 GOTO 20
```

**Ce que vous verrez :** un nombre tiré au hasard de 1 à 10, « EST GRAND » ou « EST PETIT », puis « ET IL EST PAIR » ou « ET IL EST IMPAIR » ; un autre nombre à chaque appui sur ESPACE.

## Sur la cartouche GX4000

Oui.

## Voir aussi

SELECT ★, ON, WHILE.
