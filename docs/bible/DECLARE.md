# DECLARE, OPTION EXPLICIT ★

> ★ : ajout du projet (n'existe pas dans le Locomotive BASIC).

**Rôle :** OPTION EXPLICIT oblige à déclarer chaque variable avant de s'en servir ; DECLARE déclare des variables simples.

**Écriture :**

```
OPTION EXPLICIT
DECLARE nom [, nom ...]
```

## Ce qu'il faut savoir

- **Pourquoi :** sans OPTION EXPLICIT, une faute de frappe (`SCOER` au lieu de `SCORE`) crée une nouvelle variable sans rien dire. Avec, le compilateur signale le nom inconnu.
- OPTION EXPLICIT se place tout au début du programme (seules des lignes REM avant), une seule fois.
- Une variable se déclare avec DECLARE (variable simple), BYTE, LONG, ou DIM (tableau), avant sa première utilisation.
- Sans OPTION EXPLICIT, DECLARE est permis aussi : il vérifie seulement qu'un nom n'est pas déclaré deux fois.

## Exemple

```basic
10 REM OPTION EXPLICIT : chaque variable est declaree
20 OPTION EXPLICIT
30 DECLARE SCORE,NOM$,I
40 MODE 1:NOM$="JOUEUR 1"
50 FOR I=1 TO 3:SCORE=SCORE+I*10:NEXT
60 PRINT NOM$;" :";SCORE
70 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
80 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
90 GOTO 40
```

**Ce que vous verrez :** JOUEUR 1 : 60. Chaque appui sur ESPACE revient à la ligne 40 sans remettre SCORE à 0 : on voit ensuite JOUEUR 1 : 120, puis 180, et ainsi de suite.

## Erreurs possibles

| Ce qui est écrit | Ce qui se passe |
|---|---|
| `SCOER=5` avec OPTION EXPLICIT | le compilateur dit que la variable SCOER n'est pas déclarée, et que c'est peut-être une faute de frappe |

## Sur la cartouche GX4000

Oui.

## Voir aussi

Les variables, BYTE ★, LONG ★, DIM.
