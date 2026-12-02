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

    static string? Resolve(string name) => name switch
    {
        "PFIT" => RuntimeLibrary.PrintFitLabel,
        "ERROR" => RuntimeLibrary.ErrorLabel,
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

        RB:     DEFS 4
        BUF:    DEFS 12
        """;

    public static void Emit(Z80Emitter emitter)
    {
        IReadOnlyList<AsmError> errors = Z80Assembler.Assemble(Source, emitter, "rt_lg_", Resolve);
        if (errors.Count > 0)
            throw new InvalidOperationException("Module LONG : " + string.Join(" / ", errors.Select(e => e.ToString())));
    }
}
