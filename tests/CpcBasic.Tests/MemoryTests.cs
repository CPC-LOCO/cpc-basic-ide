// Copyright (C) 2026 RetroPoke
// Ce programme est un logiciel libre : vous pouvez le redistribuer et/ou le modifier
// selon les termes de la licence publique générale GNU, version 3.
// Il est distribué sans aucune garantie. Voir le fichier LICENSE.

using System.Linq;
using CpcBasic.Core;
using CpcBasic.Core.Codegen;
using CpcBasic.Core.Language;
using Xunit;

namespace CpcBasic.Tests;

/// <summary>MEMORY : le programme compilé doit tenir sous la limite demandée (lot C, D057).</summary>
public class MemoryTests
{
    static GeneratedProgram Generate(string source)
    {
        AnalysisResult analysis = BasicAnalyzer.Analyze(source);
        Assert.False(analysis.HasErrors, string.Join(" / ", analysis.Diagnostics.Select(d => d.Message)));
        return CodeGenerator.Generate(analysis.Program, 0x4000);
    }

    [Fact]
    public void MEMORY_avec_un_nombre_est_retenu_comme_limite()
    {
        GeneratedProgram program = Generate("10 MEMORY 41983");

        Assert.Equal(41983, program.MemoryLimit);
        Assert.Equal(1, program.MemoryLine);
    }

    [Fact]
    public void MEMORY_accepte_une_adresse_au_dessus_de_32767()
    {
        Assert.Equal(40000, Generate("10 MEMORY 40000").MemoryLimit);
    }

    [Fact]
    public void Avec_plusieurs_MEMORY_la_limite_la_plus_basse_compte()
    {
        GeneratedProgram program = Generate("10 MEMORY 42000\n20 MEMORY 41000\n30 MEMORY 41500");

        Assert.Equal(41000, program.MemoryLimit);
        Assert.Equal(2, program.MemoryLine);
    }

    [Fact]
    public void MEMORY_avec_un_calcul_n_est_pas_verifie_a_la_compilation()
    {
        // p = &A400 : MEMORY p - 1 : la valeur n'est connue qu'à l'exécution
        Assert.Equal(-1, Generate("10 P = -23552\n20 MEMORY P - 1").MemoryLimit);
    }

    [Fact]
    public void Sans_MEMORY_il_n_y_a_pas_de_limite()
    {
        Assert.Equal(-1, Generate("10 PRINT \"A\"").MemoryLimit);
    }

    [Fact]
    public void MEMORY_n_ajoute_aucun_octet_au_programme()
    {
        Assert.Equal(Generate("10 REM rien").Code, Generate("10 MEMORY 41983").Code);
    }

    [Fact]
    public void Un_programme_qui_tient_sous_la_limite_se_compile()
    {
        CompileResult result = Compiler.CompileToDisk("10 MEMORY 41983\n20 PRINT \"A\"", "TEST");

        Assert.True(result.Success);
    }

    [Fact]
    public void Un_programme_qui_depasse_la_limite_est_refuse_avec_un_message_clair()
    {
        // &4010 : le programme commence en &4000 et fait plus de 17 octets
        CompileResult result = Compiler.CompileToDisk("10 PRINT \"A\"\n20 MEMORY 16400", "TEST");

        Assert.False(result.Success);
        Diagnostic error = Assert.Single(result.Diagnostics);
        Assert.Equal(DiagnosticCode.ProgramTooLarge, error.Code);
        Assert.Equal(2, error.Line);
        Assert.Contains("&4010", error.Message);
        Assert.StartsWith("ERREUR ligne 20 (rangée 2) : MEMORY : le programme compilé occupe de &4000 à &", error.Message);
    }

    // ---------- D125 : plus haut que le HIMEM de départ, « Memory full » comme le CPC ----------
    // Vrai BASIC 1.1 (SugarBox, 18 nov. 2026) : MEMORY &A67B : Ready ; MEMORY &A67C et MEMORY &B000 : Memory full.

    static string Run(string source)
    {
        GeneratedProgram program = Generate(source);
        var cpu = new MiniZ80();
        cpu.Load(program.Code, 0x4000);
        cpu.Memory[0xBB18] = 0xC9;
        cpu.Call(0x4000);
        return cpu.Output.ToString();
    }

    [Theory]
    [InlineData("10 MEMORY &A67C", "A67C")]
    [InlineData("10 MEMORY &B000", "B000")]
    [InlineData("10 MEMORY 50000", "C350")]
    [InlineData("10 MEMORY -1", "FFFF")]
    public void MEMORY_ecrit_trop_haut_est_refuse(string source, string address)
    {
        Diagnostic error = Assert.Single(BasicAnalyzer.Analyze(source).Diagnostics);

        Assert.Equal(DiagnosticCode.MemoryTooHigh, error.Code);
        Assert.Contains("&" + address + " est trop haute", error.Message);
        Assert.Contains("Memory full", error.Message);
    }

    [Fact]
    public void MEMORY_A67B_est_le_plus_haut_permis()
    {
        Assert.Equal(0xA67B, Generate("10 MEMORY &A67B").MemoryLimit);
    }

    [Theory]
    [InlineData("10 M=&A67B\n20 MEMORY M\n30 PRINT \"OK\"", "OK\r\n")]
    [InlineData("10 M=&A67C\n20 MEMORY M\n30 PRINT \"OK\"", "Memory full in 20\r\n")]
    [InlineData("10 M=-1\n20 MEMORY M\n30 PRINT \"OK\"", "Memory full in 20\r\n")]
    [InlineData("10 M=&4000\n20 MEMORY M\n30 PRINT \"OK\"", "Memory full in 20\r\n")]   // sous la fin du programme
    [InlineData("10 MEMORY HIMEM+1\n20 PRINT \"OK\"", "Memory full in 10\r\n")]       // avec HIMEM (module Heap)
    [InlineData("10 MEMORY HIMEM\n20 PRINT \"OK\"", "OK\r\n")]
    [InlineData("10 ON ERROR GOTO 100\n20 M=-1:MEMORY M\n30 END\n100 PRINT ERR", " 7 \r\n")]
    public void MEMORY_calcule_est_verifie_a_l_execution(string source, string expected)
    {
        Assert.Equal(expected, Run(source));
    }

    [Theory]
    [InlineData("10 MEMORY")]
    [InlineData("10 MEMORY 1, 2")]
    public void MEMORY_veut_une_seule_valeur(string source)
    {
        Assert.Contains(BasicAnalyzer.Analyze(source).Diagnostics, e => e.Code == DiagnosticCode.WrongArgumentCount);
    }
}
