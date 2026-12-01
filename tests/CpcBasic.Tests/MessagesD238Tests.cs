// Copyright (C) 2026 RetroPoke
// Ce programme est un logiciel libre : vous pouvez le redistribuer et/ou le modifier
// selon les termes de la licence publique générale GNU, version 3.
// Il est distribué sans aucune garantie. Voir le fichier LICENSE.

using System.Linq;
using CpcBasic.Core.Language;
using Xunit;

namespace CpcBasic.Tests;

/// <summary>
/// D238 (demande de l'utilisateur) : « EXEMPLE : » suivi de l'instruction corrigée, seulement quand la correction a été
/// relue sans erreur.
/// </summary>
public class MessagesD238Tests
{
    static Diagnostic First(string source) =>
        BasicAnalyzer.Analyze(source).Diagnostics.First(d => d.Code == DiagnosticCode.UnexpectedToken);

    [Theory]
    [InlineData("10 INK 1,2 3", "INK 1,2,3")]
    [InlineData("10 IF A=1 THEN INK 1,2 3", "INK 1,2,3")]
    [InlineData("10 A=5 PRINT A", "A=5:PRINT A")]
    [InlineData("10 PRINT \"A\" \"B\"", "PRINT \"A\",\"B\"")]
    [InlineData("10 INPUT \"NOM\" N$", "INPUT \"NOM\";N$")]
    [InlineData("10 LINE INPUT \"NOM\" N$", "LINE INPUT \"NOM\";N$")]
    [InlineData("10 PRINT 1:BORDER 1 2", "BORDER 1,2")]
    public void Un_exemple_corrige_est_ajoute(string source, string fix)
    {
        Diagnostic error = First(source);
        Assert.Equal(fix, error.Fix);
        Assert.EndsWith($" EXEMPLE : {fix}", error.Message);
    }

    [Theory]
    [InlineData("10 MODE 1 2")]            // MODE 1,2 : trop de valeurs ; MODE 1:2 : 2 n'est pas une instruction
    [InlineData("10 A=5 B")]
    public void Pas_d_exemple_quand_aucune_correction_n_est_sure(string source)
    {
        Diagnostic error = First(source);
        Assert.Null(error.Fix);
        Assert.DoesNotContain("EXEMPLE", error.Message);
    }

    [Fact]
    public void L_essai_de_correction_ne_change_pas_le_reste_du_programme()
    {
        AnalysisResult result = BasicAnalyzer.Analyze("10 INK 1,2 3\n20 PRINT 5");
        Assert.Single(result.Diagnostics);
    }
}
