// Copyright (C) 2026 RetroPoke
// Ce programme est un logiciel libre : vous pouvez le redistribuer et/ou le modifier
// selon les termes de la licence publique générale GNU, version 3.
// Il est distribué sans aucune garantie. Voir le fichier LICENSE.

using System.Collections.Generic;
using System.Linq;
using CpcBasic.Core.Codegen;
using CpcBasic.Core.Language;
using Xunit;

namespace CpcBasic.Tests;

/// <summary>
/// Entiers longs, étape 1 (D241) : LONG A, variables de 4 octets, =, + et -, comparaisons, PRINT, passage entre entiers
/// normaux et longs (« Overflow » quand un long ne tient pas dans un entier normal).
/// </summary>
public class LongTests
{
    const int Origin = 0x4000;

    static string Run(string source)
    {
        AnalysisResult analysis = BasicAnalyzer.Analyze(source);
        Assert.False(analysis.HasErrors, string.Join(" / ", analysis.Diagnostics.Select(d => d.Message)));
        GeneratedProgram program = CodeGenerator.Generate(analysis.Program, Origin);
        var cpu = new MiniZ80();
        cpu.Load(program.Code, Origin);
        cpu.Memory[0xBB18] = 0xC9;
        cpu.Call(Origin);
        return cpu.Output.ToString();
    }

    [Theory]
    [InlineData("10 LONG A\n20 A=100000\n30 PRINT A", " 100000 \r\n")]
    [InlineData("10 LONG A\n20 A=2147483647\n30 PRINT A", " 2147483647 \r\n")]
    [InlineData("10 LONG A\n20 A=-2147483648\n30 PRINT A", "-2147483648 \r\n")]
    [InlineData("10 LONG A\n20 A=0\n30 PRINT A", " 0 \r\n")]
    [InlineData("10 LONG A\n20 A=-3000000\n30 PRINT A;A-1", "-3000000 -3000001 \r\n")]
    [InlineData("10 LONG A\n20 A=65535\n30 PRINT A+1", " 65536 \r\n")]
    [InlineData("10 LONG A,B\n20 A=123456\n30 B=A+A-7\n40 PRINT B", " 246905 \r\n")]
    [InlineData("10 LONG A,B\n20 A=5\n30 B=-A\n40 PRINT B", "-5 \r\n")]
    [InlineData("10 LONG A\n20 B=30000:A=B\n30 A=A+B+B\n40 PRINT A", " 90000 \r\n")]
    [InlineData("10 LONG A,B\n20 A=2000000000\n30 B=A+A\n40 PRINT B", "-294967296 \r\n")]   // dépasse : repart de l'autre côté
    [InlineData("10 LONG A\n20 A=-1\n30 A=A+1\n40 PRINT A", " 0 \r\n")]
    public void Calculs_et_affichage(string source, string expected)
    {
        Assert.Equal(expected, Run(source));
    }

    [Theory]
    [InlineData("10 LONG A\n20 A=100001\n30 IF A>100000 THEN PRINT 1 ELSE PRINT 0", " 1 \r\n")]
    [InlineData("10 LONG A\n20 A=100000\n30 IF A>100000 THEN PRINT 1 ELSE PRINT 0", " 0 \r\n")]
    [InlineData("10 LONG A,B\n20 A=-1:B=1\n30 PRINT A<B;A>B;A=B;A<>B", "-1  0  0 -1 \r\n")]
    [InlineData("10 LONG A,B\n20 A=-70000:B=-69999\n30 PRINT A<B;A>=B", "-1  0 \r\n")]
    [InlineData("10 LONG A\n20 A=70000\n30 PRINT A=70000;A<=70000;A<5", "-1 -1  0 \r\n")]
    [InlineData("10 LONG A\n20 A=5\n30 B=7\n40 PRINT A<B;B<A", "-1  0 \r\n")]
    public void Comparaisons(string source, string expected)
    {
        Assert.Equal(expected, Run(source));
    }

    // ---------- étape 2 (D242) : * \ / MOD ABS SGN ----------

    [Theory]
    [InlineData("10 LONG A\n20 A=100000\n30 PRINT A*3", " 300000 \r\n")]
    [InlineData("10 LONG A\n20 A=-70000\n30 PRINT A*5;A*-5", "-350000  350000 \r\n")]
    [InlineData("10 LONG A,B\n20 A=12345:B=6789\n30 PRINT A*B", " 83810205 \r\n")]
    [InlineData("10 LONG A\n20 A=46341\n30 PRINT A*A", "-2147479015 \r\n")]           // dépasse : repart de l'autre côté
    [InlineData("10 LONG A\n20 A=1000000\n30 PRINT A\\7;A/3;A MOD 7", " 142857  333333  1 \r\n")]
    [InlineData("10 LONG A\n20 A=-1000000\n30 PRINT A\\7;A MOD 7", "-142857 -1 \r\n")]
    [InlineData("10 LONG A\n20 A=1000000\n30 PRINT A\\-7;A MOD -7", "-142857  1 \r\n")]
    [InlineData("10 LONG A,B\n20 A=2147483647:B=65536\n30 PRINT A\\B;A MOD B", " 32767  65535 \r\n")]
    [InlineData("10 LONG A\n20 A=-2147483648\n30 PRINT A\\2", "-1073741824 \r\n")]
    [InlineData("10 LONG A\n20 A=7\n30 PRINT A\\2;-A\\2;A MOD 4;-A MOD 4", " 3 -3  3 -3 \r\n")]
    [InlineData("10 LONG A\n20 A=-100000\n30 PRINT ABS(A);SGN(A);SGN(A-A);SGN(5000000+A)", " 100000 -1  0  1 \r\n")]
    [InlineData("10 LONG A\n20 A=1\n30 FOR I=1 TO 20:A=A*3:NEXT\n40 PRINT A", " 3486784401 \r\n")]
    public void Multiplication_division_et_fonctions(string source, string expected)
    {
        if (expected == " 3486784401 \r\n")
            expected = "-808182895 \r\n";                 // 3 puissance 20 dépasse : repart de l'autre côté
        Assert.Equal(expected, Run(source));
    }

    [Fact]
    public void Division_par_zero_comme_les_entiers_normaux()
    {
        Assert.Equal("Division by zero\r\n 0 \r\n", Run("10 LONG A,B,C\n20 A=100000:B=0\n30 C=A\\B:PRINT C"));
        Assert.Equal("Division by zero\r\n 100000 \r\n", Run("10 LONG A,B,C\n20 A=100000:B=0\n30 C=A MOD B:PRINT C"));
    }

    // ---------- étape 3a (D243) : nombres à virgule, STR$ ----------

    [Theory]
    [InlineData("10 LONG A\n20 A=100000\n30 B!=A*1.5\n40 PRINT B!", " 150000 \r\n")]
    [InlineData("10 LONG A\n20 A=-123456\n30 PRINT A+0.5", "-123455.5 \r\n")]
    [InlineData("10 LONG A\n20 X!=2.5\n30 A=X!*1000001\n40 PRINT A", " 2500003 \r\n")]          // 2500002,5 arrondi
    [InlineData("10 LONG A\n20 X!=-2.5\n30 A=X!\n40 PRINT A", "-3 \r\n")]
    [InlineData("10 LONG A\n20 X!=0.4\n30 A=X!\n40 PRINT A", " 0 \r\n")]
    [InlineData("10 LONG A\n20 X!=-2147483648\n30 A=X!\n40 PRINT A", "-2147483648 \r\n")]
    [InlineData("10 LONG A\n20 X!=2147483647\n30 A=X!\n40 PRINT A", " 2147483647 \r\n")]
    [InlineData("10 LONG A\n20 A=100001\n30 X!=100000.5\n40 PRINT A>X!;A<X!", "-1  0 \r\n")]
    [InlineData("10 LONG A\n20 A=-100000\n30 PRINT STR$(A);LEN(STR$(A))", "-100000 7 \r\n")]
    [InlineData("10 LONG A\n20 A=100000\n30 PRINT STR$(A);LEN(STR$(A))", " 100000 7 \r\n")]
    public void Nombres_a_virgule_et_STR(string source, string expected)
    {
        Assert.Equal(expected, Run(source));
    }

    [Theory]
    [InlineData("10 LONG A\n20 X!=2147483648\n30 A=X!")]
    [InlineData("10 LONG A\n20 X!=-2147483649\n30 A=X!")]
    [InlineData("10 LONG A\n20 X!=1E+20\n30 A=X!")]
    public void Un_nombre_a_virgule_trop_grand_pour_un_long_donne_Overflow(string source)
    {
        Assert.Equal("Overflow in 30\r\n", Run(source));
    }

    [Fact]
    public void Un_nombre_ecrit_trop_grand_pour_un_long_n_ajoute_pas_LongReal_sans_virgule()
    {
        AnalysisResult analysis = BasicAnalyzer.Analyze("10 LONG A\n20 A=100000\n30 PRINT A*2");
        Assert.DoesNotContain(RuntimeLibrary.LongRealName, CodeGenerator.Generate(analysis.Program, Origin).Modules);
    }

    [Fact]
    public void Un_long_qui_tient_passe_dans_un_entier_normal()
    {
        Assert.Equal(" 1234 \r\n", Run("10 LONG A\n20 A=1234\n30 B=A\n40 PRINT B"));
        Assert.Equal("-32768 \r\n", Run("10 LONG A\n20 A=-32768\n30 B=A\n40 PRINT B"));
    }

    [Theory]
    [InlineData("10 LONG A\n20 A=40000\n30 B=A")]
    [InlineData("10 LONG A\n20 A=-32769\n30 B=A")]
    public void Un_long_trop_grand_pour_un_entier_normal_donne_Overflow(string source)
    {
        Assert.Equal("Overflow in 30\r\n", Run(source));
    }

    [Fact]
    public void Les_longs_n_ajoutent_pas_les_calculs_a_virgule()
    {
        // 100000 est un nombre écrit plus grand que 32767, mais il sert ici dans des calculs longs
        AnalysisResult analysis = BasicAnalyzer.Analyze("10 LONG A\n20 A=100000\n30 IF A>200000 THEN A=A-150000\n40 PRINT A+70000");
        IReadOnlyList<string> modules = CodeGenerator.Generate(analysis.Program, Origin).Modules;
        Assert.Contains(RuntimeLibrary.LongName, modules);
        Assert.DoesNotContain(modules, m => m.StartsWith("Real") || m.StartsWith("FMaths"));
    }

    [Fact]
    public void Un_nombre_ecrit_a_cote_d_un_long_reste_a_virgule_ailleurs()
    {
        Assert.Equal(" 100000  100000 \r\n", Run("10 LONG A\n20 A=100000\n30 PRINT A;100000"));
    }

    [Fact]
    public void Sans_LONG_rien_ne_change()
    {
        AnalysisResult analysis = BasicAnalyzer.Analyze("10 A=5\n20 PRINT A+1");
        Assert.DoesNotContain(RuntimeLibrary.LongName, CodeGenerator.Generate(analysis.Program, Origin).Modules);
    }

    [Fact]
    public void A_pourcent_reste_un_entier_normal()
    {
        Assert.Equal(" 100000  5 \r\n", Run("10 LONG A\n20 A=100000:A%=5\n30 PRINT A;A%"));
    }

    [Fact]
    public void LONG_compte_comme_declaration_avec_OPTION_EXPLICIT()
    {
        Assert.Equal(" 5 \r\n", Run("10 OPTION EXPLICIT\n20 LONG A\n30 A=5\n40 PRINT A"));
    }

    [Theory]
    [InlineData("10 LONG A$", DiagnosticCode.SuffixNotAllowedInDeclaration)]
    [InlineData("10 LONG 5", DiagnosticCode.ExpectedVariableName)]
    [InlineData("10 LONG=5", DiagnosticCode.ExpectedVariableName)]
    public void Ecritures_refusees(string source, DiagnosticCode code)
    {
        Assert.Contains(BasicAnalyzer.Analyze(source).Diagnostics, d => d.Code == code);
    }

    [Fact]
    public void Un_nombre_ecrit_trop_grand_pour_un_long_est_refuse()
    {
        Diagnostic error = Assert.Single(BasicAnalyzer.Analyze("10 LONG A\n20 A=3000000000").Diagnostics);
        Assert.Equal(DiagnosticCode.NumberOutOfRange, error.Code);
        Assert.Contains("Un entier long (LONG) va de -2147483648 à 2147483647", error.Message);
    }

    [Fact]
    public void Un_nombre_a_virgule_ecrit_est_arrondi()
    {
        Assert.Equal(" 3 -100001 \r\n", Run("10 LONG A,B\n20 A=2.5:B=-100000.5\n30 PRINT A;B"));
    }

    [Fact]
    public void Le_message_parle_de_LONG()
    {
        Diagnostic error = BasicAnalyzer.Analyze("10 LONG A$").Diagnostics.First();
        Assert.Contains("une variable LONG se déclare sans suffixe", error.Message);
    }
}
