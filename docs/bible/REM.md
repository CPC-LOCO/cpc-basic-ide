# REM, '

**Rôle :** écrivent un commentaire : une note pour celui qui lit le programme.

**Écriture :**

```
REM texte
' texte
```

## Ce qu'il faut savoir

- Tout le reste de la ligne est ignoré par le compilateur : un commentaire n'ajoute rien au programme compilé.
- `'` est une façon courte d'écrire REM.

## Exemple

```basic
10 REM Un commentaire sur sa propre ligne
20 MODE 1
30 ' L'apostrophe marche aussi
40 PRINT "LES COMMENTAIRES NE S'AFFICHENT PAS"
50 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
60 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
70 GOTO 20
```

**Ce que vous verrez :** seulement « LES COMMENTAIRES NE S'AFFICHENT PAS ».

## Sur la cartouche GX4000

Oui.

## Voir aussi

DEBUG ★.
