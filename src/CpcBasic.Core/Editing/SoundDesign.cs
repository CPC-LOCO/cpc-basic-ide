// Copyright (C) 2026 RetroPoke
// Ce programme est un logiciel libre : vous pouvez le redistribuer et/ou le modifier
// selon les termes de la licence publique générale GNU, version 3.
// Il est distribué sans aucune garantie. Voir le fichier LICENSE.

using System.Text;
using System.Text.RegularExpressions;

namespace CpcBasic.Core.Editing;

/// <summary>Une partie d'une enveloppe de volume ENV (D263) : nombre de pas (0 à 127 ; 0 = le volume devient « écart »
/// tel quel), écart ajouté au volume à chaque pas (-128 à 127, volume pris modulo 16 comme le CPC), durée d'un pas en
/// centièmes de seconde (0 à 255, 0 = 256).</summary>
public sealed record EnvSection(int Steps, int Size, int Pause);

/// <summary>Les valeurs d'une commande SOUND (D262) : canaux (1 = A, 2 = B, 4 = C, additionnés), période du son
/// (0 à 4095, 0 = pas de son musical), durée en centièmes de seconde (0 = celle de l'enveloppe, 2 secondes sans
/// enveloppe ; négative = l'enveloppe répétée), volume (0 à 15 ; avec une enveloppe : le volume de départ), bruit
/// (0 à 31, 0 = sans bruit) ; enveloppe de volume (D263) : son numéro (1 à 15) et ses parties (null = aucune).</summary>
public sealed record SoundSettings(int Channels, int Period, int Duration, int Volume, int Noise,
                                   int EnvNumber = 0, IReadOnlyList<EnvSection>? Envelope = null)
{
    public bool HasEnvelope => EnvNumber > 0 && Envelope is { Count: > 0 };
}

/// <summary>
/// Éditeur de bruitages (D262, idée de l'utilisateur du 6 déc. 2026) : on règle un son, on l'écoute tout de suite sur
/// le PC (imitation de la puce sonore du CPC), puis les lignes ENV et SOUND sont ajoutées au programme au numéro choisi.
/// Étape 1 : SOUND (D262) ; étape 2 : ENV, le volume qui change pendant le son (D263).
/// </summary>
public static class SoundDesign
{
    public const int SampleRate = 44100;
    /// <summary>
    /// Fréquence entendue d'un son de période p : 62500 / p (puce à 1 MHz divisé par 16 ; mesuré sur un vrai 6128 :
    /// SOUND 2,62 donne 1000 Hz). Le manuel du CPC écrit 125000 / p : ses fréquences sont une octave trop haut (vu le
    /// 6 déc. 2026 : l'éditeur jouait une octave au-dessus de WinAPE).
    /// </summary>
    public const double ToneClock = 62500.0;
    /// <summary>La formule du manuel du CPC (125000 / p), qui sert à nommer les notes comme son tableau
    /// (SOUND 1,478 = « do du milieu », octave 0).</summary>
    public const double ManualClock = 125000.0;
    /// <summary>Durée du son quand la durée vaut 0 et qu'il n'y a pas d'enveloppe : 2 secondes, comme le CPC.</summary>
    public const int DefaultLength = 200;
    /// <summary>Le son écouté dans l'éditeur ne dure pas plus de 10 secondes.</summary>
    public const int MaxListen = 1000;
    public const int MaxSections = 5;

    public static readonly IReadOnlyList<string> NoteNames = ["Do", "Do#", "Ré", "Ré#", "Mi", "Fa", "Fa#", "Sol", "Sol#", "La", "La#", "Si"];

    /// <summary>Volumes de la puce sonore (AY-3-8912) : chaque pas fait environ 1,5 fois plus fort que le précédent.</summary>
    static readonly double[] Levels =
        [0, 0.0106, 0.0150, 0.0222, 0.0321, 0.0466, 0.0645, 0.1063, 0.1294, 0.2045, 0.2924, 0.3728, 0.4925, 0.6353, 0.8056, 1.0];

    /// <summary>Période de la note (0 = Do à 11 = Si) dans l'octave du CPC (-3 à 4, 0 = l'octave du « do du milieu »),
    /// comme le tableau du manuel du CPC.</summary>
    public static int PeriodOf(int note, int octave)
    {
        double frequency = 440.0 * Math.Pow(2, (note - 9) / 12.0 + octave);
        return Math.Clamp((int)Math.Round(ManualClock / frequency), 1, 4095);
    }

    /// <summary>Fréquence entendue, en hertz, d'une période (0 pour la période 0).</summary>
    public static double FrequencyOf(int period) => period <= 0 ? 0 : ToneClock / period;

    /// <summary>La note la plus proche d'une période : « La octave 0 » ; vide pour la période 0.</summary>
    public static string NoteOf(int period)
    {
        if (period <= 0)
            return "";
        double semitones = 12 * Math.Log2(ManualClock / period / 440.0) + 9;   // 0 = Do de l'octave 0 du manuel
        int n = (int)Math.Round(semitones);
        int octave = (int)Math.Floor(n / 12.0);
        return $"{NoteNames[n - octave * 12]} octave {octave}";
    }

    /// <summary>
    /// La ligne SOUND : « 1000 SOUND 1,478,50,12 » ; avec une enveloppe, son numéro suit le volume
    /// (« SOUND 1,478,0,0,1 ») ; avec du bruit, les deux enveloppes (0 = aucune) sont écrites avant lui
    /// (« SOUND 1,0,30,15,0,0,15 »).
    /// </summary>
    public static string Line(int number, SoundSettings s)
    {
        int env = s.HasEnvelope ? s.EnvNumber : 0;
        string text = $"{number} SOUND {s.Channels},{s.Period},{s.Duration},{s.Volume}";
        if (s.Noise > 0)
            return text + $",{env},0,{s.Noise}";
        return env > 0 ? text + $",{env}" : text;
    }

    /// <summary>La ligne ENV : « 1000 ENV 1,15,-1,10 ».</summary>
    public static string EnvLine(int number, SoundSettings s) =>
        $"{number} ENV {s.EnvNumber}," + string.Join(",", s.Envelope!.Select(e => $"{e.Steps},{e.Size},{e.Pause}"));

    /// <summary>Les lignes à ajouter : ENV au numéro donné et SOUND au suivant, ou SOUND seul.</summary>
    public static IReadOnlyList<string> Lines(int number, SoundSettings s) =>
        s.HasEnvelope ? [EnvLine(number, s), Line(number + 1, s)] : [Line(number, s)];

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
        if (s.Envelope is { } sections)
        {
            if (s.EnvNumber is < 1 or > 15)
                return "Le numéro de l'enveloppe de volume va de 1 à 15.";
            if (sections.Count is 0 or > MaxSections)
                return "L'enveloppe de volume a de 1 à 5 parties (remplissez au moins la première).";
            foreach (EnvSection e in sections)
            {
                if (e.Steps is < 0 or > 127)
                    return "Le nombre de pas va de 0 à 127.";
                if (e.Size is < -128 or > 127)
                    return "L'écart va de -128 à 127.";
                if (e.Pause is < 0 or > 255)
                    return "La durée d'un pas va de 0 à 255 centièmes (0 = 256).";
            }
        }
        return null;
    }

    /// <summary>Durée d'une fois l'enveloppe de volume, en centièmes de seconde (sans enveloppe : 2 secondes).</summary>
    public static int EnvelopeLength(SoundSettings s) =>
        s.HasEnvelope ? s.Envelope!.Sum(e => Math.Max(e.Steps, 1) * (e.Pause == 0 ? 256 : e.Pause)) : DefaultLength;

    /// <summary>Durée réelle du son en centièmes de seconde : la durée donnée ; 0 = une fois l'enveloppe (2 secondes
    /// sans enveloppe) ; négative = l'enveloppe répétée.</summary>
    public static int LengthOf(SoundSettings s) =>
        s.Duration > 0 ? s.Duration : s.Duration == 0 ? EnvelopeLength(s) : -s.Duration * EnvelopeLength(s);

    /// <summary>
    /// Le volume de chaque centième de seconde (10 secondes au plus), comme le gestionnaire de son du CPC : au départ,
    /// le volume de SOUND ; à chaque pas, l'écart est ajouté (modulo 16) puis le volume reste pendant la durée du pas ;
    /// une partie à 0 pas donne le volume tel quel. Durée donnée plus longue que l'enveloppe : le dernier volume reste ;
    /// enveloppe répétée : elle recommence sans remettre le volume de départ.
    /// </summary>
    public static int[] Volumes(SoundSettings s)
    {
        int ticks = Math.Min(LengthOf(s), MaxListen);
        var result = new int[ticks];
        int volume = s.Volume & 15, t = 0;
        if (!s.HasEnvelope)
        {
            Array.Fill(result, volume);
            return result;
        }
        while (t < ticks)
        {
            foreach (EnvSection e in s.Envelope!)
            {
                int pause = e.Pause == 0 ? 256 : e.Pause;
                int steps = e.Steps == 0 ? 1 : e.Steps;
                for (int k = 0; k < steps; k++)
                {
                    volume = e.Steps == 0 ? e.Size & 15 : (volume + e.Size) & 15;
                    for (int p = 0; p < pause && t < ticks; p++)
                        result[t++] = volume;
                }
            }
            if (s.Duration > 0)                                  // durée donnée : le dernier volume reste
            {
                while (t < ticks)
                    result[t++] = volume;
            }
        }
        return result;
    }

    static readonly Regex Sound = new(@"^\s*(\d+)\s+SOUND\s+(\d+)\s*,\s*(\d+)((?:\s*,\s*-?\d+){0,5})\s*$",
                                      RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    static readonly Regex Env = new(@"^\s*\d+\s+ENV\s+(\d+)((?:\s*,\s*-?\d+){3,15})\s*$",
                                    RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    static int[] Numbers(string list) =>
        list.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(v => int.Parse(v.Trim())).ToArray();

    /// <summary>
    /// Relit une ligne « N SOUND canaux, période [, durée [, volume [, enveloppe [, 0 [, bruit]]]]] » écrite en
    /// nombres ; les valeurs absentes prennent celles du CPC (durée 20, volume 12). Avec une enveloppe de volume, sa
    /// ligne « ENV numéro, ... » est cherchée dans le programme. Null si la ligne n'est pas de cette forme, si elle
    /// utilise ENT (pas encore dans l'éditeur), ou si son ENV n'est pas trouvée.
    /// </summary>
    public static (int Number, SoundSettings Sound)? Read(string line, string program = "")
    {
        Match m = Sound.Match(line.TrimEnd('\r'));
        if (!m.Success)
            return null;
        int[] rest = Numbers(m.Groups[4].Value);
        int Value(int i, int byDefault) => i < rest.Length ? rest[i] : byDefault;
        if (Value(3, 0) != 0)
            return null;
        int envNumber = Value(2, 0);
        List<EnvSection>? envelope = null;
        if (envNumber != 0)
        {
            envelope = FindEnv(program, envNumber);
            if (envelope is null)
                return null;
        }
        var sound = new SoundSettings(int.Parse(m.Groups[2].Value), int.Parse(m.Groups[3].Value), Value(0, 20), Value(1, 12),
                                      Value(4, 0), envNumber, envelope);
        return Check(sound) is null ? (int.Parse(m.Groups[1].Value), sound) : null;
    }

    // Les parties de la dernière ligne « ENV numéro, ... » du programme (écrite en nombres, sans « = »)
    static List<EnvSection>? FindEnv(string program, int number)
    {
        List<EnvSection>? found = null;
        foreach (string text in program.Split('\n'))
        {
            Match m = Env.Match(text.TrimEnd('\r'));
            if (!m.Success || int.Parse(m.Groups[1].Value) != number)
                continue;
            int[] values = Numbers(m.Groups[2].Value);
            if (values.Length % 3 != 0)
                continue;
            found = [];
            for (int i = 0; i < values.Length; i += 3)
                found.Add(new EnvSection(values[i], values[i + 1], values[i + 2]));
        }
        return found;
    }

    /// <summary>
    /// Le son, échantillon par échantillon (44100 par seconde, de -1 à 1), tel que la puce du CPC le ferait : un signal
    /// carré pour la période, le bruit (registre à décalage de 17 bits) ; avec les deux, la puce ne laisse passer que
    /// leurs moments communs ; le volume suit l'enveloppe, centième par centième. Chaque canal coché joue le même son.
    /// 10 secondes au plus.
    /// </summary>
    public static float[] Render(SoundSettings s)
    {
        int[] volumes = Volumes(s);
        int count = volumes.Length * SampleRate / 100;
        var samples = new float[count];
        int channels = (s.Channels & 1) + ((s.Channels >> 1) & 1) + ((s.Channels >> 2) & 1);
        bool tone = s.Period > 0, noise = s.Noise > 0;
        if (channels == 0 || volumes.All(v => v == 0) || (!tone && !noise))
            return samples;

        const int Steps = 16;                                    // 16 pas par échantillon : un son aigu reste propre
        double toneStep = tone ? 2 * ToneClock / s.Period / (SampleRate * Steps) : 0;   // demi-périodes par pas
        double noiseStep = noise ? ToneClock / s.Noise / (SampleRate * Steps) : 0;      // 62500 / bruit, comme le son
        double tonePhase = 0, noisePhase = 0;
        int toneBit = 1, lfsr = 1;
        double scale = channels / 3.0 * 0.9;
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
            double value = Levels[volumes[i * 100 / SampleRate]] * scale * high / Steps;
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
