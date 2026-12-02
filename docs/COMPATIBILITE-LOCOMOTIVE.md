# Compatibilité avec le Locomotive BASIC

Cette page recense **toutes les instructions, fonctions et opérateurs** du Locomotive BASIC et dit où en est le compilateur pour chacun. Elle sert à garder une vue d'ensemble avant d'ajouter des commandes nouvelles (règle D053). **Elle doit être mise à jour à chaque nouvelle commande.**

Date de l'inventaire : 13 novembre 2026 (mis à jour après le lot A). État relevé dans le code (`Parser.cs`, `Lexer.cs`, `CodeGenerator.cs`), pas de mémoire. Version du compilateur : 357 tests réussis avant le lot A (396 avec le lot A, 450 avec le lot B, 481 avec le lot C (parties 1 et MEMORY), 534 avec DIM, 568 avec DATA / READ / RESTORE, 609 avec le lot D, 622 avec @, 657 avec les textes E1, 685 avec E2, 700 avec E3a, 721 avec E3b : lot E terminé).

**Source de la liste :** table des mots du Locomotive BASIC et index des commandes et fonctions de cpcwiki ([Technical information about Locomotive BASIC](https://www.cpcwiki.eu/index.php/Technical_information_about_Locomotive_BASIC), [Locomotive BASIC](https://cpcwiki.eu/index.php/BASIC)). Les mots marqués « BASIC 1.1 » n'existent que sur les CPC 664 et 6128.

## Légende

- **Faite** : fonctionne comme dans le Locomotive.
- **Partielle** : fonctionne, mais une partie de la syntaxe manque (voir la remarque).
- **Écart voulu** : fonctionne autrement, volontairement.
- **À faire** : pas encore reconnue par le compilateur (message « commande inconnue » ou refus).
- **Mode direct** : n'a de sens que dans l'éditeur ligne à ligne du CPC. Proposé : sans objet.
- **Ajout du projet** : n'existe pas dans le Locomotive.

## Résumé

Mise à jour le 16 nov. 2026, après le lot I. Sur **151 entrées** du Locomotive BASIC (hors mode direct) : **101** faites, **11** partielles, **2** écarts voulus, **37** à faire. Les **7** commandes du mode direct deviennent des commandes de l'éditeur (D077), à faire. Le projet ajoute en plus des entrées nouvelles (section 13).

Une entrée peut regrouper plusieurs mots proches (par exemple « MOVE / MOVER ») : ces nombres comptent des lignes du tableau, pas des mots du dictionnaire.

## Ce qui bloque le plus de choses

Mise à jour le 16 nov. 2026 :

1. **FOR avec une limite ou un pas calculés** (`FOR I = 1 TO N`) : fait et validé le 16 nov. 2026 (D078).
2. **Les interruptions et les erreurs** (lot I) : AFTER, EVERY, ON ERROR GOTO, ON SQ, ON BREAK : faits le 16 nov. 2026 (D079 à D083).
3. **La disquette et la cassette** (lot J) : LOAD, SAVE, fichiers de données.
4. **Les commandes RSX et CALL avec des valeurs** : nécessaires au programme de référence de l'utilisateur (`docs\PROGRAMME-DE-REFERENCE-RSX.md`).

## 1. Structure du programme et déroulement

| Mot | Rôle | État | Remarque |
|---|---|---|---|
| `REM et '` | commentaire | Faite |  |
| `:` | sépare deux instructions sur une ligne | Faite |  |
| `LET (et affectation sans LET)` | donne une valeur à une variable | Faite | Entiers 16 bits seulement. |
| `END` | termine le programme | Faite | Le programme attend une touche puis redémarre. |
| `STOP` | arrête le programme | Faite | « Break in N » puis fin (D081). Pas de CONT dans un programme compilé. |
| `FOR … TO … STEP … NEXT` | boucle comptée | Faite | Limite et pas écrits ou calculés (D078) ; test au début ; après la boucle, la variable vaut la valeur suivante, comme le Locomotive. |
| `WHILE … WEND` | boucle tant que | Faite | Condition : toute valeur (vraie si elle n'est pas 0), comme le Locomotive. D060. |
| `IF … THEN … ELSE` | condition | Faite | Condition : toute valeur (vraie si elle n'est pas 0), D060. `THEN 100` et `ELSE 200` (numéro de ligne seul) sont acceptés. Le bloc sur plusieurs lignes avec END IF est un ajout du projet. |
| `GOTO / GO TO` | saut à une ligne | Faite | Numéro de ligne écrit en chiffres (1 à 65529) ; ligne inexistante refusée à la compilation. |
| `GOSUB / GO SUB` | appel d'un sous-programme | Faite | Comme GOTO. |
| `RETURN` | retour d'un sous-programme | Faite | RETURN sans GOSUB : « Unexpected RETURN in N » (D081). |
| `ON x GOTO` | saut selon une valeur | Faite | 0 ou plus de N : le programme continue ; hors de 0 à 255 : « Improper argument » (D097). |
| `ON x GOSUB` | appel selon une valeur | Faite | Comme ON x GOTO (D097). |
| `CALL` | appelle un programme en langage machine | Faite | Avec valeurs : CALL adresse, v1, v2… (D089). |
| `CHAIN` | charge et lance un autre programme | Écart voulu | Refusé à la compilation (les variables ne peuvent pas passer d'un programme compilé à l'autre) : RUN "nom" et un fichier (D086). |
| `CHAIN MERGE` | charge un autre programme en gardant les variables | Écart voulu | Refusé : ajoute des lignes BASIC (D086). |
| `RUN` | lance un programme (aussi RUN "fichier") | Faite | RUN "nom" lance un autre programme compilé (nom.BIN), D086 ; sur la cartouche GX4000, le programme est rangé dans la cartouche et lu de là (D207) ; RUN et RUN ligne recommencent le programme (D090). |
| `CLEAR` | efface les variables | Faite | D090. |
| `CLEAR INPUT` | vide le tampon du clavier | Faite |  |
| `TRON / TROFF` | suivi des lignes (débogage) | Faite | D088. |
| `ON BREAK CONT / GOSUB / STOP` | réaction à la touche ESC | Faite | D083. Touche ESC : réglage F9 de l'éditeur (comme le CPC par défaut). |
| `ON ERROR GOTO` | réaction à une erreur | Faite | D080. |
| `RESUME` | reprise après une erreur | Faite | RESUME, RESUME NEXT, RESUME ligne (D080). |
| `ERROR` | provoque une erreur | Faite | D080. |
| `ERL` | numéro de la ligne en erreur | Faite | D080. |
| `ERR` | numéro de l'erreur | Faite | D080. |
| `DERR` | erreur du disque | Faite | D099 : code d'erreur d'AMSDOS (146 : fichier absent), 0 au départ. Marche aussi sur le 464. |

## 2. Variables, constantes, données et mémoire

| Mot | Rôle | État | Remarque |
|---|---|---|---|
| `Variables entières (A, A%)` | nombre entier | Écart voulu | Le Locomotive : A est un réel. Ici A et A% sont deux variables entières 16 bits distinctes. |
| `Variables réelles (A!)` | nombre à virgule | Faite | Lot F (D068 à D070) : calculs, comparaisons, PRINT, FOR, INPUT, @, tableaux, DATA, READ, VAL, STR$. |
| `Variables chaînes (A$)` | texte | Faite | Variables, +, comparaisons, PRINT, INPUT (D062), tableaux de textes (D065). |
| `Nombres décimaux entiers` | constantes 0 à 32767 (et négatifs) | Faite |  |
| `Nombres hexadécimaux et binaires (&H, &X)` | constantes écrites en base 16 ou 2 | Faite | &C9, &HC9, &X1010, de &0 à &FFFF (&FFFF = -1). D060. |
| `Nombres réels (3.14, 1E5)` | constantes à virgule | Fait | Lot F1b1 (D068) : calculs par la ROM (464 et 664/6128), affichage identique au vrai BASIC, Overflow et Division by zero qui laissent continuer. Entre deux entiers, le calcul reste entier (7/2 = 3, D066). |
| `DEFINT / DEFREAL / DEFSTR` | type des variables selon la première lettre | Fait | Lot F1b2 (D068) : valent pour tout le programme ; après DEFINT A-Z, A et A% sont la même variable. Réglage F8 = DEFREAL A-Z. |
| `DIM` | tableaux | Faite | Tableaux d'entiers, une ou plusieurs dimensions, taille écrite ou calculée, création automatique (0 à 10) sans DIM, vérification des cases (« Subscript out of range »). Textes et réels avec les lots E et F. D058. |
| `ERASE` | efface un tableau | Faite | Lot K8 (D096) : la place est rendue, les tableaux suivants descendent (textes compris). Écart : le nombre de dimensions ne peut pas changer (D058). |
| `DATA` | données dans le programme | Faite | Nombres entiers (-32768 à 65535, &hexadécimal), textes entre guillemets ou non, éléments vides (D059, D060, D064). Réels avec le lot F. |
| `READ` | lit les données | Faite | Dans une variable, une case de tableau ou une variable texte (READ A$ rend un nombre tel qu'il est écrit) ; « DATA exhausted », « Type mismatch ». D059, D064. |
| `RESTORE` | relit les données depuis une ligne | Faite | RESTORE seul ou RESTORE ligne. D059. |
| `DEF FN / FN` | fonction définie par le programmeur | Faite | Lot K7 (D095) : FNNOM ou FN NOM, valeurs locales, textes et nombres à virgule. Écarts : sans signe, valeurs entières (D026, message avec la solution) ; fonction inconnue, en double ou qui s'appelle elle-même : refusée à la compilation. |
| `SWAP` | échange deux variables | Écart voulu | N'existe pas dans le Locomotive BASIC (SugarBox, 16 nov. 2026 : « Syntax error ») ; seul WINDOW SWAP existe (fait, D072). |
| `MEMORY` | limite la mémoire du BASIC | Faite | Protège le haut de la mémoire : le compilateur vérifie que le programme tient dessous (si l'adresse est un nombre écrit). D057. Adresse calculée à virgule permise (MEMORY HIMEM-1000, D094). Plus haut que &A67B ou sous le programme : « Memory full », à la compilation pour un nombre écrit, à l'exécution pour un calcul (D125). |
| `HIMEM` | haut de la mémoire du BASIC | Faite | Lot K6 (D094) : nombre à virgule (42619, ou l'adresse de MEMORY). |
| `FRE` | mémoire libre | Faite | Lot K6 (D094) : FRE(0), FRE("") avec ménage des textes. Le nombre diffère du vrai CPC (programme compilé). |
| `PEEK` | lit un octet en mémoire | Faite | Adresse de 0 à 65535. |
| `POKE` | écrit un octet en mémoire | Faite | Valeur de 0 à 255 ; adresse de 0 à 65535. Valeur calculée hors de 0 à 255 : « Improper argument », comme le CPC (D128). |
| `INP` | lit un port | Faite | Port de 0 à 65535. |
| `OUT` | écrit sur un port | Faite | Valeur de 0 à 255 ; valeur calculée hors de 0 à 255 : « Improper argument » (D128). |
| `WAIT` | attend un état sur un port | Faite | Lot K6 (D094) : WAIT port, masque [, inversion]. |
| `UNT` | convertit une adresse en entier signé | Faite | Lot K6 (D094). |
| `| (commandes RSX)` | appelle une extension | Faite | |NOM, valeurs (D089) ; inconnue : « Unknown command ». Commandes AMSDOS essayées dans un programme compilé, écrans identiques au vrai BASIC (D129) : |DIR, |REN, |ERA, |USER, |DRIVE, |A, |DISC, |TAPE, |DISC.IN, |DISC.OUT, |TAPE.IN, |TAPE.OUT, avec textes, variables avec ou sans @. Pas essayées : |B, |CPM. |
| `@` | adresse d'une variable | Faite | `@A`, `@A%`, `@T(3)` (D061), `@A$` = adresse de la fiche de 3 octets (D064). CALL et RSX (D089, D124) : un texte passe l'adresse de sa fiche avec ou sans @ sur tous les CPC (le 464 exige @) ; un nombre passe sa valeur, ou son adresse avec @. |
| `DI / EI` | coupe / remet les interruptions | Faite | Retient / laisse partir les appels des minuteries (D079). |
| `SYMBOL` | redéfinit un caractère | Faite | D075. |
| `SYMBOL AFTER` | réserve les caractères redéfinissables | Faite | D075. 240 à 255 redessinables dès le départ. |

## 3. Texte et fenêtres d'affichage

| Mot | Rôle | État | Remarque |
|---|---|---|---|
| `PRINT et ?` | affiche du texte et des nombres | Faite | Séparateurs « ; » et « , » (zones), TAB, SPC (D073), fenêtres #0 à #7 (D072). USING (D074, D098). Lettres accentuées et signes du CPC avec les codes de la version choisie, français par défaut (D126) ; un caractère absent de tous les CPC (ê) est refusé à la compilation. Éditeur : F7 choisit la version, les textes montrent ce que le CPC affichera (D127). |
| `TAB / SPC` | positionne ou saute des colonnes dans PRINT | Faite | D073. |
| `USING` | format d'affichage des nombres (PRINT USING) | Faite | D074 : tous les formats ; D098 : format dans une variable ou un calcul, lu à l'exécution. |
| `WRITE` | affiche avec guillemets et virgules | Faite | Avec #0 à #7 (D073). |
| `LOCATE` | place le curseur de texte | Faite | Avec #n (D072). Colonne et ligne de 1 à 255 ; calculées hors limites : Improper argument (D236). |
| `CLS` | efface l'écran de texte | Faite | Avec #n (D072). |
| `PEN` | couleur du texte | Faite | Avec #n (D072) ; mode transparent PEN stylo, 1 (D104). Stylo calculé hors de 0 à 15 : Improper argument (D236). |
| `PAPER` | couleur du fond du texte | Faite | Avec #n (D072). Calculé hors de 0 à 15 : Improper argument (D236). |
| `INK` | couleur associée à un stylo (avec clignotement) | Faite | Couleurs 0 à 31 (27 à 31 = 13, 7, 25, 1, 19, comme la ROM) ; calculées hors limites : Improper argument (D236). |
| `BORDER` | couleur du cadre (avec clignotement) | Faite | Couleurs 0 à 31 ; calculées hors limites : Improper argument (D236). |
| `MODE` | mode d'écran 0, 1 ou 2 | Faite | Calculé hors de 0 à 2 : Improper argument (D236). |
| `WINDOW` | fenêtre de texte | Faite | D072. |
| `WINDOW SWAP` | échange deux fenêtres | Faite | D072. |
| `CURSOR` | affiche ou cache le curseur | Faite | D102 (BASIC 1.1, marche sur tous les CPC). « CURSOR ,1 » (utilisateur seul) accepté depuis D123. |
| `WIDTH` | largeur de ligne de l'imprimante | Faite | D100 : 1 à 255 (255 : pas de retour automatique), 132 au départ. |
| `ZONE` | largeur des zones de PRINT | Faite | D073. |
| `TAG` | texte aux coordonnées graphiques | Faite | Avec #n (D075). |
| `TAGOFF` | fin de TAG | Faite | Avec #n (D075). |
| `SPEED INK` | vitesse du clignotement des couleurs | Faite | D091. |
| `FRAME` | attend le balayage de l'écran | Faite | D102 (BASIC 1.1, marche sur tous les CPC). |
| `POS` | colonne du curseur | Faite | POS(#0) à POS(#7), D072 ; POS(#8), D100. |
| `VPOS` | ligne du curseur | Faite | D072. |
| `COPYCHR$` | caractère lu à l'écran | Faite | D102 (BASIC 1.1, marche sur tous les CPC). |

## 4. Graphismes

Ces commandes utilisent le repère du Locomotive : 640 × 400, origine en bas à gauche (D047).

| Mot | Rôle | État | Remarque |
|---|---|---|---|
| `MOVE / MOVER` | déplace le curseur graphique | Faite | Stylo et mode facultatifs. |
| `PLOT / PLOTR` | allume un point | Faite | Stylo et mode facultatifs. Sur CPC, nos points rapides (sans mode d'écriture, MASK ni événements), mêmes points que la ROM (D210). |
| `DRAW / DRAWR` | trace une ligne | Faite | Stylo et mode facultatifs. |
| `ORIGIN` | origine des coordonnées graphiques | Faite | ORIGIN x, y [, gauche, droite, haut, bas] : fenêtre graphique (D104). |
| `CLG` | efface l'écran graphique | Faite | Avec un stylo facultatif. |
| `GRAPHICS PEN` | stylo et mode de remplissage des tracés | Faite | GRAPHICS PEN stylo [, mode] (D106, D110, tous les CPC). |
| `GRAPHICS PAPER` | fond des tracés | Faite | D106 (tous les CPC). |
| `MASK` | motif des lignes | Faite | D110 : MASK motif [, premier point], sur tous les CPC (SCR WRITE détourné). « MASK ,1 » sans motif accepté depuis D123. |
| `FILL` | remplit une zone | Faite | D108, D109 : notre propre routine, sur tous les CPC (passage par les côtés seulement), deux fois plus rapide que celle du 6128. |
| `TEST / TESTR` | lit la couleur d'un point | Faite | Le curseur graphique va au point, comme le vrai BASIC (D091). |
| `XPOS / YPOS` | position du curseur graphique | Faite | D091. |

## 5. Son

| Mot | Rôle | État | Remarque |
|---|---|---|---|
| `SOUND` | joue un son | Fait | Lot G1 (D071), par la ROM ; valeurs vides permises. |
| `ENT` | enveloppe de hauteur | Fait | Lot G1 (D071), avec la forme « = » ; négatif : se répète. |
| `ENV` | enveloppe de volume | Fait | Lot G1 (D071), avec la forme « = ». |
| `RELEASE` | libère les files de son | Fait | Lot G1 (D071). |
| `SQ (fonction)` | état d'une file de son | Fait | Lot G1 (D071). |
| `ON SQ GOSUB` | appel quand une file se libère | Faite | D082. |

## 6. Clavier, manettes et saisie

| Mot | Rôle | État | Remarque |
|---|---|---|---|
| `INKEY` | état d'une touche | Faite | À confirmer dans WinAPE (`examples\clavier.bas`). |
| `INKEY$` | touche appuyée | Faite | D064. |
| `JOY` | état de la manette | Faite | JOY avec une valeur autre que 0 ou 1 lit la manette 1. |
| `KEY` | définit une touche de fonction | Faite | D092. |
| `KEY DEF` | définit le comportement d'une touche | Faite | D092. |
| `SPEED KEY` | vitesse de répétition des touches | Faite | D091. |
| `INPUT` | saisie d'une valeur au clavier | Faite | Entiers, nombres à virgule et textes, dans des variables ou des cases de tableau (D055, D059, D062, D065, D068) ; fenêtres #0 à #7 (D072) ; édition de la ligne comme le vrai BASIC, avec COPY (D076). |
| `LINE INPUT` | saisie d'une ligne de texte | Faite | Dans une variable texte ou une case d'un tableau de textes. D064, D065. Fenêtres #0 à #7 (D072). |

## 7. Disquette et cassette

| Mot | Rôle | État | Remarque |
|---|---|---|---|
| `CAT` | catalogue | Faite | D085. |
| `LOAD` | charge un fichier | Faite | Fichiers binaires (écrans…), D085. Un programme BASIC : « File type error ». Sur la cartouche GX4000 : le fichier du dossier est rangé dans la cartouche et lu de là (D208) ; F5 le met aussi sur la disquette (D209) et sur la cassette (D211). |
| `SAVE` | enregistre un fichier | Faite | `SAVE "nom",B,début,longueur`, D085. Sans `,B` : refusé (le programme BASIC n'existe plus). |
| `MERGE` | fusionne un programme | Écart voulu | Refusé : ajoute des lignes BASIC (D086). |
| `OPENIN / CLOSEIN` | ouvre / ferme un fichier en lecture | Faite | D084. |
| `OPENOUT / CLOSEOUT` | ouvre / ferme un fichier en écriture | Faite | D084. CLOSEOUT nécessaire avant la fin. |
| `EOF` | fin de fichier | Faite | D084. |
| `PRINT # / INPUT # / LINE INPUT # / WRITE #` | lecture et écriture dans un flux | Faite | #9 (fichier), D084. #8 (imprimante) avec PRINT, WRITE et POS, D100. |
| `SPEED WRITE` | vitesse d'écriture sur cassette | Faite | D085. |

## 8. Chaînes de caractères

Tout cela attend les variables chaînes (A$).

| Mot | Rôle | État | Remarque |
|---|---|---|---|
| `ASC` | code d'un caractère | Faite | D063. |
| `CHR$` | caractère d'un code | Faite | D063. |
| `LEFT$` | début d'un texte | Faite | D063. |
| `RIGHT$` | fin d'un texte | Faite | D063. |
| `MID$ (fonction et instruction)` | milieu d'un texte, remplacement | Faite | Fonction (D063) et `MID$(A$, début [, longueur]) = texte` (D065). |
| `LEN` | longueur | Faite | D062. |
| `INSTR` | cherche un texte dans un autre | Faite | D063. |
| `LOWER$ / UPPER$` | minuscules / majuscules | Faite | Lettres de A à Z. D063. |
| `STR$` | nombre en texte | Faite | D063 ; nombres à virgule : D070. |
| `VAL` | texte en nombre | Faite | Décimal, &hexadécimal, &Xbinaire (D063) ; nombre à virgule depuis D070, lu comme le vrai BASIC. |
| `STRING$` | répète un caractère | Faite | D063. |
| `SPACE$` | suite d'espaces | Faite | D063. |
| `BIN$` | nombre en binaire | Faite | D063. |
| `HEX$` | nombre en hexadécimal | Faite | D063. |
| `DEC$` | nombre formaté | Faite | D103 (BASIC 1.1, marche sur tous les CPC) : format écrit ou dans une variable. |

## 9. Mathématiques et nombres au hasard

| Mot | Rôle | État | Remarque |
|---|---|---|---|
| `ABS` | valeur absolue | Faite |  |
| `SGN` | signe | Faite |  |
| `MIN / MAX` | plus petite / plus grande valeur | Faite | Deux valeurs ou plus. |
| `RANDOMIZE` | initialise le hasard | Faite | Avec ou sans nombre. |
| `RND` | nombre au hasard | Fait | Lot F2 (D069) : RND, RND(0), RND(négatif). Suite différente du vrai CPC. RANDOM(min, max) reste disponible (ajout). |
| `INT / FIX / CINT / ROUND / CREAL` | arrondis et conversions | Fait | Lot F2 (D069). La ROM rend la partie entière sur 4 octets : reconvertie par BINARY TO REAL. |
| `SQR` | racine carrée | Fait | Lot F2 (D069) : Improper argument si négatif. |
| `EXP / LOG / LOG10` | exponentielle, logarithmes | Fait | Lot F2 (D069). |
| `SIN / COS / TAN / ATN` | trigonométrie | Fait | Lot F2 (D069). |
| `PI` | valeur de pi | Fait | Lot F2 (D069). |
| `DEG / RAD` | degrés ou radians | Fait | Lot F2 (D069). |

## 10. Opérateurs

| Mot | Rôle | État | Remarque |
|---|---|---|---|
| `+  -  *` | addition, soustraction, multiplication | Faite | Entiers 16 bits. |
| `/` | division | Écart voulu | Le Locomotive donne un réel. Ici la division est entière. |
| `\` | division entière | Faite |  |
| `MOD` | reste de la division | Faite |  |
| `^` | puissance | Faite | À virgule dès qu'un côté l'est (D068) ; entre deux entiers, le calcul reste entier sur 16 bits (choix D066, D060). |
| `=  <>  <  >  <=  >=` | comparaisons | Faite | Aussi comme valeur : -1 si vraie, 0 sinon. D060. |
| `AND / OR` | et / ou | Faite | Bit à bit, comme le Locomotive. D060. |
| `XOR` | ou exclusif | Faite | Bit à bit. D060. |
| `NOT` | contraire | Faite | Inverse tous les bits. D060. |

## 11. Temps et interruptions

| Mot | Rôle | État | Remarque |
|---|---|---|---|
| `TIME` | compteur de temps (300 par seconde) | Faite | Avec le réglage F8 : complet (32 bits, à virgule). Sans F8 : les 16 bits du bas, en entier (choix de l'utilisateur, D097). |
| `AFTER` | action après un délai | Faite | D079. |
| `EVERY` | action répétée | Faite | D079. |
| `REMAIN` | temps restant d'un compteur | Faite | D079. |

## 12. Mode direct : éditer et gérer le programme

Un programme compilé n'a pas de mode direct. **Décision de l'utilisateur (15 nov. 2026, D077) :** ces commandes deviennent des commandes **de l'éditeur**, avec le même rôle que sur le CPC. Elles se tapent dans le texte du programme, **sans numéro de ligne** (par exemple `LIST` seul sur une ligne).

| Mot | Rôle | État | Remarque |
|---|---|---|---|
| `AUTO` | numérotation automatique | Éditeur, faite | AUTO début,pas ; ESC ou ligne vide l'arrête ; s'arrête aussi devant un numéro qui existe déjà (D116). |
| `CONT` | reprend après STOP | Éditeur, faite | Affiche son rôle en BASIC, comme CLEAR (D115). |
| `DELETE` | supprime des lignes | Éditeur, faite | DELETE 30, 10-50, -50, 100-, seul ; toujours une confirmation ; Ctrl+Z remet tout (D120). |
| `EDIT` | modifie une ligne | Éditeur, faite | Place le curseur à la fin de la ligne demandée (D115). |
| `LIST` | affiche le programme | Éditeur, faite | Range les lignes par numéro et les écrit comme le CPC (mots en majuscules) ; LIST plage amène le curseur ; Ctrl+Z annule (D122). |
| `NEW` | efface le programme | Éditeur, faite | Avec la question « Enregistrer ? » si le programme a été modifié (D115). |
| `RENUM` | renumérote | Éditeur, faite | RENUM nouveau,ancien,pas ; GOTO, GOSUB, THEN, ELSE, RESTORE, RESUME, RUN corrigés ; Ctrl+Z annule (D117). Erreur prévue avec les étiquettes, quand elles viendront. |
| `CLEAR`, `MEMORY`, `RUN`, `LOAD`, `SAVE`, `MERGE`, `CAT`, `CHAIN`, commandes AMSDOS (`|DISC`, `|TAPE`, `|A`, `|B`, `|DIR`, `|ERA`, `|REN`, `|USER`) | tapées dans l'éditeur sans numéro de ligne | Éditeur, faite | Affichent à quoi la commande correspond dans le langage BASIC (D077, D115). |

## 13. Ajouts du projet (hors Locomotive BASIC)

Ces mots sont **réservés** : une variable portant ce nom ne compile plus. Un programme écrit pour le Locomotive qui utiliserait l'un d'eux comme nom de variable devra être modifié.

| Mot | Rôle | État | Remarque |
|---|---|---|---|
| `BOX` | rectangle : contour et remplissage | Ajout du projet | BOX x1, y1, x2, y2 [, stylo [, remplissage]], repère natif (D048, D051). |
| `DEBUG` | affiche les variables et leurs valeurs (mise au point) | Ajout du projet | Seulement avec le réglage « Mise au point » (F2) ; sinon ignoré. ESPACE : suite ; S : plus aucun DEBUG (D136). `DEBUG A,B$` : seulement ces variables, dans l'ordre écrit (D137) ; `DEBUG T(I)` : une seule case, avec son vrai numéro (D138). |
| `CIRCLE` | rond : contour et remplissage | Ajout du projet | CIRCLE x, y, rayon (0 à 1000) [, stylo [, remplissage]], repère natif, rond sur un vrai moniteur Amstrad : largeur ×0,54 / ×1,078 / ×2,16 selon le MODE (D130, D140 ; un peu plus large que haut dans un émulateur à points carrés). |
| `ELLIPSE` | ovale droit ou incliné : contour et remplissage | Ajout du projet | ELLIPSE x, y, rayon x, rayon y (0 à 1000) [, stylo [, remplissage [, angle]]], places vides permises (`ELLIPSE 160,100,50,20,,,30`) ; angle en degrés, le côté droit monte quand il est positif ; même largeur que CIRCLE (vrai moniteur, D140) ; deux rayons égaux = CIRCLE (D139). |
| `STAR` | étoile (et polygone) : contour | Ajout du projet, **bibliothèque GRAPHIQUE** (D150, D151) | STAR x, y, rayon interne, rayon externe, pointes (2 à 100) [, stylo] [, remplissage] [, angle] ; repère natif et largeur de CIRCLE ; angle 0 : une pointe en haut ; remplissage accepté mais pas encore dessiné. Écrite en assembleur dans `bibliotheques\GRAPHIQUE\STAR.cmd.asm`. |
| `ISIN`, `ICOS` | sinus et cosinus rapides en entiers | Ajout du projet | ISIN(angle, échelle), ICOS(angle, échelle) : sinus ou cosinus x échelle, arrondi ; angle en degrés au degré près (table) ; environ 15 fois plus rapide que SIN et COS pour placer des points ; SIN et COS restent ceux du Locomotive (D142). |
| `DECLARE` | déclare des variables simples | Ajout du projet | DECLARE A, B$, C! : sans code ; une seule fois, avant l'usage (D233). |
| `OPTION EXPLICIT` | déclaration obligatoire | Ajout du projet | Tout au début du programme ; ensuite toute variable doit être déclarée par DECLARE, BYTE ou DIM (D233). |
| `LONG` | entier long (32 bits) | Ajout du projet | LONG A, B : -2147483648 à 2147483647, 4 octets ; vaut pour tout le programme (A% reste un entier normal). Étape 1 (D241) : =, + et -, comparaisons, PRINT ; un long rangé dans un entier normal : Overflow s'il ne tient pas. Étape 2 (D242) : * \ / MOD ABS SGN. Étape 3a (D243) : mélange avec les nombres à virgule (arrondi, Overflow), STR$. Étape 3b (D244) : tableaux (LONG T puis DIM T(n)), FOR, READ, INPUT ; CALL et RSX : valeur sur 2 octets, @L pour les 4 octets. Étape 4 (D245) : cartouche GX4000, DEBUG, liste des variables. Terminé. Mot réservé. |
| `BYTE` | variable sur un octet | Ajout du projet | Déclaration obligatoire avant usage. `BYTE T` avant `DIM T(100)` : tableau d'octets, 0 à 255, 1 octet par case (D221). |
| `EXIT / CONTINUE` | sortie / suite d'une boucle | Ajout du projet |  |
| `END IF / ENDIF` | fin d'un IF en bloc | Ajout du projet |  |
| `REPEAT … UNTIL` | boucle jusqu'à | Ajout du projet | REPEAT et UNTIL sont de nouveaux mots réservés (le Locomotive n'a que WHILE … WEND). |
| `DO … LOOP` | boucle sans fin ou avec condition | Ajout du projet |  |
| `HIBYTE / LOBYTE` | octet de poids fort / faible | Ajout du projet |  |
| `CLAMP` | borne une valeur | Ajout du projet | CLAMP(valeur, min, max). |
| `RANDOM` | nombre au hasard entre deux bornes | Ajout du projet | RANDOM(min, max). |
| `PAINT` | colorie la zone de l'encre qui est sous le curseur graphique | Ajout du projet | PAINT encre (D107, D108) : seulement les points de cette encre qui se touchent par les côtés. Idée de l'utilisateur. |
| `DEFSPR` | dessin d'un sprite | Ajout du projet | DEFSPR n, "ligne", "ligne"... (n de 1 à 16) : une lettre par point, « . » laisse voir le décor, 0 à 9 et A à F : le stylo. Plusieurs lignes DEFSPR qui se suivent avec le même numéro ajoutent des lignes au dessin ; 16 x 16 points au plus. Forme proposée par l'utilisateur (D198). |
| `SPRITE` | montre, déplace ou cache un sprite | Ajout du projet | SPRITE n, x, y : montré (ou déplacé), coin en haut à gauche, points du MODE en cours (comme BOX), au point près ; le décor dessous est gardé et rendu. SPRITE n : caché. Le plus grand numéro passe devant ; des sprites qui se croisent gardent le bon décor (D198, D199, D201). Marche aussi sur la cartouche GX4000. |
| `SELECT … CASE … END SELECT` | choisir entre plusieurs cas | Ajout du projet | SELECT valeur (nombre ou texte ; SELECT CASE valeur accepté aussi), puis CASE valeur, CASE valeur TO valeur, CASE > valeur (<, <=, >=, =, <>), plusieurs séparés par des virgules, CASE ELSE, END SELECT. Le premier CASE qui convient est exécuté. Pas de mot IS (D206). |
| `PAUSE` | attend un temps donné | Ajout du projet | PAUSE [heure,][minute,] seconde, valeurs de 0 à 32767 ; minuteries et ESC continuent pendant l'attente. Idée de l'utilisateur (D049, D222). |
| `CLIC` | attend une touche précise | Ajout du projet | CLIC code ASCII de 31 à 255 ; touches tapées avant oubliées. Idée de l'utilisateur (D049, D222). |
| `ACCEPT` | saisie limitée à certains caractères | Ajout du projet | ACCEPT permis [, longueur] , ["question" ; ou ,] variable ; une variable, texte ou nombre ; longueur de 1 à 255, facultative. INPUT ne change pas. Idée de l'utilisateur (D223). |
| « ! » devant un nom de fichier | cassette sans messages | Faite | RUN, LOAD, SAVE, OPENIN, OPENOUT : « ! » = pas de messages de la cassette, comme le CPC ; ignoré sur disquette et cartouche (D224). |
| `COLLIDE` | deux sprites se touchent ? | Ajout du projet | COLLIDE(a, b) : -1 si les deux sprites sont montrés et que leurs rectangles se touchent, sinon 0 (D200). |

**SCROLL** est fait (D232 : SCROLL x, y, largeur, hauteur, dx, dy [, boucle], une zone point par point). **WAVE son [, envers]** est fait (D219 : 1 petite vague, 2 vague moyenne, 3 grosse vague, 4 gros plouf ; 1 : à l'envers). Depuis D218, les effets prennent leurs numéros d'enveloppes parmi ceux que le programme n'écrit pas lui-même (les numéros fixes ci-dessous sont ceux d'avant). **FALL son** est fait (D217 : 1 chute dans le vide puis le sol, 2 vie perdue ; enveloppes ENV 2 et 3, ENT 4 et 5). **SHOT son** est fait (D215 : 1 laser, 2 missile, 3 rafale, 4 vitre qui casse ; enveloppes ENV 4 à 8, ENT 6 et 7). **BOOM son [, durée]** est fait (D214 : 1 voiture qui explose, 2 feu d'artifice, 3 pétard, 4 marteau, 5 malus ; enveloppes ENV 9 et 10, ENT 8 à 10). **VROOM son** est fait (D213 : 1 moteur qui monte, 2 ralenti, 3 moteur qui descend ; enveloppes ENV 12 à 15 et ENT 11 à 15). (STAR est faite, dans la bibliothèque GRAPHIQUE ; POLYGON ne sera pas faite : STAR dessine aussi les polygones, D150.)

## Règles pour les prochaines commandes

- **Le nom d'une commande ne doit pas être celui d'un mot du Locomotive.** Si un mot est pris par le Locomotive, il garde le sens du Locomotive (exemple : `PAUSE` est réservé à la gestion du temps, D049).
- **Toute nouvelle commande est ajoutée dans la section 13**, avec son état, et la liste des mots réservés est tenue à jour.
- **Les commandes de dessin nouvelles** suivent la règle D052 (contour puis remplissage, très rapides).

## Ordre de travail proposé (à valider)

Ce n'est pas une décision : c'est ma proposition, à discuter.

1. **Lot A : sauts et sous-programmes (fait, validé).** GOTO, GOSUB, RETURN, ON … GOTO / GOSUB, STOP.
2. **Lot B : clavier et manettes (INKEY, JOY, CLEAR INPUT, INPUT (entiers) faits ; INKEY$ après les chaînes).** INKEY, INKEY$, JOY, puis INPUT pour les nombres.
3. **Lot C : données et mémoire.** DIM, DATA / READ / RESTORE, PEEK, POKE, CALL, INP, OUT, MEMORY.
4. **Lot D : nombres hexadécimaux, XOR, NOT, ^, comparaisons comme valeurs (fait, validé, D060).**
5. **Lot E : chaînes de caractères (fait, D062 à D065 ; reste DEC$).**
6. **Lot F : réels et fonctions mathématiques.**
7. **Lot G : son.** SOUND, ENT, ENV, RELEASE, SQ, ON SQ GOSUB.
8. **Lot H : fenêtres et mise en forme.** WINDOW, TAB, SPC, USING, ZONE, SYMBOL, TAG, flux #. Étapes (D072) : H1 fenêtres et #n (validée), H2 virgule, ZONE, TAB, SPC, WRITE (validée, D073) ; H3 PRINT USING (validée, D074) ; H4 SYMBOL, TAG (validée, D075) ; H5 édition de la ligne d'INPUT avec COPY (validée, D076). **Lot H terminé.**
9. **Lot I : interruptions et erreurs.** AFTER, EVERY, REMAIN, ON BREAK, ON ERROR GOTO, RESUME.
10. **Lot J : disquette et cassette.** CAT, LOAD, SAVE, OPENIN, OPENOUT, flux.

Les commandes nouvelles (CIRCLE, ELLIPSE, STAR, PAINT, POLYGON, SPRITE…) peuvent s'intercaler à tout moment : elles n'empêchent aucun de ces lots, car elles prennent des nombres entiers qui resteront valables quand les réels arriveront.

