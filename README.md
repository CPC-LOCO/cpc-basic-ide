# CPC BASIC IDE (nom provisoire)

Un éditeur coloré et un compilateur pour un **BASIC évolué**, dérivé du Locomotive BASIC, qui crée des jeux pour **Amstrad CPC** : disquettes `.dsk`, cassettes `.cdt` et cartouches GX4000 `.cpr`.

Pensé pour celles et ceux qui veulent créer des jeux sans bien connaître la programmation, avec une bible d'instructions illustrée d'exemples réels.

> **État du projet : version de test 0.12.0.** Presque tout le Locomotive BASIC est compilé en langage machine (l'inventaire est terminé : voir [`docs/COMPATIBILITE-LOCOMOTIVE.md`](docs/COMPATIBILITE-LOCOMOTIVE.md)), avec des commandes en plus (CIRCLE, ELLIPSE, ISIN, ICOS, BOX, PAINT, DEBUG, STAR, TYPO...), des **bibliothèques de commandes** que chacun peut écrire en assembleur Z80 (Maj+F4), un **assembleur seul** (menu Assembleur), la **cassette** et la **cartouche GX4000** (Ctrl+F5, notre propre petit système, aucune ROM d'Amstrad). Sprites : DEFSPR, SPRITE et COLLIDE (16 sprites, jusqu'à 16 × 16 points). Effets sonores : VROOM, BOOM, SHOT, FALL, WAVE. Sur cartouche, plusieurs programmes et des fichiers de données (RUN "nom", LOAD). Téléchargement : onglet **Releases** ; aide pour les testeurs : [`.github/TESTEURS.md`](.github/TESTEURS.md). Nouveau dans la 0.12.0 : `PACK` et `UNPACK` (images d'écran compactées, affichées d'un coup, aussi sur cartouche), l'**éditeur de bruitages** (menu Outils : SOUND, ENV, ENT, écoutés tout de suite sur le PC), et le coloriage de Noël plus rapide (`noeldess.bas` fait l'image, `noel.bas` l'affiche). Dans la 0.11.0 : **la bible**, le manuel de toutes les commandes en français (dossier [`docs/bible`](docs/bible/LISEZMOI.md), et Maj+F1 sur un mot dans l'éditeur), le correcteur ligne par ligne (Ctrl+E), `BLOC`, `TYPO` comme `PRINT`, `INPUT TYPO` et `ACCEPT TYPO` (petits caractères, aussi sur cartouche), et `noel.bas` devenu un coloriage de Noël. Dans la 0.10.0 : entiers longs (`LONG`, 32 bits), `SCROLL`, `OPTION EXPLICIT` et `DECLARE`, des messages d'erreur plus clairs (avec souvent un « EXEMPLE : » corrigé), et l'exemple `noel.bas`. Dans la 0.9.0 : tableaux d'octets, `PAUSE`, `CLIC`, `ACCEPT` (saisie limitée), cassette sans messages (`RUN "!NOM"`), et dans l'éditeur Nouveau (Ctrl+N), le glisser-déposer, les planches des caractères et des couleurs, les éditeurs de caractères et de sprites (menu Outils).

## Ce qui fonctionne aujourd'hui

- **Éditeur** : coloration du BASIC, barre de menus, commandes du CPC tapées sans numéro (NEW, AUTO, RENUM, LIST...), compilation (F5) ou simple vérification (Maj+F5), panneau des messages où Entrée mène à la ligne fautive, liste des variables (F4), lettres accentuées telles que le CPC les affichera (F7).
- **Compilateur** : textes, nombres à virgule (mêmes résultats que le vrai BASIC), tableaux, graphismes, sons, fichiers, interruptions, erreurs ; ne lie que les routines utilisées ; crée un `.dsk` avec un chargeur BASIC. Un programme compilé marche sur le 464, le 664 et le 6128. Lancement dans l'émulateur par `RUN"NOM"`.
- **Messages d'erreur explicites** : la ligne, la cause, et une piste de correction.
- **Outil en ligne de commande** pour compiler sans l'éditeur.
- **Plus de 2700 tests automatiques** qui protègent le projet à chaque modification.

Exemple de programme (`examples/hello.bas`) :

```
10 REM Mon premier programme compile
20 PRINT "HELLO CPC !"
30 PRINT "CE PROGRAMME A ETE COMPILE PAR MON OUTIL"
40 PRINT
50 PRINT "APPUYEZ SUR UNE TOUCHE...";
60 END
```

Les lettres accentuées s'écrivent normalement : l'éditeur montre ce que le CPC choisi (français ou anglais, F7) affichera.

## L'essayer depuis le code source

Prérequis : le SDK .NET 10 et Git. Testé avec l'émulateur WinAPE sous Windows.

```
git clone https://github.com/CPC-LOCO/cpc-basic-ide.git
cd cpc-basic-ide
dotnet test
dotnet run --project src/CpcIde
```

Pour compiler sans l'éditeur :

```
dotnet run --project src/CpcBasic.Cli -- examples/hello.bas
```

Insérez ensuite le `.dsk` créé dans l'émulateur, puis tapez `RUN"HELLO"`.

## Objectifs

- Éditeur coloré, avec copier/coller, pour Windows (obligatoire), Linux et macOS (souhaitables)
- BASIC évolué avec de nombreuses commandes ajoutées : CIRCLE, STAR, PAINT, sprites, collisions, défilement, effets sonores, SELECT CASE...
- Compilateur binaire : `.dsk`, cassette, cartouche GX4000
- Choix de la machine cible : CPC 464, 664, 6128, 464+, 6128+, GX4000, et de la disposition du clavier
- Le binaire ne contient que les commandes réellement utilisées
- Bible explicative en français, avec des exemples qui sont compilés automatiquement
- Interface en français, anglais et espagnol
- Architecture ouverte, pour s'unir plus tard à un projet de création de nouvelles commandes en Z80

## Organisation du dépôt

| Dossier | Contenu |
|---|---|
| `src` | Code : cœur du compilateur, outil en ligne de commande, éditeur |
| `tests` | Tests automatiques |
| `examples` | Programmes BASIC d'exemple |
| `docs` | Cahier des charges, architecture, journal des décisions |
| `prototypes` | Prototype de la phase J0 |

Pour comprendre le projet :

- [`docs/CAHIER-DES-CHARGES.md`](docs/CAHIER-DES-CHARGES.md) : ce que le projet doit faire
- [`docs/ARCHITECTURE.md`](docs/ARCHITECTURE.md) : comment il est construit
- [`docs/JOURNAL-DECISIONS.md`](docs/JOURNAL-DECISIONS.md) : les décisions prises et pourquoi

## Participer

Le projet est porté par une seule personne, avec l'aide d'une IA. Les retours sont les bienvenus : tests sur émulateurs et sur machines réelles, conseils sur le Z80 et le firmware CPC, relectures. Ouvrez une discussion ou un ticket dans l'onglet **Issues** du dépôt.

Pour l'instant, le code n'accepte pas de contributions directes (voir le journal des décisions, entrée D007).

## Licence

Le code de l'éditeur et du compilateur est publié sous licence **GNU GPL v3**. Voir le fichier [`LICENSE`](LICENSE). Les routines Z80 que le compilateur copie dans vos programmes sont sous GPL v3 avec une **exception de liaison**, en vigueur depuis la version 0.4.0 : **les jeux créés avec l'outil appartiennent à leur auteur**, qui peut les diffuser ou les vendre sous la licence de son choix (voir [`docs/RUNTIME-EXCEPTION.md`](docs/RUNTIME-EXCEPTION.md) ; texte en attente de relecture).

---

## In English

An editor and compiler for an enhanced BASIC dialect derived from Locomotive BASIC, aimed at making Amstrad CPC games: `.dsk` disk images, `.cdt` tape files and GX4000 `.cpr` cartridges. Designed for beginners, with a documented command reference.

**Status:** test version 0.12.0. Almost all of Locomotive BASIC is compiled to machine code (the inventory is complete), plus extra commands (CIRCLE, ELLIPSE, ISIN, ICOS, BOX, PAINT, DEBUG, STAR, TYPO...), user command libraries written in Z80 assembly (Shift+F4) and a standalone Z80 assembler (Assembleur menu). Compiled programs run on the 464, 664 and 6128, from disk or tape, and on the GX4000 console as cartridges (Ctrl+F5, our own small system, no Amstrad ROM). Sprites: DEFSPR, SPRITE and COLLIDE (16 sprites, up to 16 × 16 pixels). Sound effects: VROOM, BOOM, SHOT, FALL, WAVE. Cartridges can hold several programs and data files (RUN "name", LOAD). The documentation is currently in French. Feedback from the CPC community is very welcome through the repository's Issues tab. Licensed under GPL v3; the games you create belong to you (runtime library exception, see `docs/RUNTIME-EXCEPTION.md`). New in 0.12.0: `PACK` and `UNPACK` (compressed screen images, shown at once, also on cartridge), a **sound effect editor** (Outils menu: SOUND, ENV, ENT, played at once on the PC), and a faster Christmas colouring program. In 0.11.0: **the bible**, a French manual of every command (`docs/bible`, and Shift+F1 on a word in the editor), a line-by-line error corrector (Ctrl+E), `BLOC`, `TYPO` working like `PRINT`, `INPUT TYPO` and `ACCEPT TYPO` (small characters, also on cartridge), and `noel.bas` turned into a Christmas colouring program. In 0.10.0: 32-bit long integers (`LONG`), `SCROLL`, `OPTION EXPLICIT` and `DECLARE`, clearer error messages (often with a corrected « EXEMPLE : »), and the `noel.bas` Christmas card example. In 0.9.0: byte arrays, `PAUSE`, `CLIC`, `ACCEPT` (restricted input), silent tape loading (`RUN "!NAME"`), and in the editor New (Ctrl+N), drag and drop, character and colour charts, character and sprite editors (Outils menu).
