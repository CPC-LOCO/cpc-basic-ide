# END, STOP

**Rôle :** arrêtent le programme.

**Écriture :**

```
END
STOP
```

## Ce qu'il faut savoir

- END termine le programme sans message.
- STOP affiche « Break in N » (N : le numéro de la ligne), attend une touche, puis termine comme END. Il n'y a pas de CONT dans un programme compilé.
- Après la fin, l'ordinateur reste figé (le programme compilé ne revient pas au BASIC) : dans les exemples de cette bible, on revient plutôt au début.

## Exemple

```basic
10 REM STOP : arret avec le numero de la ligne
20 MODE 1
30 PRINT "AVANT STOP"
40 STOP
50 PRINT "CETTE LIGNE N'EST JAMAIS ECRITE"
```

**Ce que vous verrez :** « AVANT STOP », puis « Break in 40 ».

## Sur la cartouche GX4000

Oui.

## Voir aussi

ON BREAK, RUN.
