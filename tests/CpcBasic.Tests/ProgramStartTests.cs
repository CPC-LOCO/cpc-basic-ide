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

/// <summary>
/// D275 : réglage « Début du programme » (jeu FELGON : le moteur compilé manquait de place pour ses textes). Le programme se
/// charge plus bas que &amp;4000 ; les zones des fichiers (4 Ko) et le petit chargeur de RUN "nom" le suivent, juste en dessous.
/// </summary>
public class ProgramStartTests
{
    static byte[] Code(string source, int start)
    {
        AnalysisResult analysis = BasicAnalyzer.Analyze(source);
        Assert.False(analysis.HasErrors, string.Join(" / ", analysis.Diagnostics.Select(d => d.Message)));
        return CodeGenerator.Generate(analysis.Program, start).Code;
    }

    static string Run(string source, int start)
    {
        var cpu = new MiniZ80 { WindowWidth = 80 };
        cpu.Load(Code(source, start), start);
        cpu.Memory[0xBB18] = 0xC9;
        cpu.Call(start);
        return cpu.Output.ToString();
    }

    static bool Contains(byte[] code, params byte[] wanted) =>
        Enumerable.Range(0, code.Length - wanted.Length + 1).Any(i => code.Skip(i).Take(wanted.Length).SequenceEqual(wanted));

    [Fact]
    public void Sans_le_reglage_rien_ne_change()
    {
        const string source = "10 OPENOUT \"T\":PRINT #9,\"X\":CLOSEOUT\n20 RUN \"AUTRE\"";
        byte[] before = Compiler.CompileToDisk(source, "essai").Disk!.ToDskBytes();
        byte[] after = Compiler.CompileToDisk(source, "essai", new CompilerOptions(ProgramStart: 0x4000)).Disk!.ToDskBytes();
        Assert.Equal(before, after);
        Assert.True(Contains(Code(source, 0x4000), 0x11, 0x00, 0x38));   // LD DE,&3800 : zone d'écriture
    }

    [Fact]
    public void Un_programme_tourne_plus_bas()
    {
        Assert.Equal("BONJOUR\r\n 40 \r\n",
                     Run("10 A$=\"BON\":B$=A$+\"JOUR\":PRINT B$\n20 DIM T(20):FOR I=0 TO 20:T(I)=I*2:NEXT:PRINT T(20)", 0x2900));
    }

    [Fact]
    public void Les_zones_des_fichiers_suivent_le_debut()
    {
        byte[] code = Code("10 OPENOUT \"T\":CLOSEOUT:OPENIN \"T\":CLOSEIN\n20 RUN \"AUTRE\"", 0x2900);
        Assert.True(Contains(code, 0x11, 0x00, 0x21));    // LD DE,&2100 : zone d'écriture et chargeur de RUN "nom"
        Assert.True(Contains(code, 0x11, 0x00, 0x19));    // LD DE,&1900 : zone de lecture
        Assert.False(Contains(code, 0x11, 0x00, 0x38));
        Assert.False(Contains(code, 0x11, 0x00, 0x30));
    }

    [Theory]
    [InlineData("&1000", " 7 \r\n")]
    [InlineData("&18F0", " 7 \r\n")]                     // finit en &18FF, juste sous les zones des fichiers
    [InlineData("&18F8", "Memory full in 10\r\n")]       // déborderait sur les zones des fichiers (&1900)
    public void La_zone_du_programmeur_s_arrete_sous_les_zones_des_fichiers(string address, string expected)
    {
        Assert.Equal(expected,
                     Run($"10 POKE &C000,7:SAVE \"E\",B,&C000,16:MEMORY &9FFF:LOAD \"E\",{address}:PRINT PEEK({address})", 0x2900));
    }

    [Theory]
    [InlineData(0x1400, true)]
    [InlineData(0x2900, true)]
    [InlineData(0x4000, true)]
    [InlineData(0x1300, false)]
    [InlineData(0x4100, false)]
    [InlineData(0x2950, false)]
    public void Debuts_permis(int start, bool valid)
    {
        Assert.Equal(valid, CompilerOptions.IsValidProgramStart(start));
        Assert.Equal(valid ? start : 0x4000, Compiler.StartOf(new CompilerOptions(ProgramStart: start)));
    }

    [Fact]
    public void La_cartouche_commence_toujours_en_4000()
    {
        Assert.Equal(0x4000, Compiler.StartOf(new CompilerOptions(Cartridge: true, ProgramStart: 0x2900)));
    }

    [Fact]
    public void Le_message_de_place_donne_le_vrai_debut()
    {
        string source = "10 MEMORY &2A00\n20 PRINT \"" + new string('A', 200) + "\"";
        CompileResult result = Compiler.CompileToDisk(source, "essai", new CompilerOptions(ProgramStart: 0x2900));
        Assert.False(result.Success);
        Assert.Contains("occupe de &2900 à &", result.Diagnostics[0].Message);
    }
}
