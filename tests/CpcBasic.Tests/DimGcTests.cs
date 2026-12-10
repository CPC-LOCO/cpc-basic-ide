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
/// D276 : un DIM qui manque de place lance d'abord le ménage des textes (jeu FELGON : « Memory full in 1120 » au DIM d'un
/// dialogue, alors que le haut de la mémoire était plein de textes oubliés).
/// </summary>
public class DimGcTests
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

    [Fact]
    public void Le_DIM_fait_le_menage_des_textes_oublies()
    {
        // 150 textes de 100 lettres oubliés (environ 15 Ko), puis un tableau de 20 Ko : sans ménage, « Memory full »
        Assert.Equal("OK\r\n", Run("10 FOR I=1 TO 150:A$=STRING$(100,\"X\"):NEXT\n20 DIM T(10000)\n30 T(10000)=5:PRINT \"OK\""));
    }

    [Fact]
    public void Les_textes_gardes_restent_justes_apres_le_menage()
    {
        Assert.Equal("ABC 3 \r\n",
                     Run("10 B$=\"AB\"+\"C\":FOR I=1 TO 150:A$=STRING$(100,\"X\"):NEXT\n20 DIM T(10000)\n30 PRINT B$;LEN(B$)"));
    }

    [Fact]
    public void Sans_textes_le_DIM_trop_gros_repond_toujours_Memory_full()
    {
        Assert.Equal("Memory full in 10\r\n", Run("10 DIM T(20000)"));
    }

    [Fact]
    public void Vraiment_trop_gros_meme_apres_le_menage()
    {
        Assert.Equal("Memory full in 20\r\n", Run("10 A$=\"X\"+\"Y\"\n20 DIM T(20000)"));
    }
}
