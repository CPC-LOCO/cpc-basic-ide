# INPUT TYPO, ACCEPT TYPO ★

> ★ : ajout du projet (n'existe pas dans le Locomotive BASIC).

**Rôle :** comme INPUT et ACCEPT, mais la question et la réponse s'écrivent en petits caractères de TYPO, dans le BLOC s'il y en a un.

**Écriture :**

```
INPUT TYPO [;] ["question" ; ou ,] variable [, variable ...]
ACCEPT TYPO permis [, longueur], ["question";] variable
```

## Ce qu'il faut savoir

- Mêmes règles qu'INPUT et ACCEPT : « ? », plusieurs variables, « ?? », « ?Redo from start », « ?Extra ignored » (en petits caractères aussi).
- Un petit curseur « _ » montre où s'écrit la lettre suivante ; DEL efface la dernière lettre, ENTRÉE valide. Les flèches et COPY ne servent pas ici.
- Dans un BLOC, après ENTRÉE, la suite part à la ligne (sauf avec `;` juste après INPUT TYPO).
- Sans BLOC, la saisie s'écrit au curseur graphique.

## Exemple

```basic
10 REM INPUT TYPO et ACCEPT TYPO dans un bloc
20 MODE 1:INK 0,1:INK 1,24:INK 2,0
30 GRAPHICS PEN 1:BLOC 16,48,288,48,2
40 INPUT TYPO "Votre prenom";P$
50 ACCEPT TYPO "0123456789",2,"Votre age";A
60 TYPO "Bonjour "+P$+", dans 10 ans vous aurez"+STR$(A+10)+" ans."
70 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
80 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
90 GOTO 20
```

**Ce que vous verrez :** un bloc noir où les questions, vos réponses et la phrase finale s'écrivent en petits caractères jaunes.

## Sur la cartouche GX4000

Oui, à la manette : la lettre proposée apparaît dans le bloc, en couleurs inversées.

## Voir aussi

TYPO ★, BLOC ★, INPUT, ACCEPT ★.
