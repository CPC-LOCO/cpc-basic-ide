// Copyright (C) 2026 RetroPoke
// Ce programme est un logiciel libre : vous pouvez le redistribuer et/ou le modifier
// selon les termes de la licence publique générale GNU, version 3.
// Il est distribué sans aucune garantie. Voir le fichier LICENSE.

using System.Linq;
using CpcBasic.Core.Codegen;
using CpcBasic.Core.Language;
using Xunit;

namespace CpcBasic.Tests;

/// <summary>
/// Limites des commandes d'écran comme le vrai BASIC (D236, essais\ecranerr.bas et essais\ecranlim.bas dans SugarBox,
/// 30 nov. 2026) : MODE 0 à 2, PEN et PAPER 0 à 15, INK stylo 0 à 15, couleurs 0 à 31, LOCATE 1 à 255.
/// Valeur écrite : vérifiée à la compilation ; valeur calculée : « Improper argument » pendant l'exécution.
/// </summary>
public class ScreenRangeTests
{
    const int Origin = 0x4000;

    static MiniZ80 Run(string source)
    {
        AnalysisResult analysis = BasicAnalyzer.Analyze(source);
        Assert.False(analysis.HasErrors, string.Join(" / ", analysis.Diagnostics.Select(d => d.Message)));
        GeneratedProgram program = CodeGenerator.Generate(analysis.Program, Origin);
        var cpu = new MiniZ80();
        cpu.Load(program.Code, Origin);
        cpu.Memory[0xBB18] = 0xC9;
        cpu.Call(Origin);
        return cpu;
    }

    [Theory]
    [InlineData("10 INK 0,31")]
    [InlineData("10 INK 0,27,31")]
    [InlineData("10 BORDER 31")]
    [InlineData("10 BORDER 27,31")]
    [InlineData("10 LOCATE 41,30")]
    [InlineData("10 LOCATE 255,255")]
    public void Valeurs_ecrites_acceptees_par_le_vrai_BASIC(string source)
    {
        Assert.Empty(BasicAnalyzer.Analyze(source).Diagnostics);
    }

    [Theory]
    [InlineData("10 A=3\n20 MODE A")]
    [InlineData("10 A=-1\n20 MODE A")]
    [InlineData("10 A=16\n20 PEN A")]
    [InlineData("10 A=-1\n20 PEN A")]
    [InlineData("10 A=16\n20 PAPER A")]
    [InlineData("10 A=16\n20 INK A,1")]
    [InlineData("10 A=32\n20 INK 1,A")]
    [InlineData("10 A=-1\n20 INK 1,A")]
    [InlineData("10 A=32\n20 INK 1,1,A")]
    [InlineData("10 A=32\n20 BORDER A")]
    [InlineData("10 A=32\n20 BORDER 1,A")]
    [InlineData("10 A=0\n20 LOCATE A,1")]
    [InlineData("10 A=0\n20 LOCATE 1,A")]
    [InlineData("10 A=256\n20 LOCATE A,1")]
    [InlineData("10 A=256\n20 LOCATE 1,A")]
    [InlineData("10 A=-1\n20 LOCATE A,1")]
    public void Valeur_calculee_hors_limites_donne_Improper_argument(string source)
    {
        Assert.Equal("Improper argument in 20\r\n", Run(source).Output.ToString());
    }

    [Theory]
    [InlineData("10 A=2\n20 MODE A")]
    [InlineData("10 A=15\n20 PEN A:PAPER A")]
    [InlineData("10 A=31\n20 INK 15,A:INK 1,A,A:BORDER A:BORDER A,A")]
    [InlineData("10 A=27\n20 INK 1,A")]
    [InlineData("10 A=255\n20 LOCATE A,A")]
    [InlineData("10 A=41:B=30\n20 LOCATE A,B")]
    public void Valeur_calculee_permise_passe(string source)
    {
        Assert.DoesNotContain("Improper argument", Run(source).Output.ToString());
    }

    [Fact]
    public void Sans_valeur_calculee_aucune_verification_n_est_ajoutee()
    {
        AnalysisResult analysis = BasicAnalyzer.Analyze("10 MODE 1:PEN 2:PAPER 0:INK 1,31:BORDER 27:LOCATE 255,255");
        GeneratedProgram program = CodeGenerator.Generate(analysis.Program, Origin);
        Assert.DoesNotContain(program.Modules, m => m == RuntimeLibrary.ByteCheckName);
    }
}
