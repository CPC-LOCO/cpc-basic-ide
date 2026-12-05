# CLIC ★

> ★ : ajout du projet (n'existe pas dans le Locomotive BASIC).

**Rôle :** attend l'appui sur une touche précise.

**Écriture :**

```
CLIC code
```

## Ce qu'il faut savoir

- `code` : le code du caractère attendu, de 31 à 255 (65 pour A, 97 pour a, 32 pour ESPACE, 13 n'est pas permis : utilisez INPUT).
- Les touches tapées avant CLIC sont oubliées ; les autres touches sont ignorées.
- Pendant l'attente, les sons continuent, et EVERY, AFTER, ON SQ et ESC marchent comme entre deux lignes.
- Sur la cartouche : les codes de la manette (tir 1 = 32, flèches = 240 à 243).

## Exemple

```basic
10 REM CLIC : attendre la touche A
20 MODE 1
30 PRINT "APPUYEZ SUR A (LES AUTRES TOUCHES NE FONT RIEN)"
40 CLIC 65
50 PRINT "BRAVO !"
60 PRINT "ET MAINTENANT LA BARRE D'ESPACE"
70 CLIC 32
80 GOTO 20
```

**Ce que vous verrez :** « BRAVO ! » seulement après la touche A (en majuscule), puis tout recommence après ESPACE.

## Sur la cartouche GX4000

Oui, avec les codes de la manette.

## Voir aussi

INKEY, INKEY$, PAUSE ★.
