# INPUT

**Rôle :** pose une question et attend la réponse tapée au clavier, terminée par ENTRÉE.

**Écriture :**

```
INPUT [#fenêtre,] [;] ["question" ; ou ,] variable [, variable ...]
```

## Ce qu'il faut savoir

- Après la question, `;` ajoute « ? », `,` ne l'ajoute pas.
- `;` juste après INPUT : le curseur reste sur la ligne après ENTRÉE.
- Plusieurs variables : le joueur sépare ses réponses par des virgules ; s'il en manque, « ?? » demande la suite ; s'il y en a trop, « ?Extra ignored ».
- Une réponse qui ne convient pas (des lettres pour un nombre) : « ?Redo from start », et la question est reposée.
- Pendant la saisie, comme sur le CPC : flèches gauche et droite, DEL et CLR pour effacer, et la copie avec SHIFT + flèches puis COPY (Alt gauche dans WinAPE).
- Pour n'accepter que certaines touches : ACCEPT ★.

## Exemple

```basic
10 REM INPUT : un texte et deux nombres
20 MODE 1
30 INPUT "VOTRE PRENOM";P$
40 INPUT "DEUX NOMBRES SEPARES PAR UNE VIRGULE";A,B
50 PRINT "BONJOUR ";P$;", LA SOMME VAUT";A+B
60 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
70 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
80 GOTO 20
```

**Ce que vous verrez :** « VOTRE PRENOM? », puis la question des deux nombres, puis « BONJOUR …, LA SOMME VAUT … ».

## Sur la cartouche GX4000

Oui, à la manette : haut et bas changent de lettre, tir 2 change de groupe (majuscules, minuscules, chiffres, signes), droite écrit la lettre, gauche efface, tir 1 valide.

## Voir aussi

LINE INPUT, ACCEPT ★, INPUT TYPO ★, INKEY$.
