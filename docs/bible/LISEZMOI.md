# La bible de CPC BASIC IDE

La référence du langage : une page par commande ou par famille de commandes, toutes sur le même modèle (rôle, écriture, valeurs, ce qu'il faut savoir, un exemple complet qui se compile tel quel, ce qu'on doit voir, la cartouche GX4000, les erreurs possibles, les commandes voisines). ★ : ajout du projet (absent du Locomotive BASIC).

Les exemples (blocs ```basic) sont vérifiés par les tests (`tests\CpcBasic.Tests\BibleTests.cs`) : chacun doit se compiler sans erreur. Écrite en Markdown, en français (D006, D257).

## 1. Déroulement du programme

- [GOTO](GOTO.md)
- [GOSUB, RETURN](GOSUB.md)
- [ON … GOTO, ON … GOSUB](ON.md)
- [IF … THEN … ELSE, END IF](IF.md)
- [SELECT CASE ★](SELECT.md)
- [FOR … TO … STEP … NEXT](FOR.md)
- [WHILE … WEND](WHILE.md)
- [REPEAT … UNTIL ★](REPEAT.md)
- [DO … LOOP ★](DO.md)
- [EXIT, CONTINUE ★](EXIT.md)
- [END, STOP](END.md)
- [ON ERROR GOTO, RESUME, ERROR, ERR, ERL, DERR](ONERROR.md)
- [ON BREAK](ONBREAK.md)
- [TRON, TROFF](TRON.md)
- [DEBUG ★](DEBUG.md)
- [CALL](CALL.md)
- [RUN](RUN.md)
- [REM, '](REM.md)

## 2. Variables, données et mémoire

- [Les variables](VARIABLES.md)
- [LET](LET.md)
- [DIM](DIM.md)
- [ERASE](ERASE.md)
- [BYTE ★](BYTE.md)
- [LONG ★](LONG.md)
- [DECLARE, OPTION EXPLICIT ★](DECLARE.md)
- [DEFINT, DEFREAL, DEFSTR](DEFINT.md)
- [DEF FN, FN](DEFFN.md)
- [DATA, READ, RESTORE](DATA.md)
- [PEEK, POKE](PEEK.md)
- [INP, OUT, WAIT](INP.md)
- [MEMORY, HIMEM, FRE, CLEAR](MEMORY.md)

## 3. Texte et fenêtres

- [PRINT, ?](PRINT.md)
- [PRINT USING](PRINTUSING.md)
- [WRITE](WRITE.md)
- [LOCATE, CLS](LOCATE.md)
- [MODE](MODE.md)
- [PEN, PAPER](PEN.md)
- [INK, BORDER, SPEED INK](INK.md)
- [WINDOW, WINDOW SWAP](WINDOW.md)
- [POS, VPOS](POS.md)
- [TAB, SPC, ZONE](TAB.md)
- [TAG, TAGOFF](TAG.md)
- [SYMBOL, SYMBOL AFTER](SYMBOL.md)
- [CURSOR](CURSOR.md)
- [COPYCHR$](COPYCHR.md)
- [PRINT #8, WIDTH](PRINT8.md)
- [TYPO ★](TYPO.md)
- [BLOC ★](BLOC.md)
- [DEFTYPO ★](DEFTYPO.md)

## 4. Dessin

- [PLOT, PLOTR](PLOT.md)
- [DRAW, DRAWR](DRAW.md)
- [MOVE, MOVER](MOVE.md)
- [ORIGIN](ORIGIN.md)
- [XPOS, YPOS](XPOS.md)
- [TEST, TESTR](TEST.md)
- [CLG](CLG.md)
- [GRAPHICS PEN, GRAPHICS PAPER](GRAPHICS.md)
- [MASK](MASK.md)
- [FILL](FILL.md)
- [FRAME](FRAME.md)
- [BOX ★](BOX.md)
- [CIRCLE ★](CIRCLE.md)
- [ELLIPSE ★](ELLIPSE.md)
- [PAINT ★](PAINT.md)
- [STAR ★](STAR.md)
- [SCROLL ★](SCROLL.md)
- [DEFSPR ★](DEFSPR.md)
- [SPRITE ★](SPRITE.md)
- [COLLIDE ★](COLLIDE.md)

## 5. Son

- [SOUND, SQ](SOUND.md)
- [ENV](ENV.md)
- [ENT](ENT.md)
- [RELEASE](RELEASE.md)
- [ON SQ GOSUB](ONSQ.md)
- [VROOM ★](VROOM.md)
- [BOOM ★](BOOM.md)
- [SHOT ★](SHOT.md)
- [FALL ★](FALL.md)
- [WAVE ★](WAVE.md)

## 6. Clavier, manettes et saisie

- [INKEY, CLEAR INPUT](INKEY.md)
- [INKEY$](INKEYS.md)
- [JOY](JOY.md)
- [INPUT](INPUT.md)
- [LINE INPUT](LINEINPUT.md)
- [ACCEPT ★](ACCEPT.md)
- [INPUT TYPO, ACCEPT TYPO ★](INPUTTYPO.md)
- [CLIC ★](CLIC.md)
- [KEY, KEY DEF, SPEED KEY](KEY.md)

## 7. Disquette et cassette

- [OPENOUT, PRINT #9, WRITE #9, CLOSEOUT](OPENOUT.md)
- [OPENIN, INPUT #9, LINE INPUT #9, EOF, CLOSEIN](OPENIN.md)
- [SAVE](SAVE.md)
- [LOAD](LOAD.md)
- [PACK, UNPACK ★](PACK.md)
- [CAT](CAT.md)
- [SPEED WRITE](SPEEDWRITE.md)
- [Les commandes AMSDOS : |DISC, |TAPE, |A, |B, |DIR, |ERA, |REN, |USER, |DRIVE](AMSDOS.md)

## 8. Textes

- [Les textes (chaînes de caractères)](TEXTES.md)
- [LEN](LEN.md)
- [LEFT$, RIGHT$](LEFT.md)
- [MID$](MID.md)
- [CHR$, ASC](CHR.md)
- [STR$, VAL](STR.md)
- [DEC$](DEC.md)
- [HEX$, BIN$](HEX.md)
- [STRING$, SPACE$](STRING.md)
- [UPPER$, LOWER$](UPPER.md)
- [INSTR](INSTR.md)

## 9. Nombres et calculs

- [Les calculs : + - * / \ ^ MOD](CALCULS.md)
- [AND, OR, XOR, NOT](LOGIQUE.md)
- [ABS, SGN](ABS.md)
- [INT, FIX, CINT, CREAL, ROUND](INT.md)
- [MIN, MAX](MIN.md)
- [SQR, EXP, LOG, LOG10, PI](SQR.md)
- [SIN, COS, TAN, ATN, DEG, RAD](SIN.md)
- [RND, RANDOMIZE](RND.md)
- [UNT](UNT.md)
- [ISIN, ICOS ★](ISIN.md)
- [HIBYTE, LOBYTE ★](HIBYTE.md)
- [CLAMP ★](CLAMP.md)
- [RANDOM ★](RANDOM.md)

## 10. Temps et interruptions

- [TIME](TIME.md)
- [AFTER, EVERY](AFTER.md)
- [REMAIN](REMAIN.md)
- [DI, EI](DI.md)
- [PAUSE ★](PAUSE.md)

## Licence

La bible est publiée sous la licence **Creative Commons Attribution - Partage dans les mêmes conditions 4.0 International (CC BY-SA 4.0)** : https://creativecommons.org/licenses/by-sa/4.0/deed.fr

Vous pouvez la copier, la partager, la traduire et l'adapter, même dans un livre ou un site, à condition de citer l'auteur (RetroPoke, projet CPC BASIC IDE : https://github.com/CPC-LOCO/cpc-basic-ide) et de publier vos versions modifiées sous la même licence.

**Les exemples de programmes** (les blocs de code des pages) sont libres d'usage, sans aucune condition : recopiez-les et modifiez-les dans vos propres programmes et vos jeux, comme vous le voulez, sans avoir à citer qui que ce soit.

