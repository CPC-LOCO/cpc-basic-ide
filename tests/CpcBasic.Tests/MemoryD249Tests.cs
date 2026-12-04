// Copyright (C) 2026 RetroPoke
// Ce programme est un logiciel libre : vous pouvez le redistribuer et/ou le modifier
// selon les termes de la licence publique générale GNU, version 3.
// Il est distribué sans aucune garantie. Voir le fichier LICENSE.

using System.Linq;
using System.Text;
using CpcBasic.Core;
using CpcBasic.Core.Language;
using Xunit;

namespace CpcBasic.Tests;

/// <summary>
/// D249 : un programme qui dépasse la mémoire du CPC (&amp;A67B) est refusé à la compilation avec un message clair,
/// au lieu de répondre « Memory full » au lancement (carte de Noël, 4 déc. 2026).
/// </summary>
public class MemoryD249Tests
{
    /// <summary>Environ 27 500 octets : trop pour le CPC (26 236 au plus), assez peu pour la cartouche.</summary>
    static string BigProgram()
    {
        var text = new StringBuilder();
        for (int i = 1; i <= 110; i++)
            text.Append($"{i * 10} PRINT \"{new string((char)('A' + i % 26), 250)}\"\n");
        return text.ToString();
    }

    [Fact]
    public void Un_programme_trop_gros_pour_le_CPC_est_refuse()
    {
        CompileResult result = Compiler.CompileToDisk(BigProgram(), "TEST");

        Assert.False(result.Success);
        Diagnostic error = Assert.Single(result.Diagnostics);
        Assert.Equal(DiagnosticCode.ProgramTooLarge, error.Code);
        Assert.Equal(0, error.Line);
        Assert.StartsWith("ERREUR : le programme compilé est trop gros pour la mémoire du CPC. Il fait ", error.Message);
        Assert.Contains("de &4000 à &A67B, soit 26236 octets", error.Message);
        Assert.Contains("octets de trop", error.Message);
        Assert.Contains("Memory full", error.Message);
    }

    [Fact]
    public void Le_compte_des_octets_en_trop_est_juste()
    {
        var error = new Diagnostic(DiagnosticCode.ProgramTooLarge, 0, "A887|A67B", "CPC");

        Assert.Contains("Il fait 26760 octets (de &4000 à &A887)", error.Message);
        Assert.Contains("il y a 524 octets de trop", error.Message);
    }

    [Fact]
    public void Un_programme_qui_tient_se_compile_toujours()
    {
        Assert.True(Compiler.CompileToDisk("10 PRINT \"A\"", "TEST").Success);
    }

    [Fact]
    public void La_cartouche_garde_sa_propre_limite()
    {
        CartridgeResult result = Compiler.CompileToCartridge(BigProgram());

        Assert.Empty(result.Diagnostics);
        Assert.Empty(result.Problems);
    }

    [Fact]
    public void Les_autres_messages_gardent_leur_debut()
    {
        Assert.StartsWith("ERREUR rangée 3 : ", new Diagnostic(DiagnosticCode.UnterminatedString, 3).Message);
        Assert.StartsWith("ERREUR dans PARTIE2.BAS, rangée 3 : ",
                          new Diagnostic(DiagnosticCode.UnterminatedString, 3) { File = "PARTIE2.BAS" }.Message);
        Assert.StartsWith("ERREUR dans PARTIE2.BAS : ",
                          new Diagnostic(DiagnosticCode.UnterminatedString, 0) { File = "PARTIE2.BAS" }.Message);
    }
}
