# TYPO ★

> ★ : ajout du projet (n'existe pas dans le Locomotive BASIC).

**Rôle :** écrit du texte en petits caractères de 4 points sur 8 (fonte de RetroPoke) : deux fois plus de lettres par ligne que PRINT.

**Écriture :**

```
TYPO texte [, x] [, y] [;]
```

## Les valeurs

| Valeur | Ce que c'est | Permis |
|---|---|---|
| `texte` | le texte à écrire | un texte |
| `x, y` | facultatifs : la place du texte | sans BLOC : 0 à 639 et 0 à 399 (comme MOVE) ; dans un BLOC : points du MODE depuis le coin du bloc |

## Ce qu'il faut savoir

- 40 lettres par ligne en MODE 0, 80 en MODE 1, 160 en MODE 2.
- Couleurs : GRAPHICS PEN pour les lettres, GRAPHICS PAPER pour le fond (ou le papier du BLOC).
- **Sans BLOC :** le texte s'écrit au curseur graphique (ou en x, y) et le curseur avance ; x est arrondi au début d'un octet de l'écran.
- **Dans un BLOC ★ :** TYPO marche comme PRINT : à la ligne après chaque TYPO, sauf avec `;` à la fin ; à la ligne quand la ligne est pleine ; le bloc remonte quand il est plein.
- Lettres : de l'espace au `z`, avec à é ù (CPC français) ; les autres deviennent des espaces. DEFTYPO ★ redessine une lettre.
- Écrit directement dans l'écran : 2,6 à 6,4 fois plus vite que par le firmware.

## Exemple

```basic
10 REM TYPO : des petits caracteres, avec et sans BLOC
20 MODE 1:INK 0,1:INK 1,24:INK 2,0
30 GRAPHICS PEN 1
40 TYPO "Sans bloc : au curseur graphique, ici en x 0 et y 380.",0,380
50 BLOC 16,48,288,32,2
60 TYPO "Dans le bloc : comme PRINT, ";
70 TYPO "avec un point-virgule pour rester sur la ligne."
80 TYPO "Une nouvelle ligne."
90 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
100 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
110 GOTO 20
```

**Ce que vous verrez :** en haut de l'écran, une ligne en petits caractères jaunes ; plus bas, un bloc noir avec deux lignes de petits caractères.

## Sur la cartouche GX4000

Oui.

## Voir aussi

BLOC ★, DEFTYPO ★, INPUT TYPO ★, PRINT, TAG.
