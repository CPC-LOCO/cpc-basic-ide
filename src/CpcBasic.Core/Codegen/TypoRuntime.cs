// Copyright (C) 2026 RetroPoke
// Ce module fait partie de CPC BASIC IDE.
// Il est publié sous la licence publique générale GNU, version 3, avec l'exception
// de liaison pour la bibliothèque d'exécution décrite dans docs/RUNTIME-EXCEPTION.md.
// Voir aussi le fichier LICENSE.

using CpcBasic.Core.Assembly;

namespace CpcBasic.Core.Codegen;

/// <summary>
/// Petits caractères TYPO (D170 à D173 dans la bibliothèque TEXTE ; commandes du langage depuis D254), d'après la fonte
/// et les RSX TYPO / DEFTYPO de l'utilisateur (RetroPoke, 2020) :
/// <list type="bullet">
/// <item>TYPO texte [, x] [, y] [;] : deux petits caractères de 4 x 8 points forment un caractère de 8 x 8, écrit
/// directement dans l'écran (D172), couleurs de GRAPHICS PEN et GRAPHICS PAPER.</item>
/// <item>Sans BLOC : au curseur graphique ou en x, y (unités de MOVE), le curseur graphique avance ; comme avant.</item>
/// <item>BLOC x, y, largeur, hauteur [, papier] (D254, idée et forme de l'utilisateur) : une zone de l'écran, en points
/// du MODE, coin en haut à gauche (comme BOX), arrondie aux caractères de 8 x 8 et coupée aux bords de l'écran, effacée
/// au papier donné (sinon GRAPHICS PAPER). Ensuite TYPO écrit dans le bloc, comme PRINT dans une fenêtre : x, y comptés
/// depuis le coin du bloc en points du MODE ; à la ligne quand la ligne est pleine ; le bloc remonte d'un rang quand il
/// est plein ; à la ligne après chaque TYPO, sauf avec « ; » à la fin. Le papier du bloc sert de fond aux caractères.</item>
/// <item>DEFTYPO "x", l1, l2, l3 (D171) : redessine un petit caractère.</item>
/// </list>
/// Firmware utilisé (aussi dans le système de la cartouche GX4000) : GRA ASK CURSOR, GRA MOVE ABSOLUTE, GRA GET ORIGIN,
/// SCR GET MODE, GRA GET PEN / PAPER, SCR INK ENCODE, SCR DOT POSITION ; KL U ROM DISABLE pour relire l'écran (défilement).
/// Le firmware est toujours appelé par CALL (jamais JP), comme dans le simulateur des tests.
/// </summary>
public static class TypoRuntime
{
    public const string TypoLabel = "rt_ty_TYPO";
    public const string DefTypoLabel = "rt_ty_DEFTYPO";
    public const string BlocLabel = "rt_ty_BLOC";
    public const string TextLabel = "rt_ty_PTEXT";          // fiche du texte (TYPO, DEFTYPO)
    public const string XLabel = "rt_ty_PX", YLabel = "rt_ty_PY", SemicolonLabel = "rt_ty_PSEMI";
    public const string Line1Label = "rt_ty_PL1", Line2Label = "rt_ty_PL2", Line3Label = "rt_ty_PL3";
    public const string BlocXLabel = "rt_ty_PBX", BlocYLabel = "rt_ty_PBY", BlocWidthLabel = "rt_ty_PBW";
    public const string BlocHeightLabel = "rt_ty_PBH", BlocPaperLabel = "rt_ty_PBPAP";

    const string Source = """
                ; ---------- TYPO texte [, x] [, y] [;] ----------
        TYPO:   CALL SETUP              ; MODE, couleurs
                LD A,(BON)
                OR A
                JP NZ,TBLOC
                LD HL,(PX)              ; sans bloc (D173) : X et Y sautées (négatives) : au curseur graphique
                LD DE,(PY)
                LD A,H
                AND D
                RLCA
                JR C,PLACE
                XOR A
                LD (PEND),A             ; nouvelle place : la lettre qui attendait reste seule
                CALL &BBC6              ; GRA ASK CURSOR : DE = x, HL = y
                LD BC,(PX)
                BIT 7,B
                JR NZ,GARDEX
                LD D,B
                LD E,C
        GARDEX: LD BC,(PY)
                BIT 7,B
                JR NZ,GARDEY
                LD H,B
                LD L,C
        GARDEY: CALL &BBC0              ; GRA MOVE ABSOLUTE
        PLACE:  CALL &BBC6              ; GRA ASK CURSOR
                LD (CURX),DE
                LD (CURY),HL
                CALL &BBCC              ; GRA GET ORIGIN : DE = x, HL = y
                LD (ORIGX),DE
                LD (ORIGY),HL
                CALL ROWSET
                CALL WRITE
                LD A,(PSEMI)            ; « ; » : comme dans un bloc, pas d'espace en trop (D255)
                OR A
                CALL NZ,KEEP
                LD DE,(CURX)            ; le curseur graphique après le texte
                LD HL,(CURY)
                CALL &BBC0                ; GRA MOVE ABSOLUTE
                RET

                ; --- dans le bloc (D254) : curseur à nous, en unités de MOVE, sans origine ---
        TBLOC:  LD HL,(PX)
                BIT 7,H
                JR NZ,TB1
                XOR A
                LD (PEND),A             ; nouvelle place : la lettre qui attendait reste seule
                CALL TIMESU             ; points du MODE -> unités de MOVE
                LD DE,(BLEFT)
                ADD HL,DE
                LD A,L
                AND &F8                 ; début d'un octet de l'écran
                LD L,A
                LD (BCURX),HL
        TB1:    LD HL,(PY)
                BIT 7,H
                JR NZ,TB2
                XOR A
                LD (PEND),A
                ADD HL,HL
                EX DE,HL
                LD HL,(BTOP)
                OR A
                SBC HL,DE
                LD (BCURY),HL
        TB2:    LD HL,(BCURX)
                LD (CURX),HL
                LD HL,(BCURY)
                LD (CURY),HL
                LD HL,0
                LD (ORIGX),HL
                LD (ORIGY),HL
                CALL ROWSET
                CALL WRITE
                LD A,(PSEMI)
                OR A
                JR NZ,TB3
                CALL NEWLINE            ; comme PRINT : à la ligne, sauf avec « ; » (le défilement attend le texte suivant)
                JR TB4
        TB3:    CALL KEEP
        TB4:    LD HL,(CURX)
                LD (BCURX),HL
                LD HL,(CURY)
                LD (BCURY),HL
                RET

                ; « ; » et un nombre impair : la dernière case (lettre + espace) sera réécrite avec la première lettre
                ; du TYPO suivant (pas d'espace en trop)
        KEEP:   LD A,(IMPAIR)
                OR A
                RET Z
                LD HL,(CURX)
                LD DE,(PAS)
                OR A
                SBC HL,DE
                LD (CURX),HL
                LD A,(PREM)
                LD (PEND),A
                LD A,(INV1)
                LD (PENDINV),A
                RET

                ; DE = 1er dessin, HL = 2e -> DE = B1, BC = B2 : copies, inversées selon INV1, INV2
        COPYINV:
                PUSH HL
                LD HL,B1
                LD A,(INV1)
                LD C,A
                CALL CP3
                POP DE
                LD HL,B2
                LD A,(INV2)
                LD C,A
                CALL CP3
                LD DE,B1
                LD BC,B2
                RET
        CP3:    LD B,3
        CP3L:   LD A,(DE)
                XOR C
                LD (HL),A
                INC DE
                INC HL
                DJNZ CP3L
                RET

                ; HL = fiche : texte écrit avec « ; », sa dernière lettre en couleurs inversées (D256)
        SAYINV: LD A,&FF
                LD (INVLAST),A
                CALL SAY
                XOR A
                LD (INVLAST),A
                RET

                ; --- pour INPUT TYPO (D255) : écrire un texte au curseur avec « ; » (HL = fiche), ou passer à la ligne ---
        SAY:    LD (PTEXT),HL
                LD A,1
        SAYA:   LD (PSEMI),A
                LD HL,&FFFF
                LD (PX),HL
                LD (PY),HL
                JP TYPO
        NL:     LD HL,EMPTY
                LD (PTEXT),HL
                XOR A
                JR SAYA
        EMPTY:  DB 0,0,0

                ; garder la place du curseur (SAVEPOS) et y revenir (RESTPOS) ; dans un bloc, en suivant les rangées
                ; remontées entre-temps
        SAVEPOS:
                LD A,(BON)
                OR A
                JR Z,SP1
                LD HL,(BCURX)
                LD DE,(BCURY)
                JR SP2
        SP1:    CALL &BBC6              ; GRA ASK CURSOR : DE = x, HL = y
                EX DE,HL
        SP2:    LD (SX),HL
                LD (SY),DE
                LD A,(PEND)
                LD (SPEND),A
                LD A,(PENDINV)          ; inversée ou non (D256 : sinon l'espace de la question restait inversé)
                LD (SPINV),A
                LD A,(NSCR)
                LD (SNSCR),A
                RET
        RESTPOS:
                LD A,(SPEND)
                LD (PEND),A
                LD A,(SPINV)
                LD (PENDINV),A
                LD A,(BON)
                OR A
                JR Z,RP1
                LD A,(SNSCR)
                LD B,A
                LD A,(NSCR)
                LD (SNSCR),A
                SUB B                   ; rangées remontées depuis
                LD HL,(SY)
                JR Z,RP3
                LD DE,16
        RP2:    ADD HL,DE
                DEC A
                JR NZ,RP2
                LD (SY),HL
                EX DE,HL
                LD HL,(BTOP)
                OR A
                SBC HL,DE
                JR NC,RP3               ; pas plus haut que le haut du bloc
                LD HL,(BTOP)
                LD (SY),HL
        RP3:    LD HL,(SX)
                LD (BCURX),HL
                LD HL,(SY)
                LD (BCURY),HL
                RET
        RP1:    LD DE,(SX)
                LD HL,(SY)
                CALL &BBC0              ; GRA MOVE ABSOLUTE
                RET

                ; --- le texte, deux lettres à la fois ---
        WRITE:  LD HL,(PTEXT)           ; fiche du texte : longueur, puis adresse des lettres
                LD A,(HL)
                LD (COMPTE),A
                INC HL
                LD E,(HL)
                INC HL
                LD D,(HL)
                LD (LETTRE),DE
                XOR A
                LD (IMPAIR),A
        PAIRE:  LD A,(PEND)             ; deux lettres à la fois, tant qu'il en reste
                LD B,A
                LD A,(COMPTE)
                OR B
                RET Z
                CALL GETCH
                LD (PREM),A
                LD A,(LASTINV)
                LD (INV1),A
                CALL GETCH
                LD C,A
                LD A,(LASTINV)
                LD (INV2),A
                LD A,(PREM)
                PUSH BC
                CALL ADRESSE
                EX DE,HL
                POP BC
                LD A,C
                CALL ADRESSE
                CALL COPYINV            ; DE, BC = les deux dessins (inversés pour la lettre proposée, D256)
                LD HL,LIGNES+1
                CALL UNIR
                CALL UNIR
                CALL UNIR
                LD A,(INV1)             ; lignes 1 et 8 : vides, ou pleines sous une lettre inversée
                AND &F0
                LD B,A
                LD A,(INV2)
                AND &0F
                OR B
                LD (LIGNES),A
                LD (LIGNES+7),A
                CALL PLACEB
                CALL DESSINE
                JR PAIRE

                ; A = lettre suivante : celle qui attendait (PEND), puis celles du texte ; à la fin, un espace (IMPAIR = 1)
        ; LASTINV = &FF si cette lettre est montrée en couleurs inversées (lettre proposée à la manette, D256)
        GETCH:  LD A,(PEND)
                OR A
                JR Z,GC1
                PUSH AF
                LD A,(PENDINV)
                LD (LASTINV),A
                XOR A
                LD (PEND),A
                POP AF
                RET
        GC1:    XOR A
                LD (LASTINV),A
                LD A,(COMPTE)
                OR A
                JR NZ,GC2
                LD A,1
                LD (IMPAIR),A
                LD A,32
                RET
        GC2:    DEC A
                LD (COMPTE),A
                JR NZ,GC3
                LD A,(INVLAST)          ; la dernière lettre du texte : inversée ?
                LD (LASTINV),A
        GC3:    PUSH HL
                LD HL,(LETTRE)
                LD A,(HL)
                INC HL
                LD (LETTRE),HL
                POP HL
                RET

                ; --- dans le bloc : à la ligne si le caractère ne tient plus, défilement sous la dernière ligne ---
        PLACEB: LD A,(BON)
                OR A
                RET Z
                LD HL,(CURX)
                LD DE,(PAS)
                ADD HL,DE
                EX DE,HL
                LD HL,(BRIGHT)
                OR A
                SBC HL,DE
                BIT 7,H
                CALL NZ,NEWLINE
                LD HL,(CURY)
                LD DE,(BBOT)
                OR A
                SBC HL,DE
                BIT 7,H
                RET Z
                CALL ROLL               ; plus bas que la dernière ligne : tout remonte d'un rang
                LD HL,(BBOT)
                LD (CURY),HL
                JP ROWSET

        NEWLINE:
                LD HL,(BLEFT)
                LD (CURX),HL
                LD HL,(CURY)
                LD DE,&FFF0
                ADD HL,DE
                LD (CURY),HL
                ; (suite dans ROWSET)

                ; --- ligne de l'écran du haut du caractère (0 en bas, 199 en haut) ; hors de l'écran : rien n'est écrit ---
        ROWSET: LD HL,(ORIGY)
                LD BC,(CURY)
                ADD HL,BC
                SRA H
                RR L
                LD A,1
                BIT 7,H
                JR NZ,HAUTEUR
                LD A,H
                OR A
                LD A,1
                JR NZ,HAUTEUR
                LD A,L
                CP 200
                LD A,1
                JR NC,HAUTEUR
                LD A,L
                CP 7
                LD A,1
                JR C,HAUTEUR
                XOR A
        HAUTEUR:
                LD (HORS),A
                LD (BASEY),HL
                XOR A
                LD (VALIDE),A           ; adresse du premier caractère pas encore calculée
                RET

                ; --- MODE : routine, largeur d'un caractère, dernier point, décalage ---
        MODESET:
                CALL &BC11              ; SCR GET MODE
                CP 1
                JR C,MS0
                JR Z,MS1
                LD HL,DES2              ; MODE 2 : 1 octet par ligne
                LD DE,8
                LD BC,632
                XOR A
                JR MSOK
        MS1:    LD HL,DES1
                LD DE,16
                LD BC,312
                LD A,1
                JR MSOK
        MS0:    LD HL,DES0
                LD DE,32
                LD BC,152
                LD A,2
        MSOK:   LD (DESMODE+1),HL
                LD (PAS),DE
                LD (LIMX),BC
                LD (DECAL),A
                RET

                ; --- MODE et couleurs écrites dans le code ---
        SETUP:  CALL MODESET
                CALL &BBE1              ; GRA GET PEN
                CALL &BC2C              ; SCR INK ENCODE
                LD B,A
                CALL PAPIER
                LD C,A                  ; C = fond
                LD (FOND),A
                XOR B                   ; A = stylo XOR fond
                LD (C0A+1),A
                LD (C1A+1),A
                LD (C1B+1),A
                LD (C2A+1),A
                LD A,C
                LD (C0X+1),A
                LD (C1X+1),A
                LD (C1Y+1),A
                LD (C2X+1),A
                XOR A
                LD (LIGNES),A           ; lignes 1 et 8 vides
                LD (LIGNES+7),A
                RET

                ; A = le fond codé : le papier du bloc s'il en a un, sinon GRAPHICS PAPER
        PAPIER: LD A,(BON)
                OR A
                JR Z,PAP1
                LD A,(BPAPI)
                CP &FF
                JR NZ,PAP2
        PAP1:   CALL &BBE7              ; GRA GET PAPER
        PAP2:   CALL &BC2C              ; SCR INK ENCODE
                RET

                ; HL x 1, 2 ou 4 (points du MODE -> unités de MOVE)
        TIMESU: LD A,(DECAL)
                OR A
                RET Z
        TU1:    ADD HL,HL
                DEC A
                JR NZ,TU1
                RET

                ; ---------- BLOC x, y, largeur, hauteur [, papier] (D254) ----------
        BLOC:   XOR A
                LD (BON),A
                LD (PEND),A
                CALL MODESET
                LD HL,(PBX)
                BIT 7,H
                JR Z,BL1
                LD HL,0
        BL1:    CALL TIMESU
                LD A,L
                AND &F8
                LD L,A
                LD (BLEFT),HL
                EX DE,HL                ; colonnes qui restent jusqu'au bord droit : (640 - gauche) / largeur d'un caractère
                LD HL,640
                OR A
                SBC HL,DE
                RET C
                RET Z
                LD A,(DECAL)
                ADD A,3
        BL2:    SRL H
                RR L
                DEC A
                JR NZ,BL2
                PUSH HL
                LD HL,(PBW)
                CALL EIGHTH
                POP DE
                CALL MINHL
                LD A,H
                OR L
                RET Z
                LD A,L
                LD (BCOLS),A
                LD HL,(PBY)             ; rangées qui restent jusqu'au bas : (200 - y) / 8
                BIT 7,H
                JR Z,BL3
                LD HL,0
        BL3:    EX DE,HL
                LD HL,200
                OR A
                SBC HL,DE
                RET C
                RET Z
                PUSH DE
                SRL H
                RR L
                SRL H
                RR L
                SRL H
                RR L
                PUSH HL
                LD HL,(PBH)
                CALL EIGHTH
                POP DE
                CALL MINHL
                POP DE                  ; DE = y
                LD A,H
                OR L
                RET Z
                LD A,L
                LD (BROWS),A
                LD HL,199               ; haut du bloc en unités de MOVE : 2 x (199 - y)
                OR A
                SBC HL,DE
                ADD HL,HL
                LD (BTOP),HL
                LD (BCURY),HL
                LD A,(BROWS)            ; dernière ligne : haut - 16 x (rangées - 1)
                DEC A
                LD L,A
                LD H,0
                ADD HL,HL
                ADD HL,HL
                ADD HL,HL
                ADD HL,HL
                EX DE,HL
                LD HL,(BTOP)
                OR A
                SBC HL,DE
                LD (BBOT),HL
                LD A,(BCOLS)            ; bord droit et nombre d'octets d'une ligne du bloc
                LD B,A
                LD HL,0
                LD DE,(PAS)
        BL4:    ADD HL,DE
                DJNZ BL4
                PUSH HL
                SRL H
                RR L
                SRL H
                RR L
                SRL H
                RR L
                LD A,L
                LD (NB),A
                POP HL
                LD DE,(BLEFT)
                ADD HL,DE
                LD (BRIGHT),HL
                LD HL,(BLEFT)
                LD (BCURX),HL
                LD HL,(PBPAP)           ; papier sauté (négatif) : celui de GRAPHICS PAPER
                LD A,L
                BIT 7,H
                JR Z,BL5
                LD A,&FF
        BL5:    LD (BPAPI),A
                LD A,1
                LD (BON),A
                CALL PAPIER
                LD (FOND),A
                CALL TOPADR
                LD A,(BROWS)
                ADD A,A
                ADD A,A
                ADD A,A
                LD B,A
                JP FILLN                ; le bloc est effacé

                ; HL = valeur / 8 (négative : 0)
        EIGHTH: BIT 7,H
                JR Z,EI1
                LD HL,0
        EI1:    SRL H
                RR L
                SRL H
                RR L
                SRL H
                RR L
                RET

                ; HL = le plus petit de HL et DE
        MINHL:  PUSH HL
                OR A
                SBC HL,DE
                POP HL
                RET C
                EX DE,HL
                RET

                ; HL = adresse de l'octet en haut à gauche du bloc
        TOPADR: LD HL,(BLEFT)
                LD A,(DECAL)
                OR A
                JR Z,TA2
        TA1:    SRL H
                RR L
                DEC A
                JR NZ,TA1
        TA2:    EX DE,HL
                LD HL,(BTOP)
                SRL H
                RR L
                CALL &BC1D                ; SCR DOT POSITION
                RET

                ; B lignes de NB octets au fond, à partir de HL
        FILLN:  PUSH BC
                PUSH HL
                LD A,(NB)
                LD B,A
                LD A,(FOND)
                LD C,A
        FL1:    LD (HL),C
                CALL DROITE
                DJNZ FL1
                POP HL
                CALL DESCEND
                POP BC
                DJNZ FILLN
                RET

                ; le bloc remonte d'un rang (8 lignes) ; la dernière rangée est effacée
        ROLL:   LD A,(NSCR)             ; une rangée de plus remontée (pour RESTPOS)
                INC A
                LD (NSCR),A
                CALL &B903              ; KL U ROM DISABLE : lire l'écran, pas la ROM du BASIC
                PUSH AF
                CALL TOPADR
                LD A,(BROWS)
                DEC A
                JR Z,RL3
                ADD A,A
                ADD A,A
                ADD A,A
                LD B,A
        RL1:    PUSH BC
                PUSH HL
                CALL PLUS80             ; DE = même ligne, rang suivant
                LD A,(NB)
                LD B,A
        RL2:    LD A,(DE)
                LD (HL),A
                CALL DROITE
                EX DE,HL
                CALL DROITE
                EX DE,HL
                DJNZ RL2
                POP HL
                CALL DESCEND
                POP BC
                DJNZ RL1
        RL3:    LD B,8
                CALL FILLN
                POP AF
                JP &B90C                ; KL ROM RESTORE

                ; DE = HL + 80 (8 lignes plus bas), dans le même bloc de 2 Ko
        PLUS80: LD A,L
                ADD A,80
                LD E,A
                LD A,H
                ADC A,0
                XOR H
                AND 7
                XOR H
                LD D,A
                RET

                ; un octet de chaque dessin donne deux lignes : DE = 1er, BC = 2e, HL = ligne
        UNIR:   LD A,(BC)
                RRCA
                RRCA
                RRCA
                RRCA
                AND &0F
                LD (HL),A
                LD A,(DE)
                AND &F0
                OR (HL)
                LD (HL),A
                INC HL
                LD A,(BC)
                AND &0F
                LD (HL),A
                LD A,(DE)
                RLCA
                RLCA
                RLCA
                RLCA
                AND &F0
                OR (HL)
                LD (HL),A
                INC HL
                INC DE
                INC BC
                RET

                ; écrit LIGNES au curseur (CURX), puis avance CURX d'un caractère
        DESSINE:
                LD A,(HORS)
                OR A
                JR NZ,AVANCE
                LD HL,(CURX)
                LD DE,(ORIGX)
                ADD HL,DE
                LD A,(DECAL)
                OR A
                JR Z,DXOK
        DXBCL:  SRA H
                RR L
                DEC A
                JR NZ,DXBCL
        DXOK:   BIT 7,H                 ; à gauche de l'écran : rien
                JR NZ,AVANCE
                EX DE,HL                ; DE = point de l'écran
                LD HL,(LIMX)
                OR A
                SBC HL,DE
                JR C,AVANCE             ; à droite de l'écran : rien
                LD A,(VALIDE)
                OR A
                JR NZ,DESMODE
                LD HL,(BASEY)           ; premier caractère de la ligne : son adresse par le firmware, ensuite on avance
                CALL &BC1D              ; SCR DOT POSITION : HL = octet de l'écran
                LD (ADR),HL
                LD A,1
                LD (VALIDE),A
        DESMODE:
                CALL DES1               ; DES0, DES1 ou DES2, choisie selon le MODE
        AVANCE: LD HL,(CURX)
                LD DE,(PAS)
                ADD HL,DE
                LD (CURX),HL
                RET

                ; octet suivant sur la même ligne (HL), dans le même bloc de 2 Ko
        DROITE: INC L
                RET NZ
                INC H
                LD A,H
                AND 7
                RET NZ
                LD A,H
                SUB 8
                LD H,A
                RET

                ; ligne suivante (HL) : +&800 ; après la 8e ligne d'un rang, retour en haut du bloc et +80, dans les 2 Ko
        DESCEND:
                LD A,H
                ADD A,8
                LD H,A
                RET NC
                LD A,L
                ADD A,80
                LD L,A
                LD A,H
                ADC A,&C0
                LD H,A
                CP &C8
                RET NZ
                LD H,&C0
                RET

                ; MODE 2 : 1 octet par ligne = les 8 points
        DES2:   LD HL,(ADR)
                LD DE,LIGNES
                LD B,8
        L2:     LD A,(DE)
                INC DE
        C2A:    AND 0                   ; stylo XOR fond (écrit au départ)
        C2X:    XOR 0                   ; fond
                LD (HL),A
                CALL DESCEND
                DJNZ L2
                LD HL,(ADR)
                CALL DROITE
                LD (ADR),HL
                RET

                ; MODE 1 : 2 octets par ligne, 4 points chacun
        DES1:   LD HL,(ADR)
                LD DE,LIGNES
                LD B,8
        L1:     PUSH HL
                LD A,(DE)
                INC DE
                LD C,A
                RRCA
                RRCA
                RRCA
                RRCA
                XOR C
                AND &0F
                XOR C
        C1A:    AND 0
        C1X:    XOR 0
                LD (HL),A
                CALL DROITE
                LD A,C
                RRCA
                RRCA
                RRCA
                RRCA
                XOR C
                AND &F0
                XOR C
        C1B:    AND 0
        C1Y:    XOR 0
                LD (HL),A
                POP HL
                CALL DESCEND
                DJNZ L1
                LD HL,(ADR)
                CALL DROITE
                CALL DROITE
                LD (ADR),HL
                RET

                ; MODE 0 : 4 octets par ligne, 2 points chacun : gauche = &AA, droite = &55
        DES0:   LD HL,(ADR)
                LD DE,LIGNES
                LD B,8
        L0:     PUSH HL
                PUSH BC
                LD A,(DE)
                INC DE
                LD C,A
                LD B,4
        L0B:    XOR A
                RLC C
                JR NC,G0
                LD A,&AA
        G0:     RLC C
                JR NC,D0
                OR &55
        D0:
        C0A:    AND 0
        C0X:    XOR 0
                LD (HL),A
                CALL DROITE
                DJNZ L0B
                POP BC
                POP HL
                CALL DESCEND
                DJNZ L0
                LD HL,(ADR)
                LD B,4
        A0:     CALL DROITE
                DJNZ A0
                LD (ADR),HL
                RET

                ; ---------- DEFTYPO "x", l1, l2, l3 (D171) ----------
        DEFTYPO:
                LD HL,(PTEXT)
                LD A,(HL)
                OR A
                RET Z                   ; texte vide : rien
                INC HL
                LD E,(HL)
                INC HL
                LD D,(HL)
                LD A,(DE)               ; le premier caractère
                LD C,A
                SUB 32
                CP 93
                RET NC                  ; pas dans la fonte : rien
                LD A,C
                CALL ADRESSE
                LD A,(PL1)
                LD (HL),A
                INC HL
                LD A,(PL2)
                LD (HL),A
                INC HL
                LD A,(PL3)
                LD (HL),A
                RET

                ; A = code d'un caractère -> HL = ses 3 octets dans FONTE (inconnu : l'espace) ; DE gardé
        ADRESSE:
                SUB 32
                CP 93
                JR C,CONNU
                XOR A
        CONNU:  LD C,A
                LD B,0
                LD H,B
                LD L,C
                ADD HL,HL
                ADD HL,BC
                LD BC,FONTE
                ADD HL,BC
                RET

        PTEXT:  DS 2
        PX:     DS 2
        PY:     DS 2
        PSEMI:  DS 1
        PL1:    DS 1
        PL2:    DS 1
        PL3:    DS 1
        PBX:    DS 2
        PBY:    DS 2
        PBW:    DS 2
        PBH:    DS 2
        PBPAP:  DS 2
        CURX:   DS 2
        CURY:   DS 2
        ORIGX:  DS 2
        ORIGY:  DS 2
        BASEY:  DS 2
        PAS:    DS 2
        LIMX:   DS 2
        DECAL:  DS 1
        HORS:   DS 1
        VALIDE: DS 1
        ADR:    DS 2
        LETTRE: DS 2
        COMPTE: DS 1
        LIGNES: DS 8
        FOND:   DS 1
        BON:    DB 0                    ; 1 : un bloc est défini
        PEND:   DB 0                    ; lettre qui attend le TYPO suivant (0 : aucune)
        PENDINV: DB 0                   ; elle est inversée (&FF) ou non (D256)
        INVLAST: DB 0                   ; &FF : la dernière lettre du texte est inversée
        LASTINV: DS 1
        INV1:   DS 1
        INV2:   DS 1
        B1:     DS 3
        B2:     DS 3
        NSCR:   DB 0                    ; rangées remontées (compteur qui tourne)
        SNSCR:  DS 1
        SPEND:  DS 1
        SPINV:  DS 1
        SX:     DS 2
        SY:     DS 2
        PREM:   DS 1
        IMPAIR: DS 1
        BLEFT:  DS 2
        BRIGHT: DS 2
        BTOP:   DS 2
        BBOT:   DS 2
        BCOLS:  DS 1
        BROWS:  DS 1
        NB:     DS 1
        BPAPI:  DS 1
        BCURX:  DS 2
        BCURY:  DS 2

                ; les 93 petits caractères (codes 32 à 124), 3 octets chacun : fonte de RetroPoke (RSX TYPO, 2020)
        FONTE:
        """;

    /// <summary>Les octets de la fonte (TYPO_FONTE, D170), lignes « DB » du fichier d'origine.</summary>
    const string Font = """
        DB &00,&00,&00      ; &20 espace
        DB &66,&66,&06      ; &21 !
        DB &AA,&00,&00      ; &22 guillemet
        DB &AF,&A5,&F5      ; &23 #
        DB &23,&67,&36      ; &24 $
        DB &09,&36,&C9      ; &25 %
        DB &69,&6B,&A5      ; &26 &
        DB &66,&C0,&00      ; &27 '
        DB &24,&44,&42      ; &28 (
        DB &42,&22,&24      ; &29 )
        DB &0A,&E4,&EA      ; &2A *
        DB &04,&4E,&44      ; &2B +
        DB &00,&06,&6C      ; &2C ,
        DB &00,&E0,&00      ; &2D -
        DB &00,&06,&60      ; &2E .
        DB &22,&44,&88      ; &2F /
        DB &EA,&AE,&EE      ; &30 0
        DB &4C,&44,&EE      ; &31 1
        DB &E2,&E8,&EE      ; &32 2
        DB &E2,&62,&EE      ; &33 3
        DB &88,&AE,&E2      ; &34 4
        DB &E8,&E2,&EE      ; &35 5
        DB &E8,&EA,&EE      ; &36 6
        DB &E2,&64,&CC      ; &37 7
        DB &EA,&EA,&EE      ; &38 8
        DB &EA,&E2,&EE      ; &39 9
        DB &CC,&0C,&C0      ; &3A :
        DB &66,&06,&6C      ; &3B ;
        DB &24,&84,&20      ; &3C <
        DB &00,&60,&60      ; &3D =
        DB &84,&24,&80      ; &3E >
        DB &EA,&64,&04      ; &3F ?
        DB &40,&6A,&A6      ; &40 à
        DB &EE,&EA,&EA      ; &41 A
        DB &CE,&AC,&AE      ; &42 B
        DB &EE,&E8,&8E      ; &43 C
        DB &CE,&EA,&AC      ; &44 D
        DB &EE,&8C,&8E      ; &45 E
        DB &EE,&8C,&88      ; &46 F
        DB &EE,&8B,&AE      ; &47 G
        DB &AA,&EE,&AA      ; &48 H
        DB &EE,&E4,&4E      ; &49 I
        DB &EE,&2A,&E4      ; &4A J
        DB &8A,&EC,&EA      ; &4B K
        DB &88,&8A,&EE      ; &4C L
        DB &AE,&EE,&AA      ; &4D M
        DB &EE,&EA,&AA      ; &4E N
        DB &EE,&EA,&AE      ; &4F O
        DB &EE,&EA,&E8      ; &50 P
        DB &EE,&EA,&BF      ; &51 Q
        DB &EE,&AC,&EA      ; &52 R
        DB &EE,&8E,&2E      ; &53 S
        DB &EE,&E4,&44      ; &54 T
        DB &AA,&AE,&EE      ; &55 U
        DB &AA,&EE,&44      ; &56 V
        DB &AA,&EE,&EA      ; &57 W
        DB &AE,&44,&EA      ; &58 X
        DB &AA,&EE,&2E      ; &59 Y
        DB &EE,&24,&8E      ; &5A Z
        DB &E8,&88,&8E      ; &5B [
        DB &44,&22,&11      ; &5C \
        DB &E2,&22,&2E      ; &5D ]
        DB &4E,&44,&44      ; &5E flèche
        DB &00,&00,&0F      ; &5F trait bas
        DB &21,&00,&00      ; &60 barre
        DB &00,&6A,&A6      ; &61 a
        DB &88,&CA,&AC      ; &62 b
        DB &00,&68,&86      ; &63 c
        DB &22,&6A,&A6      ; &64 d
        DB &06,&AC,&86      ; &65 e
        DB &06,&8C,&88      ; &66 f
        DB &04,&AE,&26      ; &67 g
        DB &88,&CA,&AA      ; &68 h
        DB &40,&C4,&4E      ; &69 i
        DB &20,&62,&A4      ; &6A j
        DB &88,&AA,&CA      ; &6B k
        DB &0C,&44,&4E      ; &6C l
        DB &00,&AE,&EA      ; &6D m
        DB &00,&CA,&AA      ; &6E n
        DB &00,&4A,&A4      ; &6F o
        DB &CA,&AC,&88      ; &70 p
        DB &04,&AA,&42      ; &71 q
        DB &00,&CA,&CA      ; &72 r
        DB &00,&6C,&2C      ; &73 s
        DB &08,&C8,&A4      ; &74 t
        DB &00,&AA,&A6      ; &75 u
        DB &00,&AA,&E4      ; &76 v
        DB &00,&AA,&EA      ; &77 w
        DB &00,&A4,&4A      ; &78 x
        DB &00,&A6,&2C      ; &79 y
        DB &0E,&24,&8E      ; &7A z
        DB &40,&6A,&C6      ; &7B é
        DB &40,&AA,&A6      ; &7C ù
        """;

    public const string InputLineLabel = "rt_tl_TLINE";        // INPUT TYPO (D255)
    public const string AcceptLineLabel = "rt_tl_TACCEPT";     // ACCEPT TYPO : rt_in_allow et rt_in_max déjà posés
    public const string InputMoreLabel = "rt_tl_TMORE";        // « ?? » et une nouvelle ligne quand la ligne est épuisée
    public const string InputEndLabel = "rt_tl_TEND";          // « ?Extra ignored »
    public const string SayLabel = "rt_ty_SAY";                // HL = fiche : texte écrit avec « ; »
    public const string NewLineLabel = "rt_ty_NL";             // à la ligne (dans un bloc)

    /// <summary>
    /// INPUT TYPO et ACCEPT TYPO (D255) : la ligne tapée est écrite en petits caractères au curseur de TYPO (dans le bloc
    /// s'il y en a un), avec un curseur « _ » ; une lettre s'ajoute à la fin, DEL efface la dernière, ENTRÉE finit.
    /// La ligne est rangée dans le tampon d'INPUT (rt_inp_buf), qui est ensuite lu comme pour INPUT (nombres, textes,
    /// « ?Redo from start »). À chaque touche, la ligne est récrite depuis sa place de départ (SAVEPOS, RESTPOS).
    /// </summary>
    const string InputSource = """
        TLINE:  LD HL,0                 ; INPUT TYPO : toutes les touches, 255 caractères
                LD (INALLOW),HL
                LD A,255
                LD (INMAX),A
        TACCEPT:
                XOR A
                LD (INLEN),A
                CALL SAVEPOS
        TL1:    LD A,1                  ; la ligne et le curseur « _ », puis retour au départ
                CALL DRAW
                CALL RESTPOS
        TLK:    CALL KEY                ; KM WAIT CHAR, ou la molette de la cartouche (D256)
                CP 13
                JR Z,TLDONE
                CP 127
                JR Z,TLDEL
                CP 32
                JR C,TLK                ; autre touche de commande : ignorée
                LD C,A
                LD A,(INMAX)
                LD B,A
                LD A,(INLEN)
                CP B
                JR NC,TLK               ; ligne pleine
                LD HL,(INALLOW)         ; ACCEPT : la touche doit être dans le texte des caractères permis
                LD A,H
                OR L
                JR Z,TLOK
                LD B,(HL)
                LD A,B
                OR A
                JR Z,TLK
                INC HL
                LD E,(HL)
                INC HL
                LD D,(HL)
        TLF:    LD A,(DE)
                CP C
                JR Z,TLOK
                INC DE
                DJNZ TLF
                JR TLK
        TLOK:   LD A,(INLEN)
                LD E,A
                LD D,0
                LD HL,INBUF
                ADD HL,DE
                LD (HL),C
                INC A
                LD (INLEN),A
                JR TL1
        TLDEL:  LD A,(INLEN)
                OR A
                JR Z,TLK
                DEC A
                LD (INLEN),A
                JR TL1
        TLDONE: LD A,2                  ; la ligne sans curseur, puis le curseur juste après le texte
                CALL DRAW
                CALL RESTPOS
                XOR A
                CALL DRAW
                LD A,(INLEN)
                LD E,A
                LD D,0
                LD HL,INBUF
                ADD HL,DE
                LD (HL),0               ; fin du texte : un octet à 0
                LD HL,INBUF
                LD (INPTR),HL
                RET

                ; la ligne tapée, puis A = 0 : rien, 1 : « _ », 2 : « _ » effacé
        DRAW:   PUSH AF
                LD A,(INLEN)
                LD (FICHE),A
                LD HL,INBUF
                LD (FICHE+1),HL
                LD HL,FICHE
                CALL SAY
                POP AF
                OR A
                RET Z
                LD HL,TAILC
                DEC A
                JR Z,DR1
                LD HL,TAILS
        DR1:    JP SAY

                ; INPUT A, B : la ligne est épuisée : « ?? » et une nouvelle ligne
        TMORE:  LD HL,(INPTR)
                LD A,(HL)
                OR A
                RET NZ
                LD HL,QQ
                CALL SAY
                CALL TLINE
                JP NL

                ; il reste du texte après la dernière variable : « ?Extra ignored »
        TEND:   LD HL,(INPTR)
                LD A,(HL)
                OR A
                RET Z
                LD HL,EXTRA
                CALL SAY
                JP NL

        @KEY@
        FICHE:  DS 3
        TAILC:  DB 2
                DW TXC
        TAILS:  DB 2
                DW TXS
        QQ:     DB 3
                DW TXQ
        EXTRA:  DB 14
                DW TXE
        TXC:    DB "_ "
        TXS:    DB "  "
        TXQ:    DB "?? "
        TXE:    DB "?Extra ignored"
        """;

    static string? ResolveInput(string name) => name switch
    {
        "INBUF" => "rt_inp_buf",
        "INLEN" => "rt_inp_len",
        "INPTR" => "rt_inp_ptr",
        "INALLOW" => "rt_in_allow",
        "INMAX" => "rt_in_max",
        "SAY" or "SAYINV" or "NL" or "SAVEPOS" or "RESTPOS" => "rt_ty_" + name,
        _ => null
    };

    const string CpcKey = """
        KEY:    CALL &BB06              ; KM WAIT CHAR
                RET
        """;

    /// <summary>
    /// D256 : sur la cartouche, la saisie à la manette (D184) passe par la molette du système (MOLUN, entrée fixe &amp;004C),
    /// qui ne dessine plus (&amp;BE3E = 1) : la lettre proposée (ou le carré vide) est écrite par TYPO à la place du « _ »,
    /// en couleurs inversées, et récrite seulement quand elle change.
    /// </summary>
    const string CartKey = """
        KEY:    LD A,1
                LD (&BE3E),A            ; la molette du système ne dessine plus
                LD HL,&FFFF
                LD (LASTP),HL
        GK1:    CALL &004C              ; MOLUN : un passage ; retenue = fini, A = caractère
                JR C,GKEND
                LD HL,(&BE0A)           ; lettre proposée, ou 0 pour le carré vide
                LD A,(&BE10)
                OR A
                JR NZ,GK2
                LD HL,0
        GK2:    LD DE,(LASTP)
                OR A
                SBC HL,DE
                ADD HL,DE
                JR Z,GKW
                LD (LASTP),HL
                LD A,H
                OR L
                LD A,32
                JR Z,GK3
                LD A,(HL)
        GK3:    LD (TXP),A
                XOR A                   ; la ligne, la lettre proposée inversée, un espace, puis retour au départ
                CALL DRAW
                LD HL,TAILP
                CALL SAYINV
                LD HL,TAILE
                CALL SAY
                CALL RESTPOS
        GKW:    LD D,24                 ; environ 1/50 de seconde, comme la molette
        GKW1:   LD B,0
        GKW2:   DJNZ GKW2
                DEC D
                JR NZ,GKW1
                JR GK1
        GKEND:  LD B,A
                XOR A
                LD (&BE3E),A
                LD A,B
                RET
        LASTP:  DS 2
        TAILP:  DB 1
                DW TXP
        TAILE:  DB 1
                DW TXS
        TXP:    DB 32
        """;

    public static void EmitInput(Z80Emitter emitter) => EmitInput(emitter, false);

    public static void EmitInputCartridge(Z80Emitter emitter) => EmitInput(emitter, true);

    static void EmitInput(Z80Emitter emitter, bool cartridge)
    {
        string source = InputSource.Replace("@KEY@", cartridge ? CartKey : CpcKey);
        IReadOnlyList<AsmError> errors = Z80Assembler.Assemble(source, emitter, "rt_tl_", ResolveInput);
        if (errors.Count > 0)
            throw new InvalidOperationException("Module INPUT TYPO : " + string.Join(" / ", errors.Select(e => e.ToString())));
    }

    public static void Emit(Z80Emitter emitter)
    {
        IReadOnlyList<AsmError> errors = Z80Assembler.Assemble(Source + "\n" + Font, emitter, "rt_ty_", _ => null);
        if (errors.Count > 0)
            throw new InvalidOperationException("Module TYPO : " + string.Join(" / ", errors.Select(e => e.ToString())));
    }
}
