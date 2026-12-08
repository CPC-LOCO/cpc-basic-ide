# RUN

**Rôle :** recommence le programme, au début ou à une ligne ; ou lance un autre programme.

**Écriture :**

```
RUN
RUN numéro de ligne
RUN "nom"
```

## Ce qu'il faut savoir

- **RUN** et **RUN ligne** remettent toutes les variables à 0, effacent les tableaux et les textes, remettent DATA au début et oublient les GOSUB en cours et ON ERROR GOTO.
- **RUN "nom"** lance un autre programme : avec F5, le compilateur compile aussi ce programme (fichier nom.BAS du même dossier) et le met sur la même disquette ou cassette. Sur la cartouche, il est rangé dans la cartouche.
- Avec « ! » devant le nom (`RUN "!NOM"`), la cassette ne montre pas ses messages.
- CHAIN et MERGE ne sont pas acceptés (un programme compilé ne peut pas mélanger deux programmes BASIC).

## Exemple

```basic
10 REM RUN : le compteur repart de 0
20 MODE 1
30 N=N+1:PRINT "N VAUT";N
40 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
50 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
60 RUN
```

**Ce que vous verrez :** N VAUT 1. Chaque appui sur ESPACE relance le programme depuis le début (RUN), et on voit encore N VAUT 1 : RUN remet les variables à zéro.

## Sur la cartouche GX4000

Oui, y compris `RUN "nom"` vers un programme rangé dans la cartouche.

## Voir aussi

END, CLEAR, LOAD.
