// Copyright (C) 2026 RetroPoke
// Ce programme est un logiciel libre : vous pouvez le redistribuer et/ou le modifier
// selon les termes de la licence publique générale GNU, version 3.
// Il est distribué sans aucune garantie. Voir le fichier LICENSE.

using CpcBasic.Core;
using CpcBasic.Core.Editing;
using Xunit;

namespace CpcBasic.Tests;

/// <summary>D229 : éditeur de caractères (ligne SYMBOL ajoutée au programme).</summary>
public class CharacterDesignTests
{
    static readonly byte[] Ship = [24, 60, 126, 219, 255, 36, 90, 165];

    [Fact]
    public void Le_dessin_devient_une_ligne_SYMBOL_que_le_compilateur_accepte()
    {
        string line = CharacterDesign.SymbolLine(1000, 240, Ship);

        Assert.Equal("1000 SYMBOL 240,24,60,126,219,255,36,90,165", line);
        Assert.True(Compiler.CompileToDisk(line + "\n1010 PRINT CHR$(240)", "test").Success);
    }

    [Theory]
    [InlineData("1000 SYMBOL 240,24,60,126,219,255,36,90,165", 1000, 240)]
    [InlineData("  20 symbol 250, &18, &3C, 126", 20, 250)]
    public void Une_ligne_SYMBOL_est_relue(string line, int number, int code)
    {
        var read = CharacterDesign.ReadSymbol(line);

        Assert.NotNull(read);
        Assert.Equal(number, read!.Value.Number);
        Assert.Equal(code, read.Value.Code);
        Assert.Equal(24, read.Value.Rows[0]);
        Assert.Equal(60, read.Value.Rows[1]);
        Assert.Equal(126, read.Value.Rows[2]);
    }

    [Theory]
    [InlineData("1000 PRINT 5")]
    [InlineData("1000 SYMBOL AFTER 200")]
    [InlineData("1000 SYMBOL 300,1")]
    [InlineData("1000 SYMBOL 240,256")]
    public void Une_autre_ligne_n_est_pas_relue(string line)
    {
        Assert.Null(CharacterDesign.ReadSymbol(line));
    }

    [Fact]
    public void Decaler_retourner_inverser()
    {
        byte[] dot = [0x80, 0, 0, 0, 0, 0, 0, 0];              // un point en haut à gauche

        Assert.Equal(new byte[] { 0x40, 0, 0, 0, 0, 0, 0, 0 }, CharacterDesign.Shift(dot, 1, 0));
        Assert.Equal(new byte[] { 0, 0x80, 0, 0, 0, 0, 0, 0 }, CharacterDesign.Shift(dot, 0, 1));
        Assert.Equal(new byte[8], CharacterDesign.Shift(dot, -1, 0));     // sorti à gauche : perdu
        Assert.Equal(new byte[8], CharacterDesign.Shift(dot, 0, -1));
        Assert.Equal(new byte[] { 0x01, 0, 0, 0, 0, 0, 0, 0 }, CharacterDesign.Mirror(dot, true));
        Assert.Equal(new byte[] { 0, 0, 0, 0, 0, 0, 0, 0x80 }, CharacterDesign.Mirror(dot, false));
        Assert.Equal(new byte[] { 0x7F, 255, 255, 255, 255, 255, 255, 255 }, CharacterDesign.Invert(dot));
    }

    [Theory]
    [InlineData("10 CLS\n30 END", 20, "10 CLS\n20 X\n30 END")]          // entre deux lignes
    [InlineData("10 CLS\n20 PRINT\n30 END", 20, "10 CLS\n20 X\n30 END")] // remplace celle qui a le numéro
    [InlineData("10 CLS", 20, "10 CLS\n20 X")]                         // à la fin
    [InlineData("10 CLS\n", 20, "10 CLS\n20 X")]
    [InlineData("", 20, "20 X")]
    [InlineData("10 CLS\r\n30 END", 20, "10 CLS\r\n20 X\r\n30 END")]
    public void La_ligne_va_a_sa_place(string text, int number, string expected)
    {
        var place = ProgramLinePlacer.Place(text, number, $"{number} X");

        Assert.Equal(expected, text[..place.Offset] + place.Insert + text[(place.Offset + place.Length)..]);
    }

    [Theory]
    [InlineData("", 1000)]
    [InlineData("10 CLS\n20 END", 30)]
    public void Le_numero_propose(string text, int expected)
    {
        Assert.Equal(expected, ProgramLinePlacer.Suggest(text));
    }
}
