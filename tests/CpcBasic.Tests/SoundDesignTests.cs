// Copyright (C) 2026 RetroPoke
// Ce programme est un logiciel libre : vous pouvez le redistribuer et/ou le modifier
// selon les termes de la licence publique générale GNU, version 3.
// Il est distribué sans aucune garantie. Voir le fichier LICENSE.

using CpcBasic.Core;
using CpcBasic.Core.Editing;
using Xunit;

namespace CpcBasic.Tests;

/// <summary>D262 : éditeur de bruitages, étape 1 (SOUND seul).</summary>
public class SoundDesignTests
{
    [Theory]
    [InlineData(0, 0, 478)]     // do du milieu, comme le tableau du manuel du CPC
    [InlineData(9, 0, 284)]     // la à 440 Hz
    [InlineData(9, 1, 142)]
    [InlineData(0, -3, 3822)]
    public void Les_notes_ont_les_periodes_du_manuel_du_CPC(int note, int octave, int period) =>
        Assert.Equal(period, SoundDesign.PeriodOf(note, octave));

    [Fact]
    public void La_note_d_une_periode_est_retrouvee()
    {
        Assert.Equal("Do octave 0", SoundDesign.NoteOf(478));
        Assert.Equal("La octave 0", SoundDesign.NoteOf(284));
        Assert.Equal("", SoundDesign.NoteOf(0));
    }

    [Fact]
    public void La_ligne_SOUND_est_ecrite_et_le_compilateur_l_accepte()
    {
        string simple = SoundDesign.Line(1000, new SoundSettings(1, 478, 50, 12, 0));
        string noisy = SoundDesign.Line(1010, new SoundSettings(3, 0, 30, 15, 15));

        Assert.Equal("1000 SOUND 1,478,50,12", simple);
        Assert.Equal("1010 SOUND 3,0,30,15,0,0,15", noisy);
        Assert.True(Compiler.CompileToDisk(simple + "\n" + noisy, "test").Success);
    }

    [Fact]
    public void Une_ligne_SOUND_est_relue_avec_les_valeurs_du_CPC_quand_elles_manquent()
    {
        Assert.Equal((100, new SoundSettings(2, 239, 20, 12, 0)), SoundDesign.Read("100 SOUND 2,239"));
        Assert.Equal((110, new SoundSettings(1, 0, 30, 15, 15)), SoundDesign.Read("110 sound 1, 0, 30, 15, 0, 0, 15"));
        Assert.Null(SoundDesign.Read("120 SOUND 1,478,0,12,1"));       // avec ENV : pas encore dans l'éditeur
        Assert.Null(SoundDesign.Read("130 PRINT 1"));
        Assert.Null(SoundDesign.Read("140 SOUND 1,5000"));
    }

    [Fact]
    public void Les_valeurs_fausses_sont_signalees()
    {
        Assert.NotNull(SoundDesign.Check(new SoundSettings(0, 478, 50, 12, 0)));
        Assert.NotNull(SoundDesign.Check(new SoundSettings(1, 4096, 50, 12, 0)));
        Assert.NotNull(SoundDesign.Check(new SoundSettings(1, 478, 50, 16, 0)));
        Assert.NotNull(SoundDesign.Check(new SoundSettings(1, 478, 50, 12, 32)));
        Assert.Null(SoundDesign.Check(new SoundSettings(7, 0, -3, 0, 31)));
    }

    [Fact]
    public void La_duree_du_son_suit_le_CPC()
    {
        Assert.Equal(50, SoundDesign.LengthOf(new SoundSettings(1, 478, 50, 12, 0)));
        Assert.Equal(200, SoundDesign.LengthOf(new SoundSettings(1, 478, 0, 12, 0)));
        Assert.Equal(600, SoundDesign.LengthOf(new SoundSettings(1, 478, -3, 12, 0)));
        Assert.Equal(SoundDesign.SampleRate / 2, SoundDesign.Render(new SoundSettings(1, 478, 50, 12, 0)).Length);
        Assert.Equal(SoundDesign.SampleRate * 10, SoundDesign.Render(new SoundSettings(1, 478, 2000, 12, 0)).Length);
    }

    [Fact]
    public void Le_do_du_milieu_vibre_261_fois_par_seconde()
    {
        float[] s = SoundDesign.Render(new SoundSettings(1, 478, 100, 12, 0));
        int cycles = 0;
        for (int i = 1; i < s.Length; i++)
            if (s[i - 1] < 0 && s[i] >= 0)
                cycles++;

        Assert.InRange(cycles, 258, 264);
    }

    [Fact]
    public void Volume_zero_ou_ni_note_ni_bruit_donne_le_silence()
    {
        Assert.All(SoundDesign.Render(new SoundSettings(1, 478, 20, 0, 0)), v => Assert.Equal(0f, v));
        Assert.All(SoundDesign.Render(new SoundSettings(1, 0, 20, 15, 0)), v => Assert.Equal(0f, v));
        Assert.Contains(SoundDesign.Render(new SoundSettings(1, 0, 20, 15, 15)), v => v != 0f);
    }

    [Fact]
    public void Le_fichier_WAV_est_correct()
    {
        byte[] wav = SoundDesign.Wav(SoundDesign.Render(new SoundSettings(1, 478, 10, 12, 0)));

        Assert.Equal("RIFF", System.Text.Encoding.ASCII.GetString(wav, 0, 4));
        Assert.Equal("WAVE", System.Text.Encoding.ASCII.GetString(wav, 8, 4));
        Assert.Equal(44 + SoundDesign.SampleRate / 10 * 2, wav.Length);
    }
}
