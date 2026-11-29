// Copyright (C) 2026 RetroPoke
// Ce programme est un logiciel libre : vous pouvez le redistribuer et/ou le modifier
// selon les termes de la licence publique générale GNU, version 3.
// Il est distribué sans aucune garantie. Voir le fichier LICENSE.

using CpcBasic.Core;
using CpcBasic.Core.Editing;
using Xunit;

namespace CpcBasic.Tests;

/// <summary>D230 : éditeur de sprites (lignes DEFSPR ajoutées au programme).</summary>
public class SpriteDesignTests
{
    static List<string> Square(int size, char pen) => Enumerable.Range(0, size).Select(_ => new string(pen, size)).ToList();

    [Fact]
    public void Un_petit_dessin_tient_sur_une_ligne()
    {
        IReadOnlyList<string> lines = SpriteDesign.Lines(1000, 1, ["..1..", ".111.", "11111"]);

        Assert.Equal(new[] { "1000 DEFSPR 1,\"..1..\",\".111.\",\"11111\"" }, lines);
    }

    [Fact]
    public void Un_grand_dessin_prend_des_lignes_qui_se_suivent_et_le_compilateur_l_accepte()
    {
        IReadOnlyList<string> lines = SpriteDesign.Lines(1000, 3, Square(16, 'F'));

        Assert.Equal(2, lines.Count);
        Assert.StartsWith("1000 DEFSPR 3,", lines[0]);
        Assert.StartsWith("1001 DEFSPR 3,", lines[1]);
        Assert.All(lines, l => Assert.True(l.Length < 255));
        string program = string.Join("\n", lines) + "\n1010 MODE 0:SPRITE 3,10,10";
        Assert.True(Compiler.CompileToDisk(program, "test").Success);
    }

    [Fact]
    public void Le_dessin_est_relu_sur_plusieurs_lignes()
    {
        string[] program = ["10 MODE 0", .. SpriteDesign.Lines(1000, 3, Square(16, 'a')), "1010 END"];

        var read = SpriteDesign.Read(program, 1);

        Assert.NotNull(read);
        Assert.Equal((1000, 3), (read!.Value.Number, read.Value.Sprite));
        Assert.Equal(Square(16, 'A'), read.Value.Rows);
        Assert.Null(SpriteDesign.Read(program, 0));            // pas une ligne DEFSPR
    }

    [Fact]
    public void Un_dessin_de_largeurs_differentes_n_est_pas_relu()
    {
        Assert.Null(SpriteDesign.Read(["10 DEFSPR 1,\"11\",\"111\""], 0));
    }

    [Fact]
    public void Decaler_retourner_changer_de_taille()
    {
        List<string> rows = ["1.", ".."];

        Assert.Equal(new[] { ".1", ".." }, SpriteDesign.Shift(rows, 1, 0));
        Assert.Equal(new[] { "..", "1." }, SpriteDesign.Shift(rows, 0, 1));
        Assert.Equal(new[] { "..", ".." }, SpriteDesign.Shift(rows, -1, 0));
        Assert.Equal(new[] { ".1", ".." }, SpriteDesign.Mirror(rows, true));
        Assert.Equal(new[] { "..", "1." }, SpriteDesign.Mirror(rows, false));
        Assert.Equal(new[] { "1..", "...", "..." }, SpriteDesign.Resize(rows, 3, 3));
        Assert.Equal(new[] { "1" }, SpriteDesign.Resize(rows, 1, 1));
    }

    [Theory]
    [InlineData(0, 16)]
    [InlineData(1, 4)]
    [InlineData(2, 2)]
    public void Les_stylos_du_MODE(int mode, int pens)
    {
        Assert.Equal(pens, SpriteDesign.Pens(mode));
    }
}
