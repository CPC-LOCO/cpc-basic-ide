// Copyright (C) 2026 RetroPoke
// Ce programme est un logiciel libre : vous pouvez le redistribuer et/ou le modifier
// selon les termes de la licence publique générale GNU, version 3.
// Il est distribué sans aucune garantie. Voir le fichier LICENSE.

using System;
using System.IO;
using System.Linq;
using CpcBasic.Core.Editing;
using Xunit;

namespace CpcBasic.Tests;

/// <summary>D258 : Maj+F1 dans l'éditeur trouve la page de la bible du mot sous le curseur.</summary>
public class BibleIndexTests
{
    static string Folder()
    {
        for (DirectoryInfo? folder = new(AppContext.BaseDirectory); folder is not null; folder = folder.Parent)
        {
            string candidate = Path.Combine(folder.FullName, "docs", "bible");
            if (Directory.Exists(candidate))
                return candidate;
        }
        throw new DirectoryNotFoundException("docs\\bible introuvable");
    }

    static readonly BibleIndex Index = BibleIndex.Load(Folder());

    static string? PageAt(string line, string word) =>
        Index.Find(BibleIndex.WordsAt(line, line.IndexOf(word, StringComparison.Ordinal) + 1));

    [Theory]
    [InlineData("10 PLOT 100,100", "PLOT", "PLOT.md")]
    [InlineData("10 PLOTR 8,0", "PLOTR", "PLOT.md")]
    [InlineData("10 ON ERROR GOTO 100", "ON", "ONERROR.md")]
    [InlineData("10 ON SQ(1) GOSUB 100", "ON", "ONSQ.md")]
    [InlineData("10 ON BREAK GOSUB 100", "ON", "ONBREAK.md")]
    [InlineData("10 ON A GOTO 100,200", "ON", "ON.md")]
    [InlineData("10 INPUT TYPO \"NOM\";N$", "INPUT", "INPUTTYPO.md")]
    [InlineData("10 INPUT \"NOM\";N$", "INPUT", "INPUT.md")]
    [InlineData("10 LINE INPUT N$", "LINE", "LINEINPUT.md")]
    [InlineData("10 PRINT #9,A", "PRINT", "OPENOUT.md")]
    [InlineData("10 PRINT A", "PRINT", "PRINT.md")]
    [InlineData("10 PRINT USING \"##\";A", "PRINT", "PRINTUSING.md")]
    [InlineData("10 WEND", "WEND", "WHILE.md")]
    [InlineData("10 NEXT I", "NEXT", "FOR.md")]
    [InlineData("10 END IF", "END", "IF.md")]
    [InlineData("10 END", "END", "END.md")]
    [InlineData("10 A$=LEFT$(B$,2)", "LEFT$", "LEFT.md")]
    [InlineData("10 A=B MOD 3", "MOD", "CALCULS.md")]
    [InlineData("10 SPEED INK 5,5", "SPEED", "INK.md")]
    [InlineData("10 GRAPHICS PEN 1", "GRAPHICS", "GRAPHICS.md")]
    [InlineData("10 X=COS(A)", "COS", "SIN.md")]
    [InlineData("10 |DIR,\"*.*\"", "DIR", "AMSDOS.md")]
    [InlineData("10 ùDIR,\"*.*\"", "DIR", "AMSDOS.md")]
    [InlineData("10 BOX 1,2,3,4", "BOX", "BOX.md")]
    [InlineData("10 a=inkey(47)", "inkey", "INKEY.md")]
    [InlineData("10 K$=INKEY$", "INKEY$", "INKEYS.md")]
    [InlineData("10 DEF FNA(X)=X*2", "DEF", "DEFFN.md")]
    public void Le_mot_sous_le_curseur_ouvre_sa_page(string line, string word, string page) =>
        Assert.Equal(page, PageAt(line, word));

    [Fact]
    public void Le_point_d_interrogation_et_l_apostrophe()
    {
        Assert.Equal("PRINT.md", Index.Find(BibleIndex.WordsAt("10 ? A", 3)));
        Assert.Equal("REM.md", Index.Find(BibleIndex.WordsAt("10 ' NOTE", 3)));
    }

    [Fact]
    public void Un_mot_inconnu_ou_rien_sous_le_curseur()
    {
        Assert.Null(PageAt("10 TOTO=5", "TOTO"));
        Assert.Empty(BibleIndex.WordsAt("10     ", 5));
    }

    [Fact]
    public void Chaque_page_a_son_premier_exemple()
    {
        foreach (string file in Directory.GetFiles(Folder(), "*.md").Where(f => Path.GetFileName(f) != BibleIndex.ContentsPage))
            Assert.False(BibleIndex.FirstExample(File.ReadAllText(file)) is null, Path.GetFileName(file));
    }
}
