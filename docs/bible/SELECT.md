# SELECT CASE ★

> ★ : ajout du projet (n'existe pas dans le Locomotive BASIC).

**Rôle :** choisit, parmi plusieurs cas, celui qui convient à une valeur.

**Écriture :**

```
SELECT valeur
CASE cas [, cas ...]
  instructions
CASE ELSE
  instructions
END SELECT
```

## Ce qu'il faut savoir

- La valeur peut être un nombre ou un texte ; `SELECT CASE valeur` est accepté aussi.
- Un cas peut être une valeur (`CASE 3`), un intervalle (`CASE 4 TO 6`, `CASE "A" TO "Z"`) ou une comparaison (`CASE > 10`, avec <, <=, >=, =, <>) ; plusieurs, séparés par des virgules : `CASE 1, 4 TO 6, > 10`.
- Seul le **premier** cas qui convient est fait, puis le programme continue après END SELECT.
- `CASE ELSE` (facultatif, en dernier) : quand aucun autre cas ne convient.

## Exemple

```basic
10 REM SELECT CASE : que vient-on de taper ?
20 MODE 1:PRINT "TAPEZ UNE TOUCHE"
30 K$=UPPER$(INKEY$):IF K$="" THEN 30
40 SELECT K$
50 CASE "0" TO "9"
60   PRINT K$;" : UN CHIFFRE"
70 CASE "A","E","I","O","U","Y"
80   PRINT K$;" : UNE VOYELLE"
90 CASE "A" TO "Z"
100  PRINT K$;" : UNE CONSONNE"
110 CASE ELSE
120  PRINT "UNE AUTRE TOUCHE"
130 END SELECT
140 GOTO 30
```

**Ce que vous verrez :** pour chaque touche tapée, « UN CHIFFRE », « UNE VOYELLE », « UNE CONSONNE » ou « UNE AUTRE TOUCHE ».

## Sur la cartouche GX4000

Oui.

## Voir aussi

IF, ON.
