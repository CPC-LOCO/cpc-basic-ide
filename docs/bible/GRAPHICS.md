# GRAPHICS PEN, GRAPHICS PAPER

**Rôle :** choisissent les encres des dessins : GRAPHICS PEN pour le trait, GRAPHICS PAPER pour le fond.

**Écriture :**

```
GRAPHICS PEN stylo [, mode]
GRAPHICS PAPER fond
```

## Les valeurs

| Valeur | Ce que c'est | Permis |
|---|---|---|
| `stylo` | l'encre des traits et des points | 0 à 15 |
| `mode` | facultatif : le fond des traits en pointillés (MASK) | 0 opaque, 1 transparent |
| `fond` | l'encre du fond : CLG, les trous des pointillés, le fond des petits caractères de TYPO | 0 à 15 |

## Ce qu'il faut savoir

- Le stylo sert à PLOT, DRAW, BOX, CIRCLE, ELLIPSE, STAR et TYPO quand on ne leur en donne pas.
- Avec `GRAPHICS PEN stylo, 1`, les trous d'une ligne en pointillés laissent voir ce qu'il y avait dessous.
- Ces mots n'existent que dans le BASIC du 664 et du 6128 ; un programme compilé les apporte aussi sur le 464.

## Exemple

```basic
10 REM GRAPHICS PEN et GRAPHICS PAPER
20 MODE 1:INK 0,1:INK 1,24:INK 2,20:INK 3,6
30 GRAPHICS PAPER 2:CLG
40 GRAPHICS PEN 3
50 MOVE 100,100:DRAW 540,300
60 BOX 20,20,100,60
70 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
80 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
90 GOTO 20
```

**Ce que vous verrez :** un écran bleu clair, un trait rouge en biais, et un cadre rouge en haut à gauche.

## Sur la cartouche GX4000

Oui.

## Voir aussi

CLG, MASK, PEN, PAPER, TYPO ★.
