# Les commandes AMSDOS : |DISC, |TAPE, |A, |B, |DIR, |ERA, |REN, |USER, |DRIVE

**Rôle :** les commandes du lecteur de disquette, comme dans le vrai BASIC.

**Écriture (exemples) :**

```
|DISC
|TAPE
|A
|DIR, "*.DAT"
|ERA, "VIEUX.DAT"
|REN, "NOUVEAU.DAT", "VIEUX.DAT"
|USER, 1
```

## Ce qu'il faut savoir

- Sur le CPC français, la barre `|` se tape avec la touche **ù** : l'éditeur l'affiche donc « ù » quand la version du CPC est le français (F7), comme l'écran du CPC.
- Elles passent par le mécanisme des commandes RSX : elles marchent exactement comme dans le vrai BASIC (écrans vérifiés identiques).
- |DISC et |TAPE choisissent la disquette ou la cassette pour la suite (`|DISC.IN`, `|TAPE.OUT`… pour un seul sens).
- Un texte peut être donné avec ou sans `@` : `|ERA,N$` et `|ERA,@N$` marchent tous les deux.
- `|REN` : le nouveau nom d'abord, l'ancien ensuite.

## Exemple

```basic
10 REM Commandes AMSDOS : creer, renommer, effacer un fichier
20 MODE 2
30 OPENOUT "ESSAI.DAT":PRINT #9,"BONJOUR":CLOSEOUT
40 PRINT "--- DIR :":|DIR,"*.DAT"
50 |REN,"AUTRE.DAT","ESSAI.DAT"
60 PRINT "--- APRES REN :":|DIR,"*.DAT"
70 |ERA,"AUTRE.DAT"
80 PRINT "--- APRES ERA :":|DIR,"*.DAT"
90 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
100 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
110 GOTO 20
```

**Ce que vous verrez :** ESSAI.DAT dans la liste, puis AUTRE.DAT à sa place, puis plus de fichier .DAT.

## Sur la cartouche GX4000

Non : la console n'a ni lecteur de disquette ni cassette (accepté, mais sans effet).

## Voir aussi

CAT, CALL (les commandes RSX).
