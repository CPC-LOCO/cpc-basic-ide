# DEF FN, FN

**Rôle :** DEF FN écrit une petite fonction de calcul ; FN l'utilise.

**Écriture :**

```
DEF FNnom[(valeur, valeur ...)] = calcul
FNnom[(valeur, valeur ...)]
```

## Ce qu'il faut savoir

- Le nom suit les règles des variables : `FNA$` rend un texte, `FNR!` un nombre à virgule.
- Les noms entre parenthèses ne touchent pas les variables du programme qui portent le même nom ; le calcul peut utiliser les autres variables du programme.
- DEF FN peut être écrit avant ou après l'appel.
- **Différences avec le vrai BASIC :** une fonction jamais définie ou définie deux fois est signalée par le compilateur ; une fonction qui s'appelle elle-même est refusée ; sans signe, les valeurs sont entières (le message dit comment écrire `X!` quand une virgule serait perdue).

## Exemple

```basic
10 REM DEF FN : deux petites fonctions
20 MODE 1
30 DEF FNCARRE(N)=N*N
40 DEF FNCRIE$(T$)=UPPER$(T$)+" !"
50 FOR I=1 TO 5:PRINT FNCARRE(I);:NEXT
60 PRINT:PRINT FNCRIE$("bonjour")
70 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
80 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
90 GOTO 20
```

**Ce que vous verrez :** «  1  4  9  16  25 », puis « BONJOUR ! ».

## Sur la cartouche GX4000

Oui.

## Voir aussi

Les variables, GOSUB.
