// Copyright (C) 2026 RetroPoke
// Ce programme est un logiciel libre : vous pouvez le redistribuer et/ou le modifier
// selon les termes de la licence publique générale GNU, version 3.
// Il est distribué sans aucune garantie. Voir le fichier LICENSE.

using CpcBasic.Core;
using CpcBasic.Core.Editing;
using Xunit;

namespace CpcBasic.Tests;

/// <summary>D262 : éditeur de bruitages, étape 1 (SOUND) ; D263 : étape 2 (ENV) ; D264 : étape 3 (ENT) ; D265 : étape 4 (bruitage de plusieurs sons).</summary>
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
    public void SOUND_1_478_vibre_131_fois_par_seconde_comme_le_vrai_CPC()
    {
        float[] s = SoundDesign.Render(new SoundSettings(1, 478, 100, 12, 0));
        int cycles = 0;
        for (int i = 1; i < s.Length; i++)
            if (s[i - 1] < 0 && s[i] >= 0)
                cycles++;

        Assert.InRange(cycles, 129, 133);              // 62500 / 478 (le manuel annonce 261 Hz : une octave de trop)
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
    // ---------- D263 : ENV ----------

    static SoundSettings WithEnv(int volume, int duration, params EnvSection[] parts) =>
        new(1, 478, duration, volume, 0, 1, parts);

    [Fact]
    public void Un_son_qui_s_eteint_baisse_d_un_pas_tous_les_4_centiemes()
    {
        int[] v = SoundDesign.Volumes(WithEnv(15, 0, new EnvSection(15, -1, 4)));

        Assert.Equal(60, v.Length);                              // durée 0 : celle de l'enveloppe
        Assert.Equal(new[] { 14, 14, 14, 14, 13 }, v[..5]);      // le premier pas est fait tout de suite
        Assert.Equal(0, v[^1]);
    }

    [Fact]
    public void Une_duree_plus_longue_que_l_enveloppe_garde_le_dernier_volume()
    {
        int[] v = SoundDesign.Volumes(WithEnv(0, 100, new EnvSection(5, 2, 2)));

        Assert.Equal(100, v.Length);
        Assert.Equal(10, v[9]);
        Assert.All(v[10..], x => Assert.Equal(10, x));
    }

    [Fact]
    public void Une_duree_negative_repete_l_enveloppe_sans_remettre_le_volume_de_depart()
    {
        int[] v = SoundDesign.Volumes(WithEnv(12, -2, new EnvSection(1, -4, 5), new EnvSection(1, 4, 5)));

        Assert.Equal(20, v.Length);
        Assert.Equal(new[] { 8, 12, 8, 12 }, new[] { v[0], v[5], v[10], v[15] });
        int[] up = SoundDesign.Volumes(WithEnv(0, -2, new EnvSection(3, 1, 1)));
        Assert.Equal(new[] { 1, 2, 3, 4, 5, 6 }, up);
    }

    [Fact]
    public void Le_volume_tourne_modulo_16_et_zero_pas_donne_le_volume_tel_quel()
    {
        Assert.Equal(new[] { 0, 1 }, SoundDesign.Volumes(WithEnv(15, 0, new EnvSection(2, 1, 1))));
        int[] v = SoundDesign.Volumes(WithEnv(15, 0, new EnvSection(0, 7, 10), new EnvSection(1, 1, 1)));
        Assert.Equal(11, v.Length);
        Assert.Equal(7, v[0]);
        Assert.Equal(8, v[10]);
        Assert.Equal(256, SoundDesign.EnvelopeLength(WithEnv(15, 0, new EnvSection(1, 0, 0))));   // durée 0 = 256
    }

    [Fact]
    public void Les_lignes_ENV_et_SOUND_sont_ecrites_et_le_compilateur_les_accepte()
    {
        IReadOnlyList<string> lines = SoundDesign.Lines(1000, WithEnv(0, 0, new EnvSection(15, 1, 1), new EnvSection(15, -1, 4)));
        string noisy = SoundDesign.Line(1010, new SoundSettings(1, 0, 0, 15, 10, 2, [new EnvSection(15, -1, 2)]));

        Assert.Equal(new[] { "1000 ENV 1,15,1,1,15,-1,4", "1001 SOUND 1,478,0,0,1" }, lines);
        Assert.Equal("1010 SOUND 1,0,0,15,2,0,10", noisy);
        Assert.True(Compiler.CompileToDisk(string.Join("\n", lines) + "\n1005 ENV 2,15,-1,2\n" + noisy, "test").Success);
    }

    [Fact]
    public void Une_ligne_SOUND_avec_ENV_est_relue_avec_son_enveloppe()
    {
        const string program = "10 ENV 1,15,1,4\n20 SOUND 1,478,0,0,1\n30 ENV 2,3,-5,1";

        (int number, SoundSettings sound) = SoundDesign.Read("20 SOUND 1,478,0,0,1", program)!.Value;
        Assert.Equal(20, number);
        Assert.Equal(1, sound.EnvNumber);
        Assert.Equal(new[] { new EnvSection(15, 1, 4) }, sound.Envelope);
        Assert.Null(SoundDesign.Read("40 SOUND 1,478,0,0,3", program));   // ENV 3 n'est pas dans le programme
        Assert.Null(SoundDesign.Read("50 SOUND 1,478,0,0,1,1", program)); // avec ENT : pas encore
    }

    [Fact]
    public void Une_enveloppe_fausse_est_signalee()
    {
        Assert.NotNull(SoundDesign.Check(new SoundSettings(1, 478, 0, 0, 0, 16, [new EnvSection(1, 1, 1)])));
        Assert.NotNull(SoundDesign.Check(new SoundSettings(1, 478, 0, 0, 0, 1, [])));
        Assert.NotNull(SoundDesign.Check(WithEnv(0, 0, new EnvSection(128, 1, 1))));
        Assert.NotNull(SoundDesign.Check(WithEnv(0, 0, new EnvSection(1, 128, 1))));
        Assert.NotNull(SoundDesign.Check(WithEnv(0, 0, new EnvSection(1, 1, 256))));
        Assert.NotNull(SoundDesign.Check(WithEnv(0, 0, Enumerable.Repeat(new EnvSection(1, 1, 1), 6).ToArray())));
    }

    [Fact]
    public void Le_son_suit_le_volume_de_l_enveloppe()
    {
        float[] s = SoundDesign.Render(WithEnv(0, 0, new EnvSection(15, 1, 4)));
        float Loudest(int from, int to) => s[from..to].Max(x => Math.Abs(x));

        Assert.Equal(60 * SoundDesign.SampleRate / 100, s.Length);
        Assert.True(Loudest(0, 2000) < Loudest(s.Length - 3000, s.Length - 300));
    }
    // ---------- D264 : ENT ----------

    static SoundSettings WithEnt(int period, int duration, bool repeat, params EntSection[] parts) =>
        new(1, period, duration, 12, 0, EntNumber: 1, Tone: parts, EntRepeat: repeat);

    [Fact]
    public void La_periode_change_a_chaque_pas_puis_la_derniere_reste()
    {
        int[] p = SoundDesign.Periods(WithEnt(478, 10, false, new EntSection(3, -10, 2)));

        Assert.Equal(new[] { 468, 468, 458, 458, 448, 448, 448, 448, 448, 448 }, p);
    }

    [Fact]
    public void Une_enveloppe_de_ton_qui_se_repete_continue_sans_revenir_a_la_periode_de_depart()
    {
        Assert.Equal(new[] { 479, 480, 481, 482, 483, 484 }, SoundDesign.Periods(WithEnt(478, 6, true, new EntSection(2, 1, 1))));
        Assert.Equal(new[] { 479, 480, 480, 480 }, SoundDesign.Periods(WithEnt(478, 4, false, new EntSection(2, 1, 1))));
    }

    [Fact]
    public void La_periode_tourne_modulo_4096_et_zero_pas_ne_change_rien()
    {
        Assert.Equal(4091, SoundDesign.Periods(WithEnt(5, 2, false, new EntSection(1, -10, 1)))[0]);
        Assert.Equal(new[] { 478, 478, 478, 488 }, SoundDesign.Periods(WithEnt(478, 4, false, new EntSection(0, 99, 3), new EntSection(1, 10, 1))));
    }

    [Fact]
    public void Les_lignes_ENV_ENT_et_SOUND_se_suivent_et_le_compilateur_les_accepte()
    {
        var both = new SoundSettings(1, 200, 0, 0, 0, 1, [new EnvSection(15, 1, 2)], 2, [new EntSection(20, -5, 2), new EntSection(20, 5, 2)], true);
        IReadOnlyList<string> lines = SoundDesign.Lines(1000, both);
        string noisy = SoundDesign.Line(1010, new SoundSettings(1, 200, 100, 12, 5, 0, null, 2, [new EntSection(20, -5, 2)]));

        Assert.Equal(new[] { "1000 ENV 1,15,1,2", "1001 ENT -2,20,-5,2,20,5,2", "1002 SOUND 1,200,0,0,1,2" }, lines);
        Assert.Equal(new[] { "1000 ENT 1,50,-4,1", "1001 SOUND 1,478,50,12,0,1" },
                     SoundDesign.Lines(1000, WithEnt(478, 50, false, new EntSection(50, -4, 1))));
        Assert.Equal("1010 SOUND 1,200,100,12,0,2,5", noisy);
        Assert.True(Compiler.CompileToDisk(string.Join("\n", lines) + "\n" + noisy, "test").Success);
    }

    [Fact]
    public void Une_ligne_SOUND_avec_ENT_est_relue_avec_son_enveloppe_de_ton()
    {
        const string program = "10 ENT -2,20,-5,2,20,5,2\n20 ENV 1,15,-1,4\n30 SOUND 1,200,0,15,1,2";

        (int number, SoundSettings sound) = SoundDesign.Read("30 SOUND 1,200,0,15,1,2", program)!.Value;
        Assert.Equal(30, number);
        Assert.Equal(2, sound.EntNumber);
        Assert.True(sound.EntRepeat);
        Assert.Equal(new[] { new EntSection(20, -5, 2), new EntSection(20, 5, 2) }, sound.Tone);
        Assert.Equal(1, sound.EnvNumber);
        Assert.Null(SoundDesign.Read("40 SOUND 1,200,0,15,0,3", program));   // ENT 3 n'est pas dans le programme
    }

    [Fact]
    public void Une_enveloppe_de_ton_fausse_est_signalee()
    {
        Assert.NotNull(SoundDesign.Check(new SoundSettings(1, 478, 0, 12, 0, 0, null, 16, [new EntSection(1, 1, 1)])));
        Assert.NotNull(SoundDesign.Check(WithEnt(478, 0, false, new EntSection(240, 1, 1))));
        Assert.NotNull(SoundDesign.Check(WithEnt(478, 0, false, new EntSection(1, -129, 1))));
        Assert.Null(SoundDesign.Check(WithEnt(478, 0, false, new EntSection(239, -128, 255))));
    }

    [Fact]
    public void Le_son_monte_quand_la_periode_baisse()
    {
        float[] s = SoundDesign.Render(WithEnt(478, 100, false, new EntSection(2, -120, 50)));
        int Cycles(int from, int to)
        {
            int n = 0;
            for (int i = from + 1; i < to; i++)
                if (s[i - 1] < 0 && s[i] >= 0)
                    n++;
            return n;
        }
        int half = s.Length / 2;

        Assert.InRange(Cycles(0, half), 84, 90);                 // période 358 : 175 Hz pendant une demi-seconde
        Assert.InRange(Cycles(half, s.Length), 128, 134);        // période 238 : 263 Hz
    }
    // ---------- D265 : bruitage de plusieurs sons ----------

    static SoundSettings Tone(int channels, int duration) => new(channels, 478, duration, 12, 0);

    [Fact]
    public void Sur_un_canal_les_sons_se_suivent_sur_deux_canaux_ils_jouent_ensemble()
    {
        Assert.Equal(new[] { (0, 50), (50, 30) }, SoundDesign.Schedule([Tone(1, 50), Tone(1, 30)]));
        Assert.Equal(new[] { (0, 50), (0, 30) }, SoundDesign.Schedule([Tone(1, 50), Tone(2, 30)]));
        Assert.Equal(80, SoundDesign.TotalLength([Tone(1, 50), Tone(1, 30)]));
    }

    [Fact]
    public void Un_son_sur_deux_canaux_attend_qu_ils_soient_libres_tous_les_deux()
    {
        IReadOnlyList<(int Start, int Length)> plan = SoundDesign.Schedule([Tone(1, 50), Tone(2, 20), Tone(3, 10), Tone(2, 5)]);

        Assert.Equal(new[] { (0, 50), (0, 20), (50, 10), (60, 5) }, plan);
    }

    [Fact]
    public void Le_bruitage_dure_jusqu_a_la_fin_du_dernier_son()
    {
        float[] s = SoundDesign.RenderMany([Tone(1, 50), Tone(1, 30), new SoundSettings(2, 0, 20, 15, 10)]);

        Assert.Equal(80 * SoundDesign.SampleRate / 100, s.Length);
        Assert.Contains(s[(int)(0.7 * SoundDesign.SampleRate)..(int)(0.75 * SoundDesign.SampleRate)], v => v != 0f);
    }

    [Fact]
    public void Les_lignes_du_bruitage_ecrivent_chaque_enveloppe_une_seule_fois()
    {
        EnvSection[] fade = [new(15, -1, 2)];
        var boom = new SoundSettings(1, 0, 0, 15, 20, 1, fade);
        var fall = new SoundSettings(2, 300, 0, 15, 0, 1, fade, 1, [new EntSection(30, 10, 1)]);
        var again = new SoundSettings(1, 0, 0, 15, 25, 1, fade);
        IReadOnlyList<SoundSettings> effect = [boom, fall, again];

        IReadOnlyList<string> lines = SoundDesign.LinesMany(100, effect);

        Assert.Null(SoundDesign.CheckMany(effect));
        Assert.Equal(new[] { "100 ENV 1,15,-1,2", "101 ENT 1,30,10,1", "102 SOUND 1,0,0,15,1,0,20",
                             "103 SOUND 2,300,0,15,1,1", "104 SOUND 1,0,0,15,1,0,25" }, lines);
        Assert.True(Compiler.CompileToDisk(string.Join("\n", lines), "test").Success);
    }

    [Fact]
    public void Deux_sons_qui_donnent_des_parties_differentes_au_meme_numero_sont_signales()
    {
        var a = new SoundSettings(1, 478, 0, 15, 0, 1, [new EnvSection(15, -1, 2)]);
        var b = new SoundSettings(1, 478, 0, 0, 0, 1, [new EnvSection(15, 1, 2)]);

        Assert.NotNull(SoundDesign.CheckMany([a, b]));
        Assert.Null(SoundDesign.CheckMany([a, b with { EnvNumber = 2 }]));
        Assert.NotNull(SoundDesign.CheckMany(Enumerable.Repeat(Tone(1, 10), 13).ToList()));
    }
}
