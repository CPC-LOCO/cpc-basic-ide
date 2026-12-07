// Copyright (C) 2026 RetroPoke
// Ce module fait partie de CPC BASIC IDE.
// Il est publié sous la licence publique générale GNU, version 3, avec l'exception
// de liaison pour la bibliothèque d'exécution décrite dans docs/RUNTIME-EXCEPTION.md.
// Voir aussi le fichier LICENSE.

using CpcBasic.Core.Assembly;

namespace CpcBasic.Core.Codegen;

/// <summary>
/// PACK et UNPACK (D267, demande de l'utilisateur ; méthode de son compacteur ZIP / DEZIP de 2020, voir ScreenPack) :
/// <list type="bullet">
/// <item>PACK "nom", adresse : tout l'écran qui commence à l'adresse (80 octets sur 200 lignes) ;
/// PACK "nom", adresse, longueur : un morceau de mémoire ; PACK "nom", adresse, x, y, largeur, hauteur : un rectangle
/// de l'écran en points du MODE (coin en haut à gauche, arrondi à l'octet en largeur). Le compilateur range les valeurs
/// (PA, PK = 0 écran, 1 mémoire, 2 rectangle, PL, PX, PY, PW, PH) puis appelle PACK avec HL = fiche du nom.</item>
/// <item>UNPACK "nom" [, adresse [, x, y]] : PHAS = 1 avec une adresse (PA), 2 avec aussi x, y (PX, PY : le coin en
/// haut à gauche, en points du MODE, pour un fichier d'écran seulement) ; HL = fiche du nom.</item>
/// </list>
/// Le fichier est écrit et lu octet par octet (CAS OUT CHAR, CAS IN CHAR) : aucune place en mémoire pour la version
/// compactée. Il est noté binaire (type 2 dans l'en-tête, juste après CAS OUT OPEN) ; aucun de ses octets ne vaut &amp;1A,
/// qu'AMSDOS prend pour la fin du fichier (D269 ; voir ScreenPack). La ROM du haut est débranchée
/// pendant le travail (KL U ROM DISABLE) pour lire l'écran en &amp;C000.
/// </summary>
public static class PackRuntime
{
    public const string PackLabel = "rt_pk_PACK";
    public const string UnpackLabel = "rt_pk_UNPACK";

    const string Source = """
                ; ---------- PACK (D267) ----------
        PACK:   LD A,(FOISOPEN)
                OR A
                JP NZ,ALREADY
                PUSH HL                 ; fiche du nom
                CALL GEOM               ; la zone : START, BASE, WID, ROWS, RECT
                POP HL
                CALL FNAME              ; HL = lettres, B = longueur
                LD DE,&3800
                CALL &BC8C              ; CAS OUT OPEN : HL = en-tête du fichier
                JP NC,FAIL
                LD DE,18
                ADD HL,DE
                LD (HL),2               ; fichier binaire (sinon un &1A finirait la lecture)
                CALL &B903              ; KL U ROM DISABLE : on lit l'écran, pas la ROM
                LD (ROMST),A
                CALL TOKEN
                LD A,80                 ; « P »
                CALL OUTB
                LD A,(RECT)             ; l'en-tête : chaque octet en deux caractères &40 à &4F (jamais &1A)
                CALL OUTN
                LD HL,(START)
                CALL OUTHL
                LD HL,(BASE)
                CALL OUTHL
                LD HL,(WID)
                CALL OUTHL
                LD A,(ROWS)
                CALL OUTN
                LD A,(TOK)
                CALL OUTN
                CALL INIT
        PLOOP:  LD A,(DONE)
                OR A
                JP NZ,PEND
                CALL RUNLEN             ; RUN : octets pareils (VAL : l'octet)
                CALL ABVLEN             ; ABL : octets pareils à la ligne du dessus
                LD HL,RUN               ; un nombre ne vaut jamais 26 (&1A) : 25
                LD A,(HL)
                CP 26
                JR NZ,PC1
                DEC (HL)
        PC1:    LD HL,ABL
                LD A,(HL)
                CP 26
                JR NZ,PC2
                DEC (HL)
        PC2:    LD A,(ABL)
                CP 3
                JR C,PNOA
                LD B,A
                LD A,(RUN)
                CP B
                JR Z,PABV
                JR NC,PNOA              ; plus d'octets pareils que de lignes pareilles
        PABV:   LD A,(TOK)              ; jeton, 0, nombre : la ligne du dessus
                CALL OUTB
                XOR A
                CALL OUTB
                LD A,(ABL)
                CALL OUTB
                LD A,(ABL)
                JR PADV
        PNOA:   LD A,(VAL)
                CP 26
                JR NZ,PNOA1
                LD A,(TOK)              ; l'octet &1A : jeton, 0, 0
                CALL OUTB
                XOR A
                CALL OUTB
                XOR A
                CALL OUTB
                LD A,1
                JR PADV
        PNOA1:  LD A,(RUN)
                CP 3
                JR NC,PRUN
                LD A,(VAL)
                LD B,A
                LD A,(TOK)
                CP B
                JR Z,PRUN               ; l'octet du jeton s'écrit toujours en trois
                LD A,(VAL)              ; un octet tel quel
                CALL OUTB
                LD A,1
                JR PADV
        PRUN:   LD A,(TOK)              ; jeton, nombre, octet
                CALL OUTB
                LD A,(RUN)
                CALL OUTB
                LD A,(VAL)
                CALL OUTB
                LD A,(RUN)
        PADV:   LD B,A
        PADV1:  PUSH BC
                CALL NEXT
                POP BC
                DJNZ PADV1
                JP PLOOP
        PEND:   LD A,(ROMST)
                CALL &B90C              ; KL ROM RESTORE
                CALL &BC8F              ; CAS OUT CLOSE
                JP NC,FAIL
                RET
        OUTHL:  LD A,L
                CALL OUTN
                LD A,H
        OUTN:   PUSH AF                 ; A en deux caractères : &40 + quatre bits du haut, &40 + quatre bits du bas
                RRCA
                RRCA
                RRCA
                RRCA
                AND 15
                OR &40
                CALL OUTB
                POP AF
                AND 15
                OR &40
        OUTB:   CALL &BC95              ; CAS OUT CHAR
                JP NC,FAIL
                RET

                ; la zone à compacter ; « Improper argument » si elle sort de l'écran
        GEOM:   LD HL,(PA)
                LD (START),HL
                LD (BASE),HL
                LD A,(PK)
                OR A
                JR NZ,GEO1
                LD HL,80                ; tout l'écran
                LD (WID),HL
                LD A,200
                LD (ROWS),A
                LD A,1
                LD (RECT),A
                RET
        GEO1:   DEC A
                JR NZ,GEO2
                LD HL,(PL)              ; un morceau de mémoire
                LD A,H
                OR L
                JP Z,IMPROP
                LD (WID),HL
                LD A,1
                LD (ROWS),A
                XOR A
                LD (RECT),A
                RET
        GEO2:   LD A,1                  ; un rectangle de l'écran
                LD (RECT),A
                CALL MODESH             ; DE = largeur de l'écran en points
                LD HL,(PX)
                BIT 7,H
                JP NZ,IMPROP
                LD BC,(PW)
                BIT 7,B
                JP NZ,IMPROP
                LD A,B
                OR C
                JP Z,IMPROP
                ADD HL,BC               ; x + largeur <= largeur de l'écran
                EX DE,HL
                OR A
                SBC HL,DE
                JP C,IMPROP
                LD HL,(PY)
                BIT 7,H
                JP NZ,IMPROP
                LD BC,(PH)
                BIT 7,B
                JP NZ,IMPROP
                LD A,B
                OR C
                JP Z,IMPROP
                ADD HL,BC               ; y + hauteur <= 200
                LD DE,201
                OR A
                SBC HL,DE
                JP NC,IMPROP
                LD A,(PH)
                LD (ROWS),A
                LD HL,(PX)              ; premier octet : x / points par octet
                CALL SHR
                LD (LEFT),HL
                LD HL,(PX)              ; dernier octet : (x + largeur - 1) / points par octet
                LD BC,(PW)
                ADD HL,BC
                DEC HL
                CALL SHR
                LD DE,(LEFT)
                OR A
                SBC HL,DE
                INC HL
                LD (WID),HL
                ; START = PA + (PY / 8) * 80 + (PY AND 7) * &800 + LEFT
        YADDR:  LD A,(PY)
                LD C,A
                SRL A
                SRL A
                SRL A
                LD B,A
                LD HL,(PA)
                OR A
                JR Z,GEO7
                LD DE,80
        GEO6:   ADD HL,DE
                DJNZ GEO6
        GEO7:   LD A,C
                AND 7
                ADD A,A
                ADD A,A
                ADD A,A
                ADD A,H
                LD H,A
                LD DE,(LEFT)
                ADD HL,DE
                LD (START),HL
                RET
                ; SHIFT = 1, 2 ou 3 selon le MODE (2, 4 ou 8 points par octet) ; DE = largeur de l'écran en points
        MODESH: CALL &BC11              ; SCR GET MODE
                AND 3
                CP 3
                JR C,MSH1
                LD A,2
        MSH1:   INC A
                LD (SHIFT),A
                LD HL,160
                DEC A
                JR Z,MSH3
                LD B,A
        MSH2:   ADD HL,HL
                DJNZ MSH2
        MSH3:   EX DE,HL
                RET
        SHR:    LD A,(SHIFT)
                LD B,A
        SHR1:   SRL H
                RR L
                DJNZ SHR1
                RET
        IMPROP: LD HL,MIMP
                JP ERROR

                ; le jeton : le plus grand octet que la zone n'utilise pas (255 si elle les utilise tous)
        TOKEN:  LD HL,BMP
                LD B,32
                XOR A
        TK0:    LD (HL),A
                INC HL
                DJNZ TK0
                CALL INIT
        TK1:    LD A,(DONE)
                OR A
                JR NZ,TK2
                LD HL,(CUR)
                LD A,(HL)
                CALL BITPOS
                OR (HL)
                LD (HL),A
                CALL NEXT
                JR TK1
        TK2:    LD C,255
        TK3:    LD A,C
                CP 26
                JR Z,TK6                ; jamais &1A
                CALL BITPOS
                AND (HL)
                JR Z,TK4                ; pas utilisé
        TK6:    LD A,C
                OR A
                JR Z,TK5
                DEC C
                JR TK3
        TK5:    LD C,255
        TK4:    LD A,C
                LD (TOK),A
                RET
                ; A = octet -> HL = sa case dans BMP, A = son bit (BC gardé)
        BITPOS: PUSH BC
                LD C,A
                RRCA
                RRCA
                RRCA
                AND 31
                LD L,A
                LD H,0
                LD DE,BMP
                ADD HL,DE
                LD A,C
                AND 7
                LD B,A
                INC B
                LD A,1
                JR BITP2
        BITP1:  RLCA
        BITP2:  DJNZ BITP1
                POP BC
                RET

                ; RUN : combien d'octets pareils à partir d'ici (1 à 255) ; VAL = l'octet
        RUNLEN: CALL SAVEC
                LD HL,(CUR)
                LD A,(HL)
                LD (VAL),A
                LD A,1
                LD (RUN),A
        RL1:    LD A,(RUN)
                CP 255
                JR Z,RLE
                CALL NEXT
                LD A,(DONE)
                OR A
                JR NZ,RLE
                LD HL,(CUR)
                LD A,(VAL)
                CP (HL)
                JR NZ,RLE
                LD HL,RUN
                INC (HL)
                JR RL1
        RLE:    JP RESTC

                ; ABL : combien d'octets pareils à ceux de la ligne du dessus (0 à 255)
        ABVLEN: XOR A
                LD (ABL),A
                LD A,(HASA)
                OR A
                RET Z
                CALL SAVEC
        AL1:    LD A,(ABL)
                CP 255
                JR Z,ALE
                LD A,(DONE)
                OR A
                JR NZ,ALE
                LD HL,(ABV)
                LD A,(HL)
                LD HL,(CUR)
                CP (HL)
                JR NZ,ALE
                LD HL,ABL
                INC (HL)
                CALL NEXT
                JR AL1
        ALE:    JP RESTC

                ; ---------- UNPACK (D267) ----------
        UNPACK: LD A,(FLISOPEN)
                OR A
                JP NZ,ALREADY
                CALL FNAME
                LD DE,&3000
                CALL &BC77              ; CAS IN OPEN
                JP NC,FAIL
                CALL &B903              ; KL U ROM DISABLE : la ligne du dessus se relit dans l'écran
                LD (ROMST),A
                CALL GET
                CP 80                   ; « P » : un fichier de PACK
                JR Z,U0
                LD A,(ROMST)
                CALL &B90C
                JP TYPEERR
        U0:     CALL GETN
                LD (RECT),A
                CALL GETHL
                LD (START),HL
                CALL GETHL
                LD (BASE),HL
                CALL GETHL
                LD (WID),HL
                CALL GETN
                LD (ROWS),A
                CALL GETN
                LD (TOK),A
                LD A,(PHAS)
                OR A
                JR Z,U2
                CP 2
                JR Z,UXY
                LD HL,(PA)              ; une adresse donnée
                LD A,(RECT)
                OR A
                JR Z,U1
                LD HL,(START)           ; un écran : même place dans l'écran qui commence à l'adresse
                LD DE,(BASE)
                OR A
                SBC HL,DE
                LD DE,(PA)
                ADD HL,DE
        U1:     LD (START),HL
                JR U2
        UXY:    LD A,(RECT)             ; x, y : le coin en haut à gauche, en points du MODE (un écran seulement)
                OR A
                JP Z,UIMP
                CALL MODESH
                LD HL,(PX)
                BIT 7,H
                JP NZ,UIMP
                LD HL,(PY)
                BIT 7,H
                JP NZ,UIMP
                LD HL,(PX)
                CALL SHR
                LD (LEFT),HL
                LD DE,(WID)             ; premier octet + largeur <= 80
                ADD HL,DE
                LD DE,81
                OR A
                SBC HL,DE
                JP NC,UIMP
                LD HL,(PY)              ; y + lignes <= 200
                LD A,(ROWS)
                LD E,A
                LD D,0
                ADD HL,DE
                LD DE,201
                OR A
                SBC HL,DE
                JP NC,UIMP
                CALL YADDR
        U2:     CALL INIT
        ULOOP:  LD A,(DONE)
                OR A
                JR NZ,UEND
                CALL GET
                LD C,A
                LD A,(TOK)
                CP C
                JR Z,UTOK
                LD A,C                  ; un octet tel quel
                CALL PUT
                JR ULOOP
        UTOK:   CALL GET
                OR A
                JR Z,UABV
                LD B,A                  ; nombre, octet
                CALL GET
                LD C,A
        UR1:    LD A,C
                PUSH BC
                CALL PUT
                POP BC
                DJNZ UR1
                JR ULOOP
        UABV:   CALL GET                ; 0, nombre : la ligne du dessus
                OR A
                JR NZ,UABV1
                LD A,26                 ; 0, 0 : l'octet &1A
                CALL PUT
                JR ULOOP
        UABV1:
                LD B,A
        UA1:    LD A,(DONE)
                OR A
                JR NZ,ULOOP
                LD HL,(ABV)
                LD A,(HL)
                PUSH BC
                CALL PUT
                POP BC
                DJNZ UA1
                JR ULOOP
        UEND:   LD A,(ROMST)
                CALL &B90C              ; KL ROM RESTORE
                CALL &BC7A              ; CAS IN CLOSE
                RET
        UIMP:   LD A,(ROMST)
                CALL &B90C
                CALL &BC7D              ; CAS IN ABANDON
                JP IMPROP
        PUT:    LD E,A
                LD A,(DONE)
                OR A
                RET NZ
                LD HL,(CUR)
                LD (HL),E
                JP NEXT
        GETHL:  CALL GETN
                PUSH AF
                CALL GETN
                LD H,A
                POP AF
                LD L,A
                RET
        GETN:   CALL GET                ; un octet écrit en deux caractères
                RLCA
                RLCA
                RLCA
                RLCA
                AND &F0
                LD B,A
                CALL GET
                AND 15
                OR B
                RET
        GET:    PUSH HL
                PUSH DE
                PUSH BC
                CALL &BC80              ; CAS IN CHAR
                POP BC
                POP DE
                POP HL
                RET C
                LD A,(ROMST)            ; fichier trop court
                CALL &B90C
                CALL &BC7D              ; CAS IN ABANDON
                JP EOFMET

                ; ---------- le parcours de la zone : octet par octet, ligne de points par ligne de points ----------
        INIT:   LD HL,(START)
                LD (CUR),HL
                LD (RS),HL
                LD HL,(WID)
                LD (COL),HL
                LD A,(ROWS)
                LD (CROWS),A
                XOR A
                LD (HASA),A
                LD (DONE),A
                LD HL,0
                LD (ABV),HL
                RET
        NEXT:   LD HL,(CUR)
                INC HL
                LD (CUR),HL
                LD HL,(ABV)
                INC HL
                LD (ABV),HL
                LD HL,(COL)
                DEC HL
                LD (COL),HL
                LD A,H
                OR L
                RET NZ
                LD HL,CROWS             ; fin de la ligne
                DEC (HL)
                JR NZ,NX1
                LD A,1
                LD (DONE),A
                RET
        NX1:    LD HL,(RS)
                LD (ABV),HL
                CALL NL
                LD (RS),HL
                LD (CUR),HL
                LD HL,(WID)
                LD (COL),HL
                LD A,1
                LD (HASA),A
                RET
                ; HL = la ligne de points du dessous (+&800, ou rang de caractères suivant)
        NL:     LD A,H
                AND &38
                CP &38
                JR Z,NL1
                LD A,H
                ADD A,8
                LD H,A
                RET
        NL1:    LD DE,&C850             ; - &3800 + 80
                ADD HL,DE
                RET
        SAVEC:  LD HL,CUR
                LD DE,SAVEB
                LD BC,11
                LDIR
                RET
        RESTC:  LD HL,SAVEB
                LD DE,CUR
                LD BC,11
                LDIR
                RET

        PA:     DEFW 0
        PK:     DEFB 0
        PL:     DEFW 0
        PX:     DEFW 0
        PY:     DEFW 0
        PW:     DEFW 0
        PH:     DEFW 0
        PHAS:   DEFB 0
        START:  DEFW 0
        BASE:   DEFW 0
        WID:    DEFW 0
        ROWS:   DEFB 0
        RECT:   DEFB 0
        TOK:    DEFB 0
        SHIFT:  DEFB 0
        LEFT:   DEFW 0
        ROMST:  DEFB 0
        VAL:    DEFB 0
        RUN:    DEFB 0
        ABL:    DEFB 0
                ; le curseur (11 octets, dans cet ordre) et sa copie
        CUR:    DEFW 0
        ABV:    DEFW 0
        RS:     DEFW 0
        COL:    DEFW 0
        CROWS:  DEFB 0
        HASA:   DEFB 0
        DONE:   DEFB 0
        SAVEB:  DEFS 11
        BMP:    DEFS 32
        MIMP:   DEFB "Improper argument",0
        """;

    static string? Resolve(string name) => name switch
    {
        "FOISOPEN" => "rt_fo_isopen",
        "FLISOPEN" => "rt_fl_isopen",
        "ALREADY" => "rt_file_already",
        "FAIL" => "rt_file_fail",
        "TYPEERR" => "rt_file_typeerr",
        "EOFMET" => "rt_file_eofmet",
        "FNAME" => "rt_file_name",
        "ERROR" => RuntimeLibrary.ErrorLabel,
        _ => null
    };

    /// <summary>Écrit le module dans le programme.</summary>
    public static void Emit(Z80Emitter emitter)
    {
        IReadOnlyList<AsmError> errors = Z80Assembler.Assemble(Source, emitter, "rt_pk_", Resolve);
        if (errors.Count > 0)
            throw new InvalidOperationException("Module PACK : " + string.Join(" / ", errors.Select(e => e.ToString())));
    }
}
