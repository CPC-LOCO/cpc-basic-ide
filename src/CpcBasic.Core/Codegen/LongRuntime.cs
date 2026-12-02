// Copyright (C) 2026 RetroPoke
// Ce module fait partie de CPC BASIC IDE.
// Il est publié sous la licence publique générale GNU, version 3, avec l'exception
// de liaison pour la bibliothèque d'exécution décrite dans docs/RUNTIME-EXCEPTION.md.
// Voir aussi le fichier LICENSE.

using CpcBasic.Core.Assembly;

namespace CpcBasic.Core.Codegen;

/// <summary>
/// Entiers longs (D241, LONG A) : 4 octets, de -2 147 483 648 à 2 147 483 647. Une valeur longue se calcule dans DE:HL
/// (DE = les 16 bits du haut, HL = ceux du bas) ; la valeur de droite d'un calcul est rangée dans RB (4 octets).
/// Routines : LCMP (comparaison), LNEG (moins), L2I (long vers entier normal, « Overflow » s'il ne tient pas),
/// LPRINT (PRINT, comme un entier : signe ou espace, chiffres, espace), LSTR (le texte du nombre dans BUF).
/// </summary>
public static class LongRuntime
{
    public const string RbLabel = "rt_lg_RB";
    public const string CompareLabel = "rt_lg_LCMP";
    public const string NegateLabel = "rt_lg_LNEG";
    public const string ToIntLabel = "rt_lg_L2I";
    public const string PrintLabel = "rt_lg_LPRINT";
    public const string MultiplyLabel = "rt_lg_LMUL";
    public const string DivideLabel = "rt_lg_LDIV";
    public const string ModuloLabel = "rt_lg_LMOD";
    public const string AbsLabel = "rt_lg_LABS";
    public const string SignLabel = "rt_lg_LSGN";
    public const string StrLabel = "rt_lg_LSTR";                // DE:HL -> HL = BUF, A = longueur (D243 : STR$)
    public const string RealToLongLabel = "rt_lr_R2L";          // HL = nombre à virgule (case modifiée) -> DE:HL (D243)
    public const string LongToRealLabel = "rt_lr_L2R";          // DE:HL, BC = case de 5 octets -> nombre à virgule (D243)
    public const string InputLabel = "rt_li_LIN";               // INPUT : nombre tapé suivant -> DE:HL ; retenue : faux (D244)

    static string? Resolve(string name) => name switch
    {
        "PFIT" => RuntimeLibrary.PrintFitLabel,
        "ERROR" => RuntimeLibrary.ErrorLabel,
        "ESOFT" => RuntimeLibrary.ErrorSoftLabel,
        _ => null
    };

    const string Source = """
                ; ---------- LCMP : DE:HL (gauche) comparé à RB (droite) -> A = 1 (plus grand), 0 (égal), &FF (plus petit) ----------
        LCMP:   LD A,(RB+3)
                XOR D
                JP P,LC1                ; même signe : on compare comme des nombres sans signe
                BIT 7,D
                LD A,&FF
                RET NZ                  ; gauche négative, droite positive : plus petite
                LD A,1
                RET
        LC1:    EX DE,HL                ; les 16 bits du haut d'abord
                LD BC,(RB+2)
                OR A
                SBC HL,BC
                EX DE,HL
                JR C,LCLT
                JR NZ,LCGT
                LD BC,(RB)
                OR A
                SBC HL,BC
                JR C,LCLT
                JR NZ,LCGT
                XOR A
                RET
        LCLT:   LD A,&FF
                RET
        LCGT:   LD A,1
                RET

                ; ---------- LNEG : DE:HL = 0 - DE:HL ----------
        LNEG:   XOR A
                SUB L
                LD L,A
                LD A,0
                SBC A,H
                LD H,A
                LD A,0
                SBC A,E
                LD E,A
                LD A,0
                SBC A,D
                LD D,A
                RET

                ; ---------- L2I : HL = DE:HL s'il tient de -32768 à 32767, sinon « Overflow » ----------
        L2I:    LD A,H
                RLA
                SBC A,A                 ; A = 0 ou &FF : le haut attendu
                CP D
                JR NZ,L2IO
                CP E
                RET Z
        L2IO:   LD HL,OVFM
                JP ERROR
        OVFM:   DEFM "Overflow"
                DEFB 0

                ; ---------- LSTR : texte de DE:HL dans BUF (signe ou espace, puis les chiffres) -> HL = BUF, A = longueur ----------
        LSTR:   LD A," "
                BIT 7,D
                JR Z,LS1
                CALL LNEG
                LD A,"-"
        LS1:    LD (BUF),A
                LD C,0
        LS2:    CALL DIV10              ; chiffres de droite à gauche, gardés sur la pile
                ADD A,"0"
                PUSH AF
                INC C
                LD A,H
                OR L
                OR D
                OR E
                JR NZ,LS2
                LD HL,BUF+1
                LD B,C
        LS3:    POP AF
                LD (HL),A
                INC HL
                DJNZ LS3
                LD A,C
                INC A
                LD HL,BUF
                RET

                ; DE:HL (sans signe) divisé par 10 ; A = reste ; B détruit, C gardé
        DIV10:  LD B,32
                XOR A
        DV1:    ADD HL,HL
                EX DE,HL
                ADC HL,HL
                EX DE,HL
                RLA
                CP 10
                JR C,DV2
                SUB 10
                INC L
        DV2:    DJNZ DV1
                RET

                ; ---------- LPRINT : PRINT d'un long, comme un entier (à la ligne s'il ne tient pas, D073) ----------
        LPRINT: CALL LSTR
                PUSH HL
                PUSH AF
                CALL PFIT               ; A = longueur (sans l'espace final)
                POP AF
                POP HL
                LD B,A
        LP1:    LD A,(HL)
                CALL &BB5A              ; TXT OUTPUT
                INC HL
                DJNZ LP1
                LD A," "
                JP &BB5A

                ; ---------- LABS : DE:HL = valeur absolue de DE:HL (D242) ----------
        LABS:   BIT 7,D
                RET Z
                JP LNEG

                ; ---------- LSGN : HL = -1, 0 ou 1 selon le signe de DE:HL (D242) ----------
        LSGN:   LD A,H
                OR L
                OR D
                OR E
                LD HL,0
                RET Z
                BIT 7,D
                LD HL,1
                RET Z
                LD HL,&FFFF
                RET

                ; ---------- LMUL : DE:HL = DE:HL * RB (les 32 bits du bas, signe compris) ; RB détruit (D242) ----------
        LMUL:   LD (MA),HL
                LD (MA+2),DE
                LD HL,0
                LD D,H
                LD E,L
                LD B,32
        LM1:    ADD HL,HL               ; produit x 2
                EX DE,HL
                ADC HL,HL
                EX DE,HL
                PUSH HL                 ; bit suivant du multiplicateur (du haut vers le bas)
                LD HL,RB
                SLA (HL)
                INC HL
                RL (HL)
                INC HL
                RL (HL)
                INC HL
                RL (HL)
                POP HL
                JR NC,LM2
                PUSH BC
                LD BC,(MA)
                ADD HL,BC
                EX DE,HL
                LD BC,(MA+2)
                ADC HL,BC
                EX DE,HL
                POP BC
        LM2:    DJNZ LM1
                RET

                ; ---------- LDIV : DE:HL = DE:HL \ RB (vers zéro, comme \ du Locomotive), reste dans REM, son signe dans RSG ----------
                ; diviseur 0 : « Division by zero » (le programme continue, ou ON ERROR, D080) ; quotient 0, reste = dividende
        LDIV:   PUSH HL
                PUSH DE
                LD HL,(RB)
                LD DE,(RB+2)
                LD A,H
                OR L
                OR D
                OR E
                JR NZ,LDV0
                POP DE
                POP HL
                LD (REM),HL
                LD (REM+2),DE
                XOR A
                LD (RSG),A
                LD HL,DZM
                CALL ESOFT
                LD HL,0
                LD D,H
                LD E,L
                RET
        LDV0:   LD A,D
                LD (DSG),A
                CALL LABS               ; diviseur sans signe
                LD (RB),HL
                LD (RB+2),DE
                POP DE
                POP HL
                LD A,D
                LD (RSG),A              ; le reste a le signe du dividende
                LD A,(DSG)
                XOR D
                LD (QSG),A              ; le quotient : signes différents -> négatif
                CALL LABS
                LD BC,0
                LD (REM),BC
                LD (REM+2),BC
                LD B,32
        LD1:    ADD HL,HL               ; dividende x 2 : son bit du haut passe dans le reste
                EX DE,HL
                ADC HL,HL
                EX DE,HL
                PUSH HL
                LD HL,REM
                RL (HL)
                INC HL
                RL (HL)
                INC HL
                RL (HL)
                INC HL
                RL (HL)
                PUSH DE                 ; reste - diviseur
                LD HL,(REM)
                LD DE,(RB)
                OR A
                SBC HL,DE
                LD (TMP),HL
                LD HL,(REM+2)
                LD DE,(RB+2)
                SBC HL,DE
                JR C,LD2                ; plus petit : ce chiffre du quotient vaut 0
                LD (REM+2),HL
                LD HL,(TMP)
                LD (REM),HL
                POP DE
                POP HL
                INC L                   ; ce chiffre vaut 1
                JR LD3
        LD2:    POP DE
                POP HL
        LD3:    DJNZ LD1
                LD A,(QSG)
                RLA
                RET NC
                JP LNEG
        DZM:    DEFM "Division by zero"
                DEFB 0

                ; ---------- LMOD : DE:HL = reste de DE:HL \ RB, avec le signe du dividende (-7 MOD 4 = -3) ----------
        LMOD:   CALL LDIV
                LD HL,(REM)
                LD DE,(REM+2)
                LD A,(RSG)
                RLA
                RET NC
                JP LNEG

        RB:     DEFS 4
        BUF:    DEFS 12
        MA:     DEFS 4
        REM:    DEFS 4
        TMP:    DEFS 2
        RSG:    DEFB 0
        QSG:    DEFB 0
        DSG:    DEFB 0
        """;

    static string? ResolveReal(string name) => name switch
    {
        "FADD" => FirmwareMaths.Add.Label,
        "FFIX" => FirmwareMaths.Fix.Label,
        "FB2R" => FirmwareMaths.BinaryToReal.Label,
        "LABS" => AbsLabel,
        "LNEG" => NegateLabel,
        "OVFM" => "rt_lg_OVFM",
        "ERROR" => RuntimeLibrary.ErrorLabel,
        _ => null
    };

    /// <summary>
    /// D243 : passage entre longs et nombres à virgule (module à part : il n'est ajouté que si le programme mélange les deux,
    /// et les calculs à virgule de la ROM sont alors présents).
    /// R2L : arrondi comme le Locomotive (,5 s'éloigne de zéro), « Overflow » hors de -2147483648 à 2147483647.
    /// L2R : par BINARY TO REAL de la ROM (valeur sans signe sur 4 octets, signe dans A).
    /// </summary>
    const string RealSource = """
                ; ---------- R2L : HL = nombre à virgule (sa case est modifiée) -> DE:HL ----------
        R2L:    PUSH HL
                INC HL
                INC HL
                INC HL
                LD A,(HL)
                LD C,A                  ; C : le signe (bit 7)
                AND &7F
                LD (HL),A               ; le nombre rendu positif
                INC HL
                LD A,(HL)               ; exposant : 161 ou plus, c'est 2^32 ou plus ; 160 : déjà entier (2^31 à 2^32)
                POP HL
                PUSH BC
                CP 161
                JR NC,R2LP
                CP 160
                JR Z,R2L1               ; + 0,5 ne tiendrait pas dans les 32 chiffres : rien à arrondir
                PUSH HL
                LD DE,HALF              ; + 0,5 puis on coupe : arrondi
                CALL FADD
                POP HL
        R2L1:   PUSH HL
                CALL FFIX               ; 4 octets sans signe, en place
                POP HL
                LD C,(HL)
                INC HL
                LD A,(HL)
                INC HL
                LD E,(HL)
                INC HL
                LD D,(HL)
                LD H,A
                LD L,C
                POP BC
                BIT 7,D
                JR Z,R2L2
                BIT 7,C                 ; 2^31 ou plus : seulement -2147483648
                JR Z,R2LO
                LD A,D
                AND &7F
                OR E
                OR H
                OR L
                JR NZ,R2LO
                RET
        R2L2:   BIT 7,C
                RET Z
                JP LNEG
        R2LP:   POP BC
        R2LO:   LD HL,OVFM
                JP ERROR
        HALF:   DEFB 0,0,0,0,&80        ; 0,5

                ; ---------- L2R : DE:HL -> nombre à virgule dans la case BC ----------
        L2R:    LD A,D
                PUSH AF                 ; le signe
                CALL LABS
                LD A,L
                LD (BC),A
                INC BC
                LD A,H
                LD (BC),A
                INC BC
                LD A,E
                LD (BC),A
                INC BC
                LD A,D
                LD (BC),A
                DEC BC
                DEC BC
                DEC BC
                LD H,B
                LD L,C
                POP AF
                AND &80
                JP FB2R
        """;

    static string? ResolveInput(string name) => name switch
    {
        "INPP" => "rt_inp_ptr",
        "LNEG" => NegateLabel,
        _ => null
    };

    /// <summary>
    /// D244 : INPUT d'un long. Comme pour un entier normal (rt_input_num) : espaces, signe, au moins un chiffre, espaces,
    /// puis « , » ou la fin ; un nombre hors de -2147483648 à 2147483647, ou mal écrit : retenue (« ?Redo from start »).
    /// </summary>
    const string InputSource = """
        LIN:    LD HL,(INPP)
        LI1:    LD A,(HL)
                CP " "
                JR NZ,LI2
                INC HL
                JR LI1
        LI2:    LD C,0                  ; signe
                CP "-"
                JR NZ,LI3
                INC C
                INC HL
                JR LI4
        LI3:    CP "+"
                JR NZ,LI4
                INC HL
        LI4:    LD A,C
                LD (SGN),A
                LD A,(HL)
                SUB "0"
                CP 10
                JP NC,LIE               ; il faut au moins un chiffre
                LD (PTR),HL
                LD HL,0
                LD (ACC),HL
                LD (ACC+2),HL
        LI5:    LD HL,(PTR)
                LD A,(HL)
                SUB "0"
                CP 10
                JR NC,LI6
                INC HL
                LD (PTR),HL
                LD C,A                  ; C = chiffre
                LD HL,(ACC)
                LD DE,(ACC+2)
                LD A,D                  ; plus de 214748364 : x 10 dépasserait
                CP &0C
                JR C,LI7
                JP NZ,LIE
                LD A,E
                CP &CC
                JR C,LI7
                JP NZ,LIE
                LD A,H
                CP &CC
                JR C,LI7
                JP NZ,LIE
                LD A,L
                CP &CD
                JP NC,LIE
        LI7:    LD (T),HL               ; x 10 = (x 4 + x 1) x 2
                LD (T+2),DE
                ADD HL,HL
                EX DE,HL
                ADC HL,HL
                EX DE,HL
                ADD HL,HL
                EX DE,HL
                ADC HL,HL
                EX DE,HL
                PUSH BC                 ; C = chiffre
                LD BC,(T)
                ADD HL,BC
                EX DE,HL
                LD BC,(T+2)
                ADC HL,BC
                EX DE,HL
                POP BC
                ADD HL,HL
                EX DE,HL
                ADC HL,HL
                EX DE,HL
                LD B,0                  ; + chiffre
                ADD HL,BC
                JR NC,LI8
                INC DE
        LI8:    LD (ACC),HL
                LD (ACC+2),DE
                JR LI5
        LI6:    LD A,(HL)               ; après les chiffres : espaces, puis « , » ou la fin
                CP " "
                JR NZ,LI9
                INC HL
                JR LI6
        LI9:    OR A
                JR Z,LIA
                CP ","
                JP NZ,LIE
                INC HL
        LIA:    LD (INPP),HL
                LD HL,(ACC)
                LD DE,(ACC+2)
                LD A,(SGN)
                OR A
                JR NZ,LIN1
                BIT 7,D                 ; positif : 2147483648 ou plus, trop grand
                JP NZ,LIE
                RET                     ; retenue à 0 (OR A)
        LIN1:   BIT 7,D                 ; négatif : jusqu'à 2147483648
                JR Z,LIN2
                LD A,D
                AND &7F
                OR E
                OR H
                OR L
                JP NZ,LIE
        LIN2:   CALL LNEG
                OR A
                RET
        LIE:    SCF
                RET
        ACC:    DEFS 4
        T:      DEFS 4
        PTR:    DEFS 2
        SGN:    DEFB 0
        """;

    public static void EmitInput(Z80Emitter emitter)
    {
        IReadOnlyList<AsmError> errors = Z80Assembler.Assemble(InputSource, emitter, "rt_li_", ResolveInput);
        if (errors.Count > 0)
            throw new InvalidOperationException("Module LONG (INPUT) : " + string.Join(" / ", errors.Select(e => e.ToString())));
    }

    public static void EmitReal(Z80Emitter emitter)
    {
        IReadOnlyList<AsmError> errors = Z80Assembler.Assemble(RealSource, emitter, "rt_lr_", ResolveReal);
        if (errors.Count > 0)
            throw new InvalidOperationException("Module LONG (virgule) : " + string.Join(" / ", errors.Select(e => e.ToString())));
    }

    public static void Emit(Z80Emitter emitter)
    {
        IReadOnlyList<AsmError> errors = Z80Assembler.Assemble(Source, emitter, "rt_lg_", Resolve);
        if (errors.Count > 0)
            throw new InvalidOperationException("Module LONG : " + string.Join(" / ", errors.Select(e => e.ToString())));
    }
}
