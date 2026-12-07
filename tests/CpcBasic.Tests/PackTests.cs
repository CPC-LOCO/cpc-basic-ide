// Copyright (C) 2026 RetroPoke
// Ce programme est un logiciel libre : vous pouvez le redistribuer et/ou le modifier
// selon les termes de la licence publique générale GNU, version 3.
// Il est distribué sans aucune garantie. Voir le fichier LICENSE.

using System.Collections.Generic;
using System.Linq;
using CpcBasic.Core.Codegen;
using CpcBasic.Core.Language;
using CpcBasic.Core.Output;
using Xunit;

namespace CpcBasic.Tests;

/// <summary>
/// D267 : PACK et UNPACK (demande de l'utilisateur, d'après son compacteur ZIP / DEZIP de 2020). Le module Z80 doit
/// écrire exactement ce qu'écrit la référence ScreenPack, et UNPACK doit remettre l'écran tel qu'il était.
/// </summary>
public class PackTests
{
    // Un dessin en deux couleurs : fond vide, des boîtes (traits verticaux), une bande pleine, quelques octets épars,
    // et des octets &FF (le jeton ne doit pas être &FF ici : il est utilisé)
    static byte[] Drawing()
    {
        var memory = new byte[0x10000];
        for (int y = 0; y < 200; y++)
        {
            int line = 0xC000 + (y >> 3) * 80 + (y & 7) * 0x800;
            if (y is >= 20 and < 60)
            {
                memory[line + 10] = 0x88;                        // côtés d'une boîte
                memory[line + 30] = 0x11;
            }
            if (y is 20 or 59)
                for (int x = 10; x <= 30; x++)
                    memory[line + x] = 0xFF;                     // haut et bas de la boîte
            if (y is >= 100 and < 110)
                for (int x = 0; x < 80; x++)
                    memory[line + x] = 0xF0;                     // une bande
            if (y % 17 == 3)
                memory[line + (y * 7) % 80] = (byte)(y + 1);     // des points épars
        }
        return memory;
    }

    static MiniZ80 Run(string source, byte[]? memory = null, byte mode = 1, Dictionary<string, byte[]>? files = null)
    {
        AnalysisResult analysis = BasicAnalyzer.Analyze(source);
        Assert.False(analysis.HasErrors, string.Join(" / ", analysis.Diagnostics.Select(d => d.Message)));
        GeneratedProgram program = CodeGenerator.Generate(analysis.Program, 0x4000);
        var cpu = new MiniZ80 { WindowWidth = 80, ScreenMode = mode };
        if (memory is not null)
            memory.AsSpan(0xC000).CopyTo(cpu.Memory.AsSpan(0xC000));
        foreach ((string name, byte[] content) in files ?? new Dictionary<string, byte[]>())
        {
            cpu.Files[name] = content.ToList();
            cpu.FileHeaders[name] = (2, 0);
        }
        cpu.Load(program.Code, 0x4000);
        cpu.Memory[0xBB18] = 0xC9;
        cpu.Call(0x4000);
        return cpu;
    }

    static byte[] Screen(byte[] memory) => memory[0xC000..0x10000];

    [Fact]
    public void La_reference_remet_l_ecran_tel_qu_il_etait()
    {
        byte[] drawing = Drawing();
        byte[] packed = ScreenPack.Pack(drawing, ScreenPack.Full(0xC000));
        var restored = new byte[0x10000];

        Assert.True(ScreenPack.Unpack(packed, restored));
        for (int y = 0; y < 200; y++)
        {
            int line = 0xC000 + (y >> 3) * 80 + (y & 7) * 0x800;
            Assert.Equal(drawing[line..(line + 80)], restored[line..(line + 80)]);
        }
        Assert.True(packed.Length < 1200, $"{packed.Length} octets");
        Assert.NotEqual(0xFF, ScreenPack.TokenOf(packed));       // le jeton : un octet que le dessin n'utilise pas
    }

    [Fact]
    public void Un_ecran_vide_tient_en_quelques_centaines_d_octets()
    {
        byte[] packed = ScreenPack.Pack(new byte[0x10000], ScreenPack.Full(0xC000));

        Assert.True(packed.Length < 300, $"{packed.Length} octets");
    }

    [Fact]
    public void PACK_ecrit_comme_la_reference()
    {
        byte[] drawing = Drawing();

        MiniZ80 cpu = Run("10 PACK \"FOND.CMP\",&C000", drawing);

        Assert.Equal(ScreenPack.Pack(drawing, ScreenPack.Full(0xC000)), cpu.Files["FOND.CMP"]);
        Assert.Equal((byte)2, cpu.FileHeaders["FOND.CMP"].Type);   // binaire : un &1A ne finit pas la lecture
    }

    [Fact]
    public void UNPACK_remet_l_ecran()
    {
        byte[] drawing = Drawing();
        byte[] packed = ScreenPack.Pack(drawing, ScreenPack.Full(0xC000));

        MiniZ80 cpu = Run("10 UNPACK \"FOND.CMP\"", files: new() { ["FOND.CMP"] = packed });

        var expected = new byte[0x10000];
        ScreenPack.Unpack(packed, expected);
        Assert.Equal(Screen(expected), Screen(cpu.Memory));
    }

    [Fact]
    public void PACK_puis_UNPACK_dans_le_meme_programme()
    {
        byte[] drawing = Drawing();

        // le rectangle est remis dans un autre « écran » (en &8000) : on voit qu'il vient bien du fichier
        MiniZ80 cpu = Run("10 PACK \"F\",&C000,36,16,100,50\n20 UNPACK \"F\",&8000", drawing);

        for (int y = 16; y < 66; y++)
        {
            int offset = (y >> 3) * 80 + (y & 7) * 0x800 + 9;
            Assert.Equal(drawing[(0xC000 + offset)..(0xC000 + offset + 25)], cpu.Memory[(0x8000 + offset)..(0x8000 + offset + 25)]);
        }
    }

    [Theory]
    [InlineData(1, 8, 16, 40, 10)]
    [InlineData(0, 3, 0, 17, 200)]
    [InlineData(2, 0, 199, 640, 1)]
    public void Un_rectangle_de_l_ecran(byte mode, int x, int y, int width, int height)
    {
        byte[] drawing = Drawing();

        MiniZ80 cpu = Run($"10 PACK \"R\",&C000,{x},{y},{width},{height}", drawing, mode);

        ScreenPack.Area area = ScreenPack.Rectangle(0xC000, mode, x, y, width, height)!;
        Assert.Equal(ScreenPack.Pack(drawing, area), cpu.Files["R"]);
    }

    [Fact]
    public void Un_rectangle_revient_a_sa_place_ou_dans_un_autre_ecran()
    {
        byte[] drawing = Drawing();
        byte[] packed = ScreenPack.Pack(drawing, ScreenPack.Rectangle(0xC000, 1, 36, 16, 100, 50)!);

        MiniZ80 here = Run("10 UNPACK \"R\"", files: new() { ["R"] = packed });
        MiniZ80 there = Run("10 UNPACK \"R\",&8000", files: new() { ["R"] = packed });

        var expected = new byte[0x10000];
        ScreenPack.Unpack(packed, expected);
        Assert.Equal(Screen(expected), Screen(here.Memory));
        Assert.Equal(drawing[0xC000 + 2 * 80 + 9], here.Memory[0xC000 + 2 * 80 + 9]);
        ScreenPack.Unpack(packed, expected, 0x8000);
        Assert.Equal(expected[0x8000 + 2 * 80 + 9], there.Memory[0x8000 + 2 * 80 + 9]);
        Assert.Equal(drawing[0xC000 + 2 * 80 + 9], there.Memory[0x8000 + 2 * 80 + 9]);
    }

    [Fact]
    public void Un_morceau_de_memoire()
    {
        var memory = new byte[0x10000];
        for (int i = 0; i < 300; i++)
            memory[0xC100 + i] = (byte)(i / 7);

        MiniZ80 cpu = Run("10 PACK \"M\",&C100,300\n20 FOR A=&C100 TO &C100+299:POKE A,0:NEXT\n30 UNPACK \"M\",&C400", memory);

        Assert.Equal(ScreenPack.Pack(memory, ScreenPack.Block(0xC100, 300)), cpu.Files["M"]);
        Assert.Equal(memory[0xC100..(0xC100 + 300)], cpu.Memory[0xC400..(0xC400 + 300)]);
    }

    [Fact]
    public void Aucun_octet_du_fichier_ne_vaut_1A()
    {
        // D269 : AMSDOS prend &1A pour la fin du fichier ; une image pleine de &1A, des suites de 26 octets pareils,
        // des lignes pareilles sur 26 octets, une largeur de 26 : le fichier n'en contient jamais
        var memory = new byte[0x10000];
        for (int y = 0; y < 200; y++)
        {
            int line = 0xC000 + (y >> 3) * 80 + (y & 7) * 0x800;
            for (int x = 0; x < 26; x++)
                memory[line + x] = 0x1A;
            for (int x = 30; x < 56; x++)
                memory[line + x] = (byte)(y % 3 == 0 ? 0x55 : x);
            memory[line + 60] = (byte)y;
        }
        foreach (ScreenPack.Area area in new[] { ScreenPack.Full(0xC000), ScreenPack.Rectangle(0xC000, 1, 0, 26, 104, 26)!,
                                                 ScreenPack.Block(0xC01A, 0x1A1A) })
        {
            byte[] packed = ScreenPack.Pack(memory, area);
            Assert.DoesNotContain((byte)0x1A, packed);
            var restored = new byte[0x10000];
            Assert.True(ScreenPack.Unpack(packed, restored));
            Assert.Equal(ScreenPack.Pack(restored, area), packed);   // même zone, même contenu
        }

        MiniZ80 cpu = Run("10 PACK \"F\",&C000", memory);
        Assert.Equal(ScreenPack.Pack(memory, ScreenPack.Full(0xC000)), cpu.Files["F"]);
        MiniZ80 back = Run("10 UNPACK \"F\"", files: new() { ["F"] = cpu.Files["F"].ToArray() });
        var expected = new byte[0x10000];
        ScreenPack.Unpack(cpu.Files["F"].ToArray(), expected);
        Assert.Equal(Screen(expected), Screen(back.Memory));
        Assert.Equal(memory[0xC000..0xC050], back.Memory[0xC000..0xC050]);
    }

    [Theory]
    [InlineData("10 PACK \"R\",&C000,300,0,40,10", "Improper argument in 10\r\n")]     // MODE 1 : 320 points de large
    [InlineData("10 PACK \"R\",&C000,0,190,40,11", "Improper argument in 10\r\n")]
    [InlineData("10 PACK \"R\",&C000,0,0,0,10", "Improper argument in 10\r\n")]
    [InlineData("10 PACK \"M\",&8000,0", "Improper argument in 10\r\n")]
    [InlineData("10 SAVE \"B\",B,&C000,16:UNPACK \"B\"", "File type error in 10\r\n")]
    public void Erreurs(string source, string expected)
    {
        Assert.Equal(expected, Run(source).Output.ToString());
    }

    [Theory]
    [InlineData(1, 100, 40)]
    [InlineData(0, 6, 150)]
    public void UNPACK_avec_x_et_y_pose_l_image_ailleurs(byte mode, int x, int y)
    {
        byte[] drawing = Drawing();
        byte[] packed = ScreenPack.Pack(drawing, ScreenPack.Rectangle(0xC000, mode, 36, 16, 100, 50)!);

        MiniZ80 cpu = Run($"10 UNPACK \"R\",&C000,{x},{y}", mode: mode, files: new() { ["R"] = packed });

        var expected = new byte[0x10000];
        Assert.True(ScreenPack.Unpack(packed, expected, 0xC000, x, y, mode));
        Assert.Equal(Screen(expected), Screen(cpu.Memory));
        int left = x >> (mode + 1);
        int line = 0xC000 + (y >> 3) * 80 + (y & 7) * 0x800 + left;
        int from = 0xC000 + 2 * 80 + (36 >> (mode + 1));
        Assert.Equal(drawing[from..(from + 5)], cpu.Memory[line..(line + 5)]);
    }

    [Theory]
    [InlineData("10 UNPACK \"R\",&C000,300,0")]          // trop à droite
    [InlineData("10 UNPACK \"R\",&C000,0,180")]          // trop bas
    [InlineData("10 UNPACK \"M\",&C000,0,0")]            // un morceau de mémoire n'a pas de x, y
    public void UNPACK_x_y_hors_de_l_ecran(string source)
    {
        byte[] drawing = Drawing();
        var files = new Dictionary<string, byte[]>
        {
            ["R"] = ScreenPack.Pack(drawing, ScreenPack.Rectangle(0xC000, 1, 36, 16, 100, 50)!),
            ["M"] = ScreenPack.Pack(drawing, ScreenPack.Block(0xC000, 100))
        };

        Assert.Equal("Improper argument in 10\r\n", Run(source, files: files).Output.ToString());
    }

    [Theory]
    [InlineData("10 PACK \"F\"", DiagnosticCode.WrongArgumentCount)]
    [InlineData("10 PACK \"F\",&C000,1,2", DiagnosticCode.WrongArgumentCount)]
    [InlineData("10 PACK \"F\",&C000,1,2,3,4,5", DiagnosticCode.WrongArgumentCount)]
    [InlineData("10 UNPACK \"F\",1,2", DiagnosticCode.WrongArgumentCount)]
    [InlineData("10 UNPACK \"F\",1,2,3,4", DiagnosticCode.WrongArgumentCount)]
    [InlineData("10 PACK 5,&C000", DiagnosticCode.TypeMismatch)]
    public void Ecritures_refusees(string source, DiagnosticCode code)
    {
        Assert.Contains(BasicAnalyzer.Analyze(source).Diagnostics, d => d.Code == code);
    }

    [Fact]
    public void PACK_et_UNPACK_sont_des_mots_reserves()
    {
        Assert.True(BasicAnalyzer.Analyze("10 PACK=1").HasErrors);
        Assert.True(BasicAnalyzer.Analyze("10 UNPACK=1").HasErrors);
    }
}
