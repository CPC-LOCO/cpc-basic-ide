// Copyright (C) 2026 RetroPoke
// Ce programme est un logiciel libre : vous pouvez le redistribuer et/ou le modifier
// selon les termes de la licence publique générale GNU, version 3.
// Il est distribué sans aucune garantie. Voir le fichier LICENSE.

using System.Collections.Generic;
using System.Linq;
using CpcBasic.Core;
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

    // ---------- étape 3b (D244) : tableaux, FOR, READ, INPUT ----------

    static string RunTyped(string source, string typed)
    {
        AnalysisResult analysis = BasicAnalyzer.Analyze(source);
        Assert.False(analysis.HasErrors, string.Join(" / ", analysis.Diagnostics.Select(d => d.Message)));
        GeneratedProgram program = CodeGenerator.Generate(analysis.Program, Origin);
        var cpu = new MiniZ80();
        cpu.Load(program.Code, Origin);
        cpu.Memory[0xBB18] = 0xC9;
        foreach (char key in typed)
            cpu.KeyQueue.Enqueue((byte)key);
        cpu.Call(Origin);
        return cpu.Output.ToString();
    }

    [Theory]
    [InlineData("10 LONG T\n20 DIM T(5)\n30 T(2)=100000:T(3)=T(2)*3\n40 PRINT T(2);T(3);T(0)", " 100000  300000  0 \r\n")]
    [InlineData("10 LONG T\n20 T(10)=-5000000\n30 I=10:PRINT T(I);T(I-1)", "-5000000  0 \r\n")]
    [InlineData("10 LONG T\n20 DIM T(2,2)\n30 T(1,2)=2147483647:T(2,1)=-1\n40 PRINT T(1,2)+T(2,1)", " 2147483646 \r\n")]
    [InlineData("10 LONG T\n20 DIM T(3)\n30 FOR I=0 TO 3:T(I)=I*1000000:NEXT\n40 PRINT T(3)-T(1)", " 2000000 \r\n")]
    [InlineData("10 LONG T\n20 DIM T(1)\n30 T(1)=40000\n40 A=T(1)", "Overflow in 40\r\n")]
    public void Tableaux_de_longs(string source, string expected)
    {
        Assert.Equal(expected, Run(source));
    }

    [Theory]
    [InlineData("10 LONG L,S\n20 FOR L=99998 TO 100002\n30 S=S+L\n40 NEXT\n50 PRINT S;L", " 500000  100003 \r\n")]
    [InlineData("10 LONG L\n20 FOR L=100000 TO 99990 STEP -5:PRINT L;:NEXT:PRINT", " 100000  99995  99990 \r\n")]
    [InlineData("10 LONG L,A,B\n20 A=300000:B=100000\n30 FOR L=0 TO A STEP B:PRINT L;:NEXT:PRINT", " 0  100000  200000  300000 \r\n")]
    [InlineData("10 LONG L,A,B\n20 A=200000:B=-100000\n30 FOR L=A TO 0 STEP B:PRINT L;:NEXT:PRINT", " 200000  100000  0 \r\n")]
    [InlineData("10 LONG L\n20 FOR L=5 TO 1:PRINT L:NEXT:PRINT 9", " 9 \r\n")]
    [InlineData("10 LONG L\n20 FOR L=2147483646 TO 2147483647:PRINT L;:NEXT:PRINT", " 2147483646  2147483647 \r\n")]
    [InlineData("10 LONG L\n20 FOR L=-2147483647 TO -2147483648 STEP -1:PRINT L;:NEXT:PRINT", "-2147483647 -2147483648 \r\n")]
    [InlineData("10 LONG L\n20 FOR L=1 TO 10 STEP 4:PRINT L;:NEXT:PRINT", " 1  5  9 \r\n")]
    public void Boucles_FOR_avec_un_long(string source, string expected)
    {
        Assert.Equal(expected, Run(source));
    }

    [Theory]
    [InlineData("10 LONG A,B\n20 READ A,B\n30 PRINT A+B\n40 DATA 30000,30000", " 60000 \r\n")]
    [InlineData("10 LONG A,B,C\n20 READ A,B,C\n30 PRINT A;B;C\n40 DATA 100000,-2147483648,2.5", " 100000 -2147483648  3 \r\n")]
    [InlineData("10 LONG T\n20 DIM T(2)\n30 FOR I=0 TO 2:READ T(I):NEXT\n40 PRINT T(0)+T(1)+T(2)\n50 DATA 1000000,2000000,3000000", " 6000000 \r\n")]
    public void READ_dans_un_long(string source, string expected)
    {
        Assert.Equal(expected, Run(source));
    }

    [Theory]
    [InlineData("2147483647", " 2147483647 ")]
    [InlineData("-2147483648", "-2147483648 ")]
    [InlineData("  123456  ", " 123456 ")]
    [InlineData("+7", " 7 ")]
    [InlineData("0", " 0 ")]
    [InlineData("214748364", " 214748364 ")]
    public void INPUT_d_un_long(string typed, string shown)
    {
        Assert.Equal("? " + typed + "\r\n" + shown + "\r\n", RunTyped("10 LONG A\n20 INPUT A\n30 PRINT A", typed + "\r"));
    }

    [Theory]
    [InlineData("2147483648")]
    [InlineData("-2147483649")]
    [InlineData("99999999999")]
    [InlineData("1.5")]
    [InlineData("abc")]
    [InlineData("-")]
    public void INPUT_d_un_long_faux_donne_Redo_from_start(string typed)
    {
        Assert.Equal("? " + typed + "\r\n?Redo from start\r\n? 9\r\n 9 \r\n",
                     RunTyped("10 LONG A\n20 INPUT A\n30 PRINT A", typed + "\r9\r"));
    }

    [Fact]
    public void INPUT_de_deux_longs_et_d_une_case()
    {
        Assert.Equal("? 100000,200000\r\n 300000 \r\n",
                     RunTyped("10 LONG A,B\n20 INPUT A,B\n30 PRINT A+B", "100000,200000\r"));
        Assert.Equal("? 5000000\r\n 5000000 \r\n",
                     RunTyped("10 LONG T\n20 DIM T(3)\n30 INPUT T(2)\n40 PRINT T(2)", "5000000\r"));
    }

    // ---------- CALL et RSX (D244, choix de l'utilisateur) : valeurs sur 2 octets ; @L donne l'adresse des 4 octets ----------

    [Fact]
    public void Arobase_donne_l_adresse_des_quatre_octets_du_bas_vers_le_haut()
    {
        Assert.Equal(" 120  86  52  18 \r\n",
                     Run("10 LONG L\n20 L=305419896\n30 A=@L\n40 PRINT PEEK(A);PEEK(A+1);PEEK(A+2);PEEK(A+3)"));   // &12345678
        Assert.Equal(" 4 \r\n", Run("10 LONG T\n20 DIM T(3)\n30 PRINT @T(2)-@T(1)"));
    }

    [Fact]
    public void CALL_avec_un_long_qui_tient_marche()
    {
        Assert.Equal(" 7 \r\n", Run("10 LONG L\n20 L=5\n30 CALL &BB18,L,@L\n40 PRINT 7"));
    }

    [Fact]
    public void CALL_avec_un_long_trop_grand_donne_Overflow()
    {
        Assert.Equal("Overflow in 30\r\n", Run("10 LONG L\n20 L=40000\n30 CALL &BB18,L"));
    }

    // ---------- étape 4 (D245) : DEBUG et liste des variables (F4) ----------

    [Fact]
    public void DEBUG_montre_un_long_avec_son_nom_ecrit()
    {
        var on = new CompilerOptions(Debug: true);
        AnalysisResult analysis = BasicAnalyzer.Analyze("10 LONG A,T\n20 DIM T(2):A=100000:T(1)=-3000000\n30 DEBUG A,T(1)\n40 DEBUG", on);
        Assert.False(analysis.HasErrors, string.Join(" / ", analysis.Diagnostics.Select(d => d.Message)));
        GeneratedProgram program = CodeGenerator.Generate(analysis.Program, Origin, on);
        var cpu = new MiniZ80();
        cpu.Load(program.Code, Origin);
        cpu.Memory[0xBB18] = 0xC9;
        foreach (char key in "          ")
            cpu.KeyQueue.Enqueue((byte)key);           // DEBUG attend ESPACE après chaque arrêt
        cpu.Call(Origin);
        string output = cpu.Output.ToString();
        Assert.Contains("A= 100000 ", output);
        Assert.Contains("T(1)=-3000000 ", output);
        Assert.Contains("T() : 3 cases", output);
        Assert.DoesNotContain("&", output);
    }

    [Fact]
    public void La_liste_des_variables_montre_les_longs()
    {
        string[] texts = CpcBasic.Core.Editing.VariableList.Build("10 LONG A,T\n20 DIM T(5)\n30 A=100000:T(1)=A\n40 PRINT A;T(1)",
                                                                  withAddresses: false).Select(v => v.Text).ToArray();
        Assert.Contains("A : entier long. Reçoit une valeur ligne 30 ; utilisée lignes 30, 40.", texts);
        Assert.Contains(texts, t => t.StartsWith("T() : tableau d'entiers longs"));
        Assert.DoesNotContain(texts, t => t.Contains('&'));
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
