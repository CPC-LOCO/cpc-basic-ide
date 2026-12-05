# BLOC ★

> ★ : ajout du projet (n'existe pas dans le Locomotive BASIC).

**Rôle :** découpe une zone de l'écran pour les petits caractères de TYPO, comme WINDOW pour PRINT.

**Écriture :**

```
BLOC x, y, largeur, hauteur [, papier]
```

## Les valeurs

| Valeur | Ce que c'est | Permis |
|---|---|---|
| `x, y` | le coin en haut à gauche du bloc, en points du MODE | nombres entiers |
| `largeur, hauteur` | la taille du bloc, en points du MODE | 0 à 640 et 0 à 200 |
| `papier` | facultatif : l'encre du fond du bloc (sinon GRAPHICS PAPER) | 0 à 15 |

## Ce qu'il faut savoir

- Le bloc est effacé à sa déclaration ; il est arrondi aux caractères de 8 × 8 points et coupé aux bords de l'écran.
- Ensuite, TYPO, INPUT TYPO et ACCEPT TYPO écrivent dans le bloc, automatiquement.
- Dans le bloc, x et y de TYPO comptent depuis le coin du bloc ; quand il est plein, son contenu remonte d'une ligne.
- Un nouveau BLOC remplace l'ancien.

## Exemple

```basic
10 REM BLOC : un bloc qui defile
20 MODE 1:INK 0,1:INK 1,24:INK 2,0
30 GRAPHICS PEN 1
40 BLOC 16,48,288,40,2
50 FOR I=1 TO 12
60 TYPO "Ligne"+STR$(I)+" : seules les 5 dernieres restent visibles."
70 NEXT
80 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
90 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
100 GOTO 20
```

**Ce que vous verrez :** un bloc noir de 5 lignes ; les lignes 8 à 12 y restent, les premières sont montées et ont disparu.

## Sur la cartouche GX4000

Oui.

## Voir aussi

TYPO ★, INPUT TYPO ★, WINDOW.
