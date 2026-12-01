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
/// D237 : texte sans guillemet de fin accepté comme le vrai BASIC (jusqu'au bout de la ligne) ; messages qui nomment
/// le bloc encore ouvert (avec sa ligne) et la commande en cours.
/// </summary>
public class MessagesD237Tests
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

    static string Message(string source, DiagnosticCode code) =>
        BasicAnalyzer.Analyze(source).Diagnostics.First(d => d.Code == code).Message;

    // ---------- guillemet de fin absent (SugarBox, 1er déc. 2026) ----------

    [Fact]
    public void Texte_non_ferme_va_jusqu_au_bout_de_la_ligne()
    {
        Assert.Equal("BONJOUR\r\nABC 3 \r\n", Run("10 PRINT \"BONJOUR\n20 A$=\"ABC\n30 PRINT A$;LEN(A$)"));
    }

    [Fact]
    public void Le_deux_points_fait_partie_du_texte_non_ferme()
    {
        Assert.Equal("AB:PRINT 5\r\nFIN\r\n", Run("10 PRINT \"AB:PRINT 5\n20 PRINT \"FIN"));
    }

    // ---------- bloc encore ouvert ----------

    [Fact]
    public void Le_bloc_ouvert_est_nomme_avec_sa_ligne()
    {
        Assert.Equal("ERREUR ligne 30 (rangée 3) : WEND arrive alors que le bloc FOR, ouvert ligne 20 (rangée 2), " +
                     "n'est pas encore refermé. Ajoutez NEXT avant ce WEND, ou déplacez ce WEND.",
                     Message("10 WHILE A=1\n20 FOR I=1 TO 2\n30 WEND\n40 NEXT", DiagnosticCode.BlocksNotNested));
    }

    [Theory]
    [InlineData("WHILE a = 1\nNEXT\nWEND", "NEXT arrive alors que le bloc WHILE, ouvert rangée 1,", "Ajoutez WEND")]
    [InlineData("REPEAT\nWEND", "WEND arrive alors que le bloc REPEAT", "Ajoutez UNTIL")]
    [InlineData("DO\nUNTIL a = 1\nLOOP", "UNTIL arrive alors que le bloc DO", "Ajoutez LOOP")]
    [InlineData("IF a = 1 THEN\nFOR i = 1 TO 3\nEND IF\nNEXT", "END IF arrive alors que le bloc FOR", "Ajoutez NEXT")]
    [InlineData("IF a = 1 THEN\nFOR i = 1 TO 3\nELSE\nNEXT\nEND IF", "ELSE arrive alors que le bloc FOR", "Ajoutez NEXT")]
    [InlineData("FOR i = 1 TO 3\nIF i = 1 THEN\nNEXT\nEND IF", "NEXT arrive alors que le bloc IF", "Ajoutez END IF")]
    [InlineData("10 SELECT 1\n20 CASE 1\n30 FOR I=1 TO 2\n40 CASE 2\n50 NEXT\n60 END SELECT", "CASE arrive alors que le bloc FOR, ouvert ligne 30 (rangée 3),", "Ajoutez NEXT")]
    public void Chaque_bloc_donne_son_mot_de_fin(string source, string start, string advice)
    {
        string message = Message(source, DiagnosticCode.BlocksNotNested);
        Assert.Contains(start, message);
        Assert.Contains(advice, message);
    }

    // ---------- élément pas attendu ----------

    [Theory]
    [InlineData("10 INK 1,2 3", "INK : « 3 » n'est pas attendu ici.")]
    [InlineData("10 IF A=1 THEN INK 1,2 3", "INK : « 3 » n'est pas attendu ici.")]
    [InlineData("10 CLS:BORDER 1 \"X\"", "BORDER : « \"X\" » n'est pas attendu ici.")]
    [InlineData("10 ABS = 5", "« ABS » est un mot réservé du langage")]
    [InlineData("10 INPUT \"X\" A", "INPUT : après le texte de la question, écrivez « ; »")]
    [InlineData("10 LINE INPUT \"X\" A$", "LINE INPUT : après le texte de la question")]
    [InlineData("10 OPTION BASE", "OPTION s'écrit OPTION EXPLICIT. « BASE » ne convient pas ici.")]
    public void La_commande_en_cours_est_nommee(string source, string expected)
    {
        Assert.Contains(expected, Message(source, DiagnosticCode.UnexpectedToken));
    }

    [Fact]
    public void Sans_commande_le_message_reste_general()
    {
        Assert.Equal("ERREUR ligne 10 (rangée 1) : « B » n'est pas attendu ici. Pour écrire une autre instruction sur la même " +
                     "ligne, séparez-la par « : ».",
                     Message("10 A=5 B", DiagnosticCode.UnexpectedToken));
    }
}
