// Copyright (C) 2026 RetroPoke
// Ce programme est un logiciel libre : vous pouvez le redistribuer et/ou le modifier
// selon les termes de la licence publique générale GNU, version 3.
// Il est distribué sans aucune garantie. Voir le fichier LICENSE.

using CpcBasic.Core;
using CpcBasic.Core.Codegen;
using CpcBasic.Core.Language;
using Xunit;

namespace CpcBasic.Tests;

/// <summary>
/// D232 : SCROLL x, y, largeur, hauteur, dx, dy [, boucle]. Les résultats sont comparés à un modèle point par point :
/// chaque point (x, y) de la zone prend le point (x - dx, y - dy), ou le papier (boucle 0), ou celui qui revient de
/// l'autre côté (boucle 1). examples\scroll.bas.
/// </summary>
public class ScrollTests
{
    static int Address(int xByte, int y) => 0xC000 + (y & 7) * 0x800 + (y >> 3) * 80 + xByte;

    static int PixelsPerByte(int mode) => mode switch { 0 => 2, 1 => 4, _ => 8 };

    // stylo du point k d'un octet (une façon de ranger les bits, la même pour lire et écrire)
    static int[] Bits(int mode, int k) => mode switch
    {
        0 => [7 - k, 5 - k, 3 - k, 1 - k],
        1 => [7 - k, 3 - k],
        _ => [7 - k]
    };

    static int GetPixel(byte b, int mode, int k) => Bits(mode, k).Select((bit, i) => ((b >> bit) & 1) << i).Sum();

    static byte SetPixel(byte b, int mode, int k, int pen)
    {
        int[] bits = Bits(mode, k);
        for (int i = 0; i < bits.Length; i++)
            b = (byte)((b & ~(1 << bits[i])) | (((pen >> i) & 1) << bits[i]));
        return b;
    }

    static string Row(Dictionary<int, byte> memory, int y) =>
        string.Join(" ", Enumerable.Range(2, 7).Select(x => memory[Address(x, y)].ToString("X2")));

    static string Row(MiniZ80 cpu, int y) =>
        string.Join(" ", Enumerable.Range(2, 7).Select(x => cpu.Memory[Address(x, y)].ToString("X2")));

    static MiniZ80 Run(string source, int mode, Action<MiniZ80>? prepare = null)
    {
        AnalysisResult analysis = BasicAnalyzer.Analyze(source);
        Assert.False(analysis.HasErrors, string.Join(" / ", analysis.Diagnostics.Select(d => d.Message)));
        GeneratedProgram program = CodeGenerator.Generate(analysis.Program, 0x4000);
        var cpu = new MiniZ80 { ScreenMode = (byte)mode, Clock = 1000, FlybackClock = 6 };
        cpu.Load(program.Code, 0x4000);
        cpu.Memory[0xBB18] = 0xC9;
        prepare?.Invoke(cpu);
        cpu.Call(0x4000);
        return cpu;
    }

    [Theory]
    [InlineData(1, 0, -1, 0)]
    [InlineData(1, 0, 3, 0)]
    [InlineData(1, -1, 0, 0)]
    [InlineData(1, 1, 0, 0)]
    [InlineData(1, -4, 0, 0)]
    [InlineData(1, 6, 0, 0)]
    [InlineData(1, -5, -2, 0)]
    [InlineData(1, -1, 0, 1)]
    [InlineData(1, 3, 0, 1)]
    [InlineData(1, -9, 5, 1)]
    [InlineData(1, 0, -7, 1)]
    [InlineData(1, 50, 0, 1)]              // plus que la largeur : modulo
    [InlineData(1, 0, 40, 0)]              // plus que la hauteur : tout est papier
    [InlineData(0, -1, 1, 0)]
    [InlineData(0, 3, -2, 1)]
    [InlineData(2, -1, 0, 1)]
    [InlineData(2, 13, 1, 0)]
    [InlineData(2, -7, 0, 0)]
    public void La_zone_defile_comme_le_modele(int mode, int dx, int dy, int loop)
    {
        int ppb = PixelsPerByte(mode);
        const int xByte = 3, nb = 5, y0 = 5, rows = 12;     // zone : 5 octets de large, 12 lignes (de 5 à 16)
        var random = new Random(mode * 1000 + dx * 37 + dy * 11 + loop);
        var before = new Dictionary<int, byte>();
        void Prepare(MiniZ80 cpu)
        {
            for (int y = 0; y < 24; y++)
                for (int x = 0; x < 12; x++)
                    before[Address(x, y)] = cpu.Memory[Address(x, y)] = (byte)random.Next(256);
        }

        MiniZ80 cpu = Run($"10 SCROLL {xByte * ppb},{y0},{nb * ppb},{rows},{dx},{dy},{loop}", mode, Prepare);

        int width = nb * ppb;
        for (int y = 0; y < 24; y++)
            for (int x = 0; x < 12; x++)
            {
                int address = Address(x, y);
                bool inside = x >= xByte && x < xByte + nb && y >= y0 && y < y0 + rows;
                if (!inside)
                {
                    Assert.True(before[address] == cpu.Memory[address], $"octet {x}, ligne {y} changé hors de la zone");
                    continue;
                }
                byte expected = 0;
                for (int k = 0; k < ppb; k++)
                {
                    int px = (x - xByte) * ppb + k, py = y - y0;
                    int sx = px - dx, sy = py - dy;
                    int pen;
                    if (loop == 1)
                    {
                        sx = ((sx % width) + width) % width;
                        sy = ((sy % rows) + rows) % rows;
                        pen = GetPixel(before[Address(xByte + sx / ppb, y0 + sy)], mode, sx % ppb);
                    }
                    else if (sx < 0 || sx >= width || sy < 0 || sy >= rows)
                        pen = 0;                                // le papier (0 au départ)
                    else
                        pen = GetPixel(before[Address(xByte + sx / ppb, y0 + sy)], mode, sx % ppb);
                    expected = SetPixel(expected, mode, k, pen);
                }
                Assert.True(expected == cpu.Memory[address], $"octet {x}, ligne {y} : {cpu.Memory[address]:X2} au lieu de {expected:X2} " +
                    $"(avant : {before[address]:X2}) ; lignes 5 et 6 avant : {Row(before, 5)} / {Row(before, 6)} ; après : " +
                    $"{Row(cpu, 5)} / {Row(cpu, 6)} ; ligne 16 après : {Row(cpu, 16)}");
            }
    }

    [Fact]
    public void La_bande_qui_apparait_prend_le_papier_graphique()
    {
        MiniZ80 cpu = Run("10 GRAPHICS PAPER 3:SCROLL 0,0,8,8,0,-1", 1);

        Assert.Equal(0xFF, cpu.Memory[Address(0, 7)]);          // papier 3 en MODE 1 : tous les bits à 1
        Assert.Equal(0xFF, cpu.Memory[Address(1, 7)]);
    }

    [Fact]
    public void Une_zone_hors_de_l_ecran_ne_change_rien()
    {
        MiniZ80 cpu = Run("10 SCROLL 400,0,10,10,1,0:SCROLL 0,250,10,10,1,0:SCROLL -50,-50,10,10,1,1", 1,
                          c => Array.Fill(c.Memory, (byte)0x5A, 0xC000, 0x4000));

        Assert.All(cpu.Memory[0xC000..0x10000], b => Assert.Equal(0x5A, b));
    }

    [Fact]
    public void Un_SCROLL_n_attend_que_s_il_a_deja_servi_pendant_l_image()
    {
        // deux SCROLL différents, deux tours : seul le premier du deuxième tour attend l'image suivante
        MiniZ80 cpu = Run("10 FOR I=1 TO 2:SCROLL 0,0,8,8,1,0:SCROLL 0,8,8,8,1,0:NEXT", 1);

        Assert.Equal(1, cpu.FirmwareCalls.Count(a => a == 0xBD19));
    }

    [Theory]
    [InlineData("10 SCROLL 0,0,8,8,1")]
    [InlineData("10 SCROLL 0,0,0,8,1,0")]
    [InlineData("10 SCROLL 0,0,8,201,1,0")]
    [InlineData("10 SCROLL 0,0,8,8,1,0,2")]
    public void Un_mauvais_SCROLL_est_refuse(string source)
    {
        Assert.NotEmpty(BasicAnalyzer.Analyze(source).Diagnostics);
    }

    [Fact]
    public void SCROLL_va_aussi_sur_la_cartouche()
    {
        CartridgeResult result = Compiler.CompileToCartridge("10 SCROLL 0,0,320,40,-1,0,1:GOTO 10");

        Assert.Empty(result.Diagnostics);
        Assert.NotNull(result.Cartridge);
    }
}
