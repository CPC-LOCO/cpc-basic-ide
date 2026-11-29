// Copyright (C) 2026 RetroPoke
// Ce programme est un logiciel libre : vous pouvez le redistribuer et/ou le modifier
// selon les termes de la licence publique générale GNU, version 3.
// Il est distribué sans aucune garantie. Voir le fichier LICENSE.

using CpcBasic.Core.Editing;
using Xunit;

namespace CpcBasic.Tests;

/// <summary>D228 : planches des caractères et des couleurs de l'Aide.</summary>
public class ChartsTests
{
    [Fact]
    public void Nos_dessins_lettres_et_blocs()
    {
        byte[] font = CharacterChart.OwnFont();

        Assert.Equal(2048, font.Length);
        Assert.All(font[(32 * 8)..(33 * 8)], b => Assert.Equal(0, b));         // espace
        Assert.Contains(font[(65 * 8)..(66 * 8)], b => b != 0);                 // A
        Assert.All(font[(128 * 8)..(129 * 8)], b => Assert.Equal(0, b));       // bloc vide
        Assert.All(font[(143 * 8)..(144 * 8)], b => Assert.Equal(0xFF, b));    // bloc plein
        Assert.Equal(new byte[] { 0xF0, 0xF0, 0xF0, 0xF0, 0, 0, 0, 0 }, font[(129 * 8)..(130 * 8)]);   // en haut à gauche
    }

    [Theory]
    [InlineData(0, "noir", 0, 0, 0)]
    [InlineData(1, "bleu", 0, 0, 128)]
    [InlineData(6, "rouge vif", 255, 0, 0)]
    [InlineData(9, "vert", 0, 128, 0)]
    [InlineData(13, "blanc", 128, 128, 128)]
    [InlineData(24, "jaune vif", 255, 255, 0)]
    [InlineData(26, "blanc brillant", 255, 255, 255)]
    public void Les_27_encres_du_CPC(int ink, string name, int r, int g, int b)
    {
        Assert.Equal(name, CpcPalette.Name(ink));
        Assert.Equal(((byte)r, (byte)g, (byte)b), CpcPalette.Rgb(ink));
    }

    [Fact]
    public void Le_texte_d_un_code()
    {
        Assert.Equal("65 = &41 : CHR$(65)", CharacterChart.Describe(65));
    }
}
