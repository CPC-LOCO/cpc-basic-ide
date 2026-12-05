# ON BREAK

**Rôle :** choisit ce que fait la touche ESC pendant le programme.

**Écriture :**

```
ON BREAK GOSUB numéro de ligne
ON BREAK CONT
ON BREAK STOP
```

## Ce qu'il faut savoir

- Sans ON BREAK, ESC marche comme sur le CPC : un appui met le programme en pause ; un deuxième appui l'arrête (« Break in N ») ; une autre touche le fait repartir.
- **ON BREAK GOSUB ligne :** au deuxième appui, le sous-programme est appelé, puis le programme continue.
- **ON BREAK CONT :** ESC ne fait plus rien.
- **ON BREAK STOP :** revient au fonctionnement normal.
- Réglage **F9** de l'éditeur : « Touche ESC comme le CPC » (coché au départ) ; décoché, ESC est ignorée et le programme est un peu plus petit et plus rapide.
- ESC n'est regardée qu'entre deux instructions (pas pendant INPUT ni pendant une attente de touche).

## Exemple

```basic
10 REM ON BREAK GOSUB : ESC deux fois appelle la ligne 100
20 MODE 1:ON BREAK GOSUB 100
30 PRINT "APPUYEZ DEUX FOIS SUR ESC"
40 N=N+1:LOCATE 1,5:PRINT N;
50 GOTO 40
100 LOCATE 1,10:PRINT "ESC VU !";
110 RETURN
```

**Ce que vous verrez :** un nombre qui grandit ; deux appuis sur ESC font écrire « ESC VU ! », et le compte continue.

## Sur la cartouche GX4000

Oui.

## Voir aussi

STOP, ON ERROR GOTO.
