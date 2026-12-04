# CLG

**Rôle :** efface la fenêtre graphique (tout l'écran s'il n'y en a pas) avec l'encre du fond des dessins.

**Écriture :**

```
CLG [stylo]
```

## Les valeurs

| Valeur | Ce que c'est | Permis |
|---|---|---|
| `stylo` | facultatif : l'encre du fond, qui devient aussi celle de GRAPHICS PAPER | 0 à 15 |

## Ce qu'il faut savoir

- CLS efface la fenêtre de texte, CLG la fenêtre graphique.
- Sans valeur, CLG prend l'encre de GRAPHICS PAPER.

## Exemple

```basic
10 REM CLG : l'ecran change de couleur a chaque appui
20 MODE 1:INK 0,1:INK 1,24:INK 2,20:INK 3,6
30 FOR C=1 TO 3
40 CLG C
50 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
60 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
70 NEXT
80 GOTO 20
```

**Ce que vous verrez :** l'écran devient jaune, puis bleu clair, puis rouge, un appui sur ESPACE à chaque fois.

## Sur la cartouche GX4000

Oui.

## Voir aussi

GRAPHICS PAPER, ORIGIN, CLS.
