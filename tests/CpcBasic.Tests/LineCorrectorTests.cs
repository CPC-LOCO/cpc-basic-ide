// Copyright (C) 2026 RetroPoke
// Ce programme est un logiciel libre : vous pouvez le redistribuer et/ou le modifier
// selon les termes de la licence publique générale GNU, version 3.
// Il est distribué sans aucune garantie. Voir le fichier LICENSE.

using System.Collections.Generic;
using System.Linq;
using CpcBasic.Core.Editing;
using CpcBasic.Core.Language;
using Xunit;

namespace CpcBasic.Tests;

/// <summary>
/// D252 (idée de l'utilisateur du 1er déc. 2026) : le correcteur ligne par ligne propose, pour chaque erreur qui a une
/// correction sûre (D238), la ligne actuelle et la ligne de remplacement.
/// </summary>
public class LineCorrectorTests
{
    static IReadOnlyList<LineCorrection> Find(string source) =>
        LineCorrector.Find(source, BasicAnalyzer.Analyze(source).Diagnostics);

    [Theory]
    [InlineData("10 INK 1,2 3", "10 INK 1,2,3")]
    [InlineData("10 A=5 PRINT A", "10 A=5:PRINT A")]
    [InlineData("10 INPUT \"NOM\" N$", "10 INPUT \"NOM\";N$")]
    [InlineData("10 LINE INPUT \"NOM\" N$", "10 LINE INPUT \"NOM\";N$")]
    [InlineData("10 IF A=1 THEN INK 1,2 3", "10 IF A=1 THEN INK 1,2,3")]
    [InlineData("10 PRINT \"é\" \"B\"", "10 PRINT \"é\",\"B\"")]
    [InlineData("10 INK 0 1", "10 INK 0,1")]
    [InlineData("10 LOCATE 5 3", "10 LOCATE 5,3")]
    [InlineData("10 BOX 10 20,30,40", "10 BOX 10,20,30,40")]
    public void La_ligne_de_remplacement_ajoute_seulement_le_signe(string source, string replacement)
    {
        LineCorrection c = Assert.Single(Find(source));
        Assert.Equal(1, c.Row);
        Assert.Equal(source, c.Current);
        Assert.Equal(replacement, c.Replacement);
        Assert.Contains("EXEMPLE :", c.Message);
    }

    [Fact]
    public void Seuls_les_espaces_juste_avant_sont_remplaces()
    {
        LineCorrection c = Assert.Single(Find("10   INK  1 , 2   3"));
        Assert.Equal("10   INK  1 , 2,3", c.Replacement);
    }

    [Theory]
    [InlineData("10 MODE 1 2")]
    [InlineData("10 A=5 B")]
    [InlineData("10 PRINT 5")]
    public void Pas_de_correction_sans_exemple_sur(string source) => Assert.Empty(Find(source));

    [Fact]
    public void Les_corrections_sont_dans_l_ordre_des_rangees()
    {
        var found = Find("10 CLS\n20 INK 1,2 3\n30 PRINT 1\n40 BORDER 1 2");
        Assert.Equal(new[] { 2, 4 }, found.Select(c => c.Row));
        Assert.Equal("40 BORDER 1,2", found[1].Replacement);
    }

    [Fact]
    public void Appliquer_garde_les_fins_de_lignes()
    {
        string source = "10 CLS\r\n20 INK 1,2 3\r\n30 END";
        LineCorrection c = Assert.Single(Find(source));
        Assert.Equal("10 CLS\r\n20 INK 1,2,3\r\n30 END", LineCorrector.Apply(source, c));
    }

    [Fact]
    public void Apres_la_correction_l_erreur_a_disparu()
    {
        string source = "10 INK 1,2 3\n20 INPUT \"NOM\" N$";
        foreach (LineCorrection c in Find(source).Reverse())
            source = LineCorrector.Apply(source, c)!;
        Assert.False(BasicAnalyzer.Analyze(source).HasErrors);
    }

    [Fact]
    public void Rien_n_est_fait_si_la_rangee_a_change()
    {
        LineCorrection c = Assert.Single(Find("10 INK 1,2 3"));
        Assert.Null(LineCorrector.Apply("10 INK 1,2 4", c));
    }

    [Fact]
    public void Une_correction_passee_n_est_plus_proposee()
    {
        var found = Find("10 INK 1,2 3\n20 BORDER 1 2");
        var skipped = new HashSet<string> { found[0].Key };
        Assert.Equal(2, LineCorrector.Next(found, skipped)!.Row);
        skipped.Add(found[1].Key);
        Assert.Null(LineCorrector.Next(found, skipped));
    }

    [Fact]
    public void L_exemple_corrige_bas_propose_sept_corrections()
    {
        string source = string.Join("\n",
            "10 ' CORRECTEUR LIGNE PAR LIGNE (D252) : OUVRIR CE PROGRAMME PUIS CTRL+E",
            "20 MODE 1 BORDER 1",
            "30 INK 0 1",
            "40 LOCATE 5 3",
            "50 INPUT \"VOTRE NOM\" N$",
            "60 PRINT \"BONJOUR\" N$",
            "70 A=3 B=4",
            "80 PRINT \"A+B =\" A+B",
            "90 PRINT \"A*B =\";(A*B",
            "100 LOCATE 1,24:PRINT \"APPUYEZ SUR ESPACE\";",
            "110 WHILE INKEY(47):WEND:WHILE INKEY(47)=0:WEND",
            "120 GOTO 20");
        var found = Find(source);
        Assert.Equal(new[] { 2, 3, 4, 5, 6, 7, 8 }, found.Select(c => c.Row));
        Assert.Equal(new[]
        {
            "20 MODE 1:BORDER 1", "30 INK 0,1", "40 LOCATE 5,3", "50 INPUT \"VOTRE NOM\";N$",
            "60 PRINT \"BONJOUR\",N$", "70 A=3:B=4", "80 PRINT \"A+B =\",A+B"
        }, found.Select(c => c.Replacement));
    }

    [Theory]
    [InlineData("10 INK 1,2 3", "Ajout d'une virgule juste avant « 3 ».")]
    [InlineData("10 INPUT \"NOM\" N$", "Ajout d'un point-virgule juste avant « N$ ».")]
    [InlineData("10 A=5 PRINT A", "Ajout de deux-points juste avant « PRINT ».")]
    public void Le_changement_est_dit_en_mots(string source, string explanation) =>
        Assert.Equal(explanation, Assert.Single(Find(source)).Explanation);
}
