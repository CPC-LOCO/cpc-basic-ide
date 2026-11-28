// Copyright (C) 2026 RetroPoke
// Ce module fait partie de CPC BASIC IDE.
// Il est publié sous la licence publique générale GNU, version 3, avec l'exception
// de liaison pour la bibliothèque d'exécution décrite dans docs/RUNTIME-EXCEPTION.md.
// Voir aussi le fichier LICENSE.

using CpcBasic.Core.Assembly;

namespace CpcBasic.Core.Codegen;

/// <summary>
/// ACCEPT sur la cartouche (D225) : la saisie à la manette (D184) ne fait défiler que les caractères permis.
/// SET (HL = fiche du texte permis) range ces caractères (de 32 à 126) dans un groupe à part, fini par 0 puis &amp;FF
/// comme les groupes de la molette, et met son adresse en &amp;BE3A (variable de notre système, libre jusque-là) ; CLEAR remet 0 : la
/// molette reprend tous ses groupes. Seulement dans un programme pour la cartouche qui utilise ACCEPT.
/// </summary>
public static class AcceptWheelRuntime
{
    public const string SetLabel = "rt_aw_SET";
    public const string ClearLabel = "rt_aw_CLEAR";

    /// <summary>Adresse, dans les variables de notre système, du groupe des caractères permis (0 : tous).</summary>
    public const int AllowedPointer = 0xBE3A;

    const string Source = """
                ; ---------- ACCEPT sur la cartouche (D225) : HL = fiche du texte permis ----------
        SET:    LD B,(HL)
                INC HL
                LD E,(HL)
                INC HL
                LD D,(HL)
                LD HL,BUF
                LD A,B
                OR A
                JR Z,FIN
        COPIE:  LD A,(DE)
                INC DE
                CP 32
                JR C,SUITE              ; caractère de commande : la molette ne le montre pas
                CP 127
                JR NC,SUITE
                LD (HL),A
                INC HL
        SUITE:  DJNZ COPIE
        FIN:    LD (HL),0
                INC HL
                LD (HL),&FF
                LD HL,BUF
                LD A,(HL)
                OR A
                JR Z,CLEAR              ; aucun caractère montrable : la molette reste comme avant
                LD (&BE3A),HL
                RET
        CLEAR:  LD HL,0
                LD (&BE3A),HL
                RET
        BUF:    DEFS 257
        """;

    /// <summary>Écrit le module dans le programme.</summary>
    public static void Emit(Z80Emitter emitter)
    {
        IReadOnlyList<AsmError> errors = Z80Assembler.Assemble(Source, emitter, "rt_aw_", _ => null);
        if (errors.Count > 0)
            throw new InvalidOperationException("Module ACCEPT (cartouche) : " + string.Join(" / ", errors.Select(e => e.ToString())));
    }
}
