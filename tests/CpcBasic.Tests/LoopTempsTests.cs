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
/// D277 : le test d'une boucle rend ses textes temporaires à chaque tour (jeu FELGON : WHILE INKEY$&lt;&gt;" ":...:WEND sur
/// une ligne donnait « String expression too complex » au 17e tour).
/// </summary>
public class LoopTempsTests
{
    static string Run(string source)
    {
        AnalysisResult analysis = BasicAnalyzer.Analyze(source);
        Assert.False(analysis.HasErrors, string.Join(" / ", analysis.Diagnostics.Select(d => d.Message)));
        GeneratedProgram program = CodeGenerator.Generate(analysis.Program, 0x4000);
        var cpu = new MiniZ80 { WindowWidth = 80 };
        cpu.Load(program.Code, 0x4000);
        cpu.Memory[0xBB18] = 0xC9;
        cpu.Call(0x4000);
        return cpu.Output.ToString();
    }

    [Theory]
    [InlineData("10 A$=\"X\":I=0:WHILE A$+\"Y\"=\"XY\" AND I<40:I=I+1:WEND:PRINT I")]
    [InlineData("10 A$=\"X\":I=0\n20 WHILE A$+\"Y\"=\"XY\" AND I<40\n30 I=I+1\n40 WEND\n50 PRINT I")]
    [InlineData("10 A$=\"X\":I=0:REPEAT:I=I+1:UNTIL A$+\"Y\"<>\"XY\" OR I=40:PRINT I")]
    [InlineData("10 A$=\"X\":I=0:DO WHILE A$+\"Y\"=\"XY\" AND I<40:I=I+1:LOOP:PRINT I")]
    [InlineData("10 A$=\"X\":I=0:DO:I=I+1:LOOP UNTIL A$+\"Y\"<>\"XY\" OR I=40:PRINT I")]
    public void Quarante_tours_sans_erreur(string source)
    {
        Assert.Equal(" 40 \r\n", Run(source));
    }
}
