// Copyright (C) 2026 RetroPoke
// Ce programme est un logiciel libre : vous pouvez le redistribuer et/ou le modifier
// selon les termes de la licence publique générale GNU, version 3.
// Il est distribué sans aucune garantie. Voir le fichier LICENSE.

using CpcBasic.Core;
using CpcBasic.Core.Codegen;
using CpcBasic.Core.Language;
using Xunit;

namespace CpcBasic.Tests;

/// <summary>D233 : OPTION EXPLICIT et DECLARE. examples\explicit.bas.</summary>
public class ExplicitTests
{
    static IReadOnlyList<Diagnostic> Errors(string source) => BasicAnalyzer.Analyze(source).Diagnostics;

    static Diagnostic Single(string source) => Assert.Single(Errors(source));

    [Fact]
    public void Sans_OPTION_EXPLICIT_une_faute_de_frappe_passe_comme_avant()
    {
        Assert.Empty(Errors("10 SCORE = 10\n20 PRINT SCOER"));
    }

    [Fact]
    public void Avec_OPTION_EXPLICIT_la_faute_de_frappe_est_trouvee()
    {
        Diagnostic error = Single("10 OPTION EXPLICIT\n20 DECLARE SCORE\n30 SCORE = 10\n40 PRINT SCOER");

        Assert.Equal(DiagnosticCode.VariableNotDeclared, error.Code);
        Assert.Equal("SCOER", error.Argument);
        Assert.Equal(4, error.Line);
        Assert.Contains("DECLARE SCOER", error.Message);
    }

    [Fact]
    public void Un_programme_bien_declare_se_compile_et_marche()
    {
        const string source = "10 REM mon jeu\n20 OPTION EXPLICIT\n30 DECLARE N$, I, S, X!\n40 BYTE B\n50 DIM T(3)\n" +
                              "60 DEF FNDOUBLE(V)=V*2\n70 N$=\"OK\":S=0\n80 FOR I=1 TO 3:T(I)=FNDOUBLE(I):S=S+T(I):NEXT\n" +
                              "90 READ B:X!=1.5\n100 PRINT N$;S;B\n110 DATA 7";
        Assert.Empty(Errors(source));

        GeneratedProgram program = CodeGenerator.Generate(BasicAnalyzer.Analyze(source).Program, 0x4000);
        var cpu = new MiniZ80();
        cpu.Load(program.Code, 0x4000);
        cpu.Memory[0xBB18] = 0xC9;
        cpu.Call(0x4000);
        Assert.Equal("OK 12  7 \r\n", cpu.Output.ToString());
    }

    [Theory]
    [InlineData("10 OPTION EXPLICIT\n20 T(1)=5", "T()")]                       // un tableau sans DIM
    [InlineData("10 OPTION EXPLICIT\n20 FOR K=1 TO 2:NEXT", "K")]
    [InlineData("10 OPTION EXPLICIT\n20 INPUT A$", "A$")]
    [InlineData("10 OPTION EXPLICIT\n20 DECLARE A\n30 A=B+1", "B")]
    [InlineData("10 OPTION EXPLICIT\n20 ACCEPT \"12\", R", "R")]
    public void Chaque_sorte_de_variable_est_verifiee(string source, string name)
    {
        Diagnostic error = Single(source);

        Assert.Equal(DiagnosticCode.VariableNotDeclared, error.Code);
        Assert.Equal(name, error.Argument);
    }

    [Theory]
    [InlineData("10 PRINT 1\n20 OPTION EXPLICIT", DiagnosticCode.OptionExplicitPlace)]
    [InlineData("10 DECLARE A, A", DiagnosticCode.VariableDeclaredTwice)]
    [InlineData("10 DECLARE A\n20 BYTE A", DiagnosticCode.VariableDeclaredTwice)]
    [InlineData("10 A=1\n20 DECLARE A", DiagnosticCode.VariableDeclaredLate)]
    [InlineData("10 OPTION BASE", DiagnosticCode.UnexpectedToken)]
    [InlineData("10 DECLARE T(5)", DiagnosticCode.ExpectedVariableName)]
    public void Les_mauvaises_ecritures_sont_refusees(string source, DiagnosticCode code)
    {
        Assert.Contains(Errors(source), d => d.Code == code);
    }

    [Fact]
    public void Une_variable_n_est_signalee_qu_une_fois()
    {
        Assert.Single(Errors("10 OPTION EXPLICIT\n20 Z=1\n30 Z=Z+1\n40 PRINT Z"));
    }
}
