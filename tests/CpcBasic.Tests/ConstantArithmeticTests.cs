// Copyright (C) 2026 RetroPoke
// Ce programme est un logiciel libre : vous pouvez le redistribuer et/ou le modifier
// selon les termes de la licence publique générale GNU, version 3.
// Il est distribué sans aucune garantie. Voir le fichier LICENSE.

using CpcBasic.Core;
using CpcBasic.Core.Codegen;
using CpcBasic.Core.Language;
using Xunit;

namespace CpcBasic.Tests;

/// <summary>
/// D235 : calculs en nombres entiers avec un nombre écrit à droite (* \ MOD + -) : instructions toutes faites au lieu des
/// routines générales. Chaque résultat est comparé à celui du même calcul fait avec une variable (routine générale),
/// pour des nombres positifs, négatifs et extrêmes. examples\calctemp.bas.
/// </summary>
public class ConstantArithmeticTests
{
    static readonly string Values = string.Join(",", Enumerable.Range(-40, 81).Concat([-32768, -32767, -16385, -1000, -257, 255, 256, 1000, 16383, 32766, 32767]));
    static readonly int Count = 81 + 11;

    static (string Output, GeneratedProgram Program) Run(string source)
    {
        AnalysisResult analysis = BasicAnalyzer.Analyze(source);
        Assert.False(analysis.HasErrors, string.Join(" / ", analysis.Diagnostics.Select(d => d.Message)));
        GeneratedProgram program = CodeGenerator.Generate(analysis.Program, 0x4000);
        var cpu = new MiniZ80 { WindowWidth = 255 };
        cpu.Load(program.Code, 0x4000);
        cpu.Memory[0xBB18] = 0xC9;
        cpu.Call(0x4000);
        return (cpu.Output.ToString(), program);
    }

    [Theory]
    [InlineData("*", "0")] [InlineData("*", "1")] [InlineData("*", "2")] [InlineData("*", "3")] [InlineData("*", "5")]
    [InlineData("*", "8")] [InlineData("*", "10")] [InlineData("*", "16")] [InlineData("*", "40")] [InlineData("*", "80")]
    [InlineData("*", "255")] [InlineData("*", "256")] [InlineData("*", "1000")] [InlineData("*", "16384")] [InlineData("*", "32767")]
    [InlineData("*", "-1")] [InlineData("*", "-2")] [InlineData("*", "-5")] [InlineData("*", "-8")] [InlineData("*", "-80")]
    [InlineData("\\", "1")] [InlineData("\\", "2")] [InlineData("\\", "4")] [InlineData("\\", "8")] [InlineData("\\", "16")]
    [InlineData("\\", "256")] [InlineData("\\", "1024")] [InlineData("\\", "16384")] [InlineData("\\", "3")] [InlineData("\\", "-4")]
    [InlineData(" MOD ", "1")] [InlineData(" MOD ", "2")] [InlineData(" MOD ", "4")] [InlineData(" MOD ", "16")]
    [InlineData(" MOD ", "256")] [InlineData(" MOD ", "16384")] [InlineData(" MOD ", "10")]
    [InlineData("+", "1")] [InlineData("+", "2")] [InlineData("+", "3")] [InlineData("+", "-1")] [InlineData("+", "-3")] [InlineData("+", "5")]
    [InlineData("-", "1")] [InlineData("-", "2")] [InlineData("-", "3")] [InlineData("-", "-2")] [InlineData("-", "5")] [InlineData("-", "100")]
    public void Meme_resultat_qu_avec_une_variable(string op, string constant)
    {
        string loop = $"FOR K=1 TO {Count}:READ I:PRINT I{op}";
        (string expected, GeneratedProgram general) = Run($"5 C={constant}\n10 {loop}C;:NEXT\n20 DATA {Values}");
        (string actual, GeneratedProgram fast) = Run($"10 {loop}{constant};:NEXT\n20 DATA {Values}");

        Assert.Equal(expected, actual);
        if (op is "*" or "+" || constant is "2" or "4" or "8" or "16" or "256" or "1024" or "16384")
            Assert.DoesNotContain(fast.Modules, m => m is RuntimeLibrary.Mul16Name or RuntimeLibrary.Div16Name);
    }

    [Fact]
    public void Les_valeurs_connues()
    {
        Assert.Equal("-3 -3  9840 -40  1  16 \r\n", Run("10 A=-7:B=123:C=1:D=15:PRINT A\\2;A MOD 4;B*80;-5*8;C+0;D+1").Output);
    }
}
