# ACCEPT ★

> ★ : ajout du projet (n'existe pas dans le Locomotive BASIC).

**Rôle :** comme INPUT, mais seules certaines touches sont acceptées, avec une longueur maximum si on veut.

**Écriture :**

```
ACCEPT permis [, longueur], ["question" ; ou ,] variable
```

## Les valeurs

| Valeur | Ce que c'est | Permis |
|---|---|---|
| `permis` | le texte des caractères acceptés | un texte (écrit ou calculé) |
| `longueur` | facultative : le nombre maximum de caractères | 1 à 255 |
| `variable` | une seule variable, texte ou nombre | |

## Ce qu'il faut savoir

- ENTRÉE et DEL marchent toujours, sans les mettre dans le texte permis.
- Les autres touches sont ignorées : rien ne s'écrit.
- Majuscules et minuscules sont des caractères différents : `"ON"` n'accepte pas `o` ni `n`.

## Exemple

```basic
10 REM ACCEPT : un age de 2 chiffres, puis oui ou non
20 MODE 1
30 ACCEPT "0123456789",2,"VOTRE AGE";A
40 ACCEPT "ON",1,"CONTINUER (O/N)";R$
50 PRINT "AGE :";A;" REPONSE : ";R$
60 LOCATE 1,25:PRINT "APPUYEZ SUR ESPACE";
70 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND
80 GOTO 20
```

**Ce que vous verrez :** seuls les chiffres s'écrivent pour l'âge (2 au plus), puis seuls O et N pour la réponse.

## Sur la cartouche GX4000

Oui : la molette de la manette ne propose que les caractères permis.

## Voir aussi

INPUT, ACCEPT TYPO ★, CLIC ★.
