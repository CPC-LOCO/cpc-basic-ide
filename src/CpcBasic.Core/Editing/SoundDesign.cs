// Copyright (C) 2026 RetroPoke
// Ce programme est un logiciel libre : vous pouvez le redistribuer et/ou le modifier
// selon les termes de la licence publique générale GNU, version 3.
// Il est distribué sans aucune garantie. Voir le fichier LICENSE.

using System.Text;
using System.Text.RegularExpressions;

namespace CpcBasic.Core.Editing;

/// <summary>Les valeurs d'une commande SOUND (D262) : canaux (1 = A, 2 = B, 4 = C, additionnés), période du son
/// (0 à 4095, 0 = pas de son musical), durée en centièmes de seconde (0 = 2 secondes, négative = répétée), volume
/// (0 à 15), bruit (0 à 31, 0 = sans bruit).</summary>
public sealed record SoundSettings(int Channels, int Period, int Duration, int Volume, int Noise);

/// <summary>
/// Éditeur de bruitages (D262, idée de l'utilisateur du 6 déc. 2026) : on règle un son, on l'écoute tout de suite sur
/// le PC (imitation de la puce sonore du CPC), puis la ligne SOUND est ajoutée au programme au numéro choisi.
/// Étape 1 : SOUND seul (pas encore ENV ni ENT).
/// </summary>
public static class SoundDesign
{
    public const int SampleRate = 44100;
    /// <summary>Fréquence d'un son de période p sur le CPC : 125000 / p (SOUND 1,478 : le do du milieu, 261 Hz).</summary>
    public const double ToneClock = 125000.0;
    /// <summary>Durée du son quand la durée vaut 0 et qu'il n'y a pas d'enveloppe : 2 secondes, comme le CPC.</summary>
    public const int DefaultLength = 200;
    /// <summary>Le son écouté dans l'éditeur ne dure pas plus de 10 secondes.</summary>
    public const int MaxListen = 1000;

    public static readonly IReadOnlyList<string> NoteNames = ["Do", "Do#", "Ré", "Ré#", "Mi", "Fa", "Fa#", "Sol", "Sol#", "La", "La#", "Si"];

    /// <summary>Volumes de la puce sonore (AY-3-8912) : chaque pas fait environ 1,5 fois plus fort que le précédent.</summary>
    static readonly double[] Levels =
        [0, 0.0106, 0.0150, 0.0222, 0.0321, 0.0466, 0.0645, 0.1063, 0.1294, 0.2045, 0.2924, 0.3728, 0.4925, 0.6353, 0.8056, 1.0];

    /// <summary>Période de la note (0 = Do à 11 = Si) dans l'octave du CPC (-3 à 4, 0 = l'octave du do du milieu).</summary>
    public static int PeriodOf(int note, int octave)
    {
        double frequency = 440.0 * Math.Pow(2, (note - 9) / 12.0 + octave);
        return Math.Clamp((int)Math.Round(ToneClock / frequency), 1, 4095);
    }

    /// <summary>Fréquence en hertz d'une période (0 pour la période 0).</summary>
    public static double FrequencyOf(int period) => period <= 0 ? 0 : ToneClock / period;

    /// <summary>La note la plus proche d'une période : « La octave 0 » ; vide pour la période 0.</summary>
    public static string NoteOf(int period)
    {
        if (period <= 0)
            return "";
        double semitones = 12 * Math.Log2(FrequencyOf(period) / 440.0) + 9;   // 0 = Do de l'octave 0
        int n = (int)Math.Round(semitones);
        int octave = (int)Math.Floor(n / 12.0);
        return $"{NoteNames[n - octave * 12]} octave {octave}";
    }

    /// <summary>
    /// La ligne BASIC : « 1000 SOUND 1,478,50,12 » ; avec du bruit, les deux enveloppes (0 = aucune) sont écrites
    /// avant lui : « 1000 SOUND 1,0,50,15,0,0,15 ».
    /// </summary>
    public static string Line(int number, SoundSettings s) =>
        $"{number} SOUND {s.Channels},{s.Period},{s.Duration},{s.Volume}" + (s.Noise > 0 ? $",0,0,{s.Noise}" : "");

    /// <summary>Message d'erreur des valeurs, ou null si elles sont bonnes.</summary>
    public static string? Check(SoundSettings s)
    {
        if (s.Channels is < 1 or > 7)
            return "Choisissez au moins un canal (A, B ou C).";
        if (s.Period is < 0 or > 4095)
            return "La période va de 0 à 4095.";
        if (s.Duration is < -32768 or > 32767)
            return "La durée va de -32768 à 32767.";
        if (s.Volume is < 0 or > 15)
            return "Le volume va de 0 à 15.";
        if (s.Noise is < 0 or > 31)
            return "Le bruit va de 0 à 31.";
        return null;
    }

    /// <summary>Durée réelle du son en centièmes de seconde (0 : 2 secondes ; négative : 2 secondes répétées).</summary>
    public static int LengthOf(SoundSettings s) =>
        s.Duration > 0 ? s.Duration : s.Duration == 0 ? DefaultLength : -s.Duration * DefaultLength;

    static readonly Regex Sound = new(@"^\s*(\d+)\s+SOUND\s+(\d+)\s*,\s*(\d+)((?:\s*,\s*-?\d+){0,5})\s*$",
                                      RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    /// <summary>
    /// Relit une ligne « N SOUND canaux, période [, durée [, volume [, 0 [, 0 [, bruit]]]]] » écrite en nombres ;
    /// les valeurs absentes prennent celles du CPC (durée 20, volume 12). Null si la ligne n'est pas de cette forme ou
    /// si elle utilise ENV ou ENT (pas encore dans l'éditeur).
    /// </summary>
    public static (int Number, SoundSettings Sound)? Read(string line)
    {
        Match m = Sound.Match(line.TrimEnd('\r'));
        if (!m.Success)
            return null;
        int[] rest = m.Groups[4].Value.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(v => int.Parse(v.Trim())).ToArray();
        int Value(int i, int byDefault) => i < rest.Length ? rest[i] : byDefault;
        if (Value(2, 0) != 0 || Value(3, 0) != 0)
            return null;
        var sound = new SoundSettings(int.Parse(m.Groups[2].Value), int.Parse(m.Groups[3].Value), Value(0, 20), Value(1, 12), Value(4, 0));
        return Check(sound) is null ? (int.Parse(m.Groups[1].Value), sound) : null;
    }

    /// <summary>
    /// Le son, échantillon par échantillon (44100 par seconde, de -1 à 1), tel que la puce du CPC le ferait : un signal
    /// carré pour la période, le bruit (registre à décalage de 17 bits) ; avec les deux, la puce ne laisse passer que
    /// leurs moments communs. Chaque canal coché joue le même son. 10 secondes au plus.
    /// </summary>
    public static float[] Render(SoundSettings s)
    {
        int ticks = Math.Min(LengthOf(s), MaxListen);
        int count = ticks * SampleRate / 100;
        var samples = new float[count];
        int channels = (s.Channels & 1) + ((s.Channels >> 1) & 1) + ((s.Channels >> 2) & 1);
        bool tone = s.Period > 0, noise = s.Noise > 0;
        if (channels == 0 || s.Volume == 0 || (!tone && !noise))
            return samples;

        const int Steps = 16;                                    // 16 pas par échantillon : un son aigu reste propre
        double toneStep = tone ? 2 * ToneClock / s.Period / (SampleRate * Steps) : 0;   // demi-périodes par pas
        double noiseStep = noise ? ToneClock / s.Noise / (SampleRate * Steps) : 0;
        double tonePhase = 0, noisePhase = 0;
        int toneBit = 1, lfsr = 1;
        double level = Levels[s.Volume] * channels / 3.0 * 0.9;
        double lastIn = 0, lastOut = 0;
        for (int i = 0; i < count; i++)
        {
            int high = 0;
            for (int k = 0; k < Steps; k++)
            {
                if (tone && (tonePhase += toneStep) >= 1)
                {
                    int flips = (int)tonePhase;
                    tonePhase -= flips;
                    toneBit ^= flips & 1;
                }
                if (noise && (noisePhase += noiseStep) >= 1)
                {
                    for (int n = (int)noisePhase; n > 0; n--)
                        lfsr = (lfsr >> 1) | (((lfsr ^ (lfsr >> 3)) & 1) << 16);
                    noisePhase -= (int)noisePhase;
                }
                if ((!tone || toneBit == 1) && (!noise || (lfsr & 1) == 1))
                    high++;
            }
            double value = level * high / Steps;
            // la puce ne donne que des valeurs positives : on retire le niveau moyen, comme le haut-parleur
            double output = value - lastIn + 0.995 * lastOut;
            lastIn = value;
            lastOut = output;
            samples[i] = (float)Math.Clamp(output, -1, 1);
        }
        // une fin douce (5 millisecondes) évite un clic
        int fade = Math.Min(count, SampleRate / 200);
        for (int i = 0; i < fade; i++)
            samples[count - 1 - i] *= (float)i / fade;
        return samples;
    }

    /// <summary>Le son en fichier WAV (16 bits, une voie), prêt à être joué par Windows.</summary>
    public static byte[] Wav(float[] samples)
    {
        using var stream = new MemoryStream();
        using var w = new BinaryWriter(stream);
        int data = samples.Length * 2;
        w.Write(Encoding.ASCII.GetBytes("RIFF"));
        w.Write(36 + data);
        w.Write(Encoding.ASCII.GetBytes("WAVEfmt "));
        w.Write(16);
        w.Write((short)1);                                       // PCM
        w.Write((short)1);                                       // une voie
        w.Write(SampleRate);
        w.Write(SampleRate * 2);
        w.Write((short)2);
        w.Write((short)16);
        w.Write(Encoding.ASCII.GetBytes("data"));
        w.Write(data);
        foreach (float sample in samples)
            w.Write((short)Math.Round(sample * 32000));
        w.Flush();
        return stream.ToArray();
    }
}
