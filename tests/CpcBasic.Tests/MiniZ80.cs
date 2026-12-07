// Copyright (C) 2026 RetroPoke
// Ce programme est un logiciel libre : vous pouvez le redistribuer et/ou le modifier
// selon les termes de la licence publique générale GNU, version 3.
// Il est distribué sans aucune garantie. Voir le fichier LICENSE.

using System.Text;
using CpcBasic.Core.Codegen;

namespace CpcBasic.Tests;

/// <summary>
/// Mini-émulateur Z80 pour les tests. Depuis D176, il connaît toutes les instructions du Z80 et tous les indicateurs
/// (MiniZ80.Core.cs). Ici : la mémoire, la pile, et la simulation du firmware (CallTo, JumpTo) : un appel au firmware
/// &amp;BB5A (afficher un caractère) est capté dans Output, le tracé va dans la mémoire de l'écran, etc.
/// </summary>
internal sealed partial class MiniZ80
{
    public byte A, B, C, D, E, H, L;

    public readonly byte[] Memory = new byte[65536];
    public readonly StringBuilder Output = new();

    /// <summary>Temps rendu par KL TIME PLEASE (&BD0D) dans DEHL.</summary>
    public uint Clock;

    /// <summary>Temps ajouté à Clock après chaque KL TIME PLEASE (PAUSE, D222) ; 0 : le temps ne bouge pas.</summary>
    public uint ClockStep;

    /// <summary>Temps ajouté à Clock par MC WAIT FLYBACK (&amp;BD19) : 6 = une image (SCROLL, D232) ; 0 : rien.</summary>
    public uint FlybackClock;

    /// <summary>Appels du firmware sans résultat à simuler, dans l'ordre (CURSOR, FRAME, D102).</summary>
    public readonly List<int> FirmwareCalls = new();

    /// <summary>Fenêtre graphique (GRA WIN WIDTH / HEIGHT), en coordonnées de l'écran (D107).</summary>
    public short WindowLeft, WindowRight = 639, WindowTop = 399, WindowBottom;

    // Mémoire de l'écran (D109) : disposition standard du CPC en &C000 (sans défilement matériel). Un pixel du firmware
    // (x de 0 à 159, 319 ou 639 selon le MODE, y de 0 à 199 depuis le bas) a une adresse et un masque.
    int PixelsPerByte => ScreenMode switch { 0 => 2, 1 => 4, _ => 8 };

    public (int Address, byte Mask) DotPosition(int x, int y)
    {
        int line = 199 - y;
        int address = 0xC000 + (line % 8) * 0x800 + (line / 8) * 80 + x / PixelsPerByte;
        int p = x % PixelsPerByte;
        byte mask = ScreenMode switch { 0 => (byte)(0xAA >> p), 1 => (byte)(0x88 >> p), _ => (byte)(0x80 >> p) };
        return (address, mask);
    }

    public byte EncodeInk(byte ink) => ScreenMode switch
    {
        0 => (byte)(((ink & 1) != 0 ? 0xC0 : 0) | ((ink & 2) != 0 ? 0x0C : 0) | ((ink & 4) != 0 ? 0x30 : 0) | ((ink & 8) != 0 ? 0x03 : 0)),
        1 => (byte)(((ink & 1) != 0 ? 0xF0 : 0) | ((ink & 2) != 0 ? 0x0F : 0)),
        _ => (byte)((ink & 1) != 0 ? 0xFF : 0)
    };

    // Coordonnées du BASIC (0 à 639, 0 à 399) -> pixel du firmware ; hors de l'écran : null
    (int Address, byte Mask)? PixelOf(int x, int y)
    {
        if (x is < 0 or > 639 || y is < 0 or > 399)
            return null;
        return DotPosition(x / (8 / PixelsPerByte), y / 2);
    }

    void SetPixel(int x, int y, byte ink)
    {
        if (PixelOf(x, y) is (int address, byte mask))
            Memory[address] = (byte)((Memory[address] & ~mask) | (EncodeInk(ink) & mask));
    }

    public byte GetPixel(int x, int y)
    {
        if (PixelOf(x, y) is not (int address, byte mask))
            return 0;
        int inks = ScreenMode switch { 0 => 16, 1 => 4, _ => 2 };
        for (byte ink = 0; ink < inks; ink++)
            if ((Memory[address] & mask) == (EncodeInk(ink) & mask))
                return ink;
        return 0;
    }

    /// <summary>Appels du firmware avec leurs registres : (adresse, A, DE, HL) (ORIGIN avec fenêtre, PEN transparent, D104).</summary>
    public readonly List<(int Address, byte A, ushort DE, ushort HL)> RegisterCalls = new();

    /// <summary>Caractères envoyés à l'imprimante par MC PRINT CHAR (&BD2B, D100).</summary>
    public readonly StringBuilder Printed = new();

    /// <summary>Mode d'écran rendu par SCR GET MODE (&BC11) dans A : 0, 1 ou 2.</summary>
    public byte ScreenMode = 1;

    /// <summary>Touches appuyées : numéro de touche -> état de Shift (bit 5) et Ctrl (bit 7) rendu dans C.</summary>
    public readonly Dictionary<byte, byte> Keys = new();
    public byte Joystick0, Joystick1;

    /// <summary>Valeurs lues par IN A,(C) (port -> valeur), et écritures faites par OUT (C),A (port, valeur).</summary>
    public readonly Dictionary<ushort, byte> Ports = new();
    public readonly List<(ushort Port, byte Value)> PortWrites = new();
    public readonly Queue<byte> KeyQueue = new();

    /// <summary>Version rendue par KL PROBE ROM (&amp;B915) dans H : 0 = 464, 1 = 664, 2 = 6128 (D068).
    /// Elle choisit aussi les adresses des routines de calcul à virgule simulées (464 ou 664/6128).</summary>
    public byte FirmwareVersion = 2;

    /// <summary>Son (D071) : blocs de 9 octets reçus par SOUND QUEUE (&amp;BCAA), dans l'ordre.</summary>
    public readonly List<byte[]> Sounds = new();

    /// <summary>Enveloppes reçues : Tone = ENT (&amp;BCBF), sinon ENV (&amp;BCBC) ; numéro (A) et les 16 octets du bloc.</summary>
    public readonly List<(bool Tone, byte Number, byte[] Block)> Envelopes = new();

    /// <summary>Canaux libérés par SOUND RELEASE (&amp;BCB3).</summary>
    public readonly List<byte> Released = new();

    // Fenêtres (lot H1, D072) : fenêtre choisie (TXT STR SELECT), texte écrit dans chacune, WINDOW et WINDOW SWAP reçus
    public byte CurrentStream;
    public byte WindowWidth = 40;

    /// <summary>Stylo et fond du texte (TXT SET PEN / PAPER), pour FPRINT (D175).</summary>
    public byte TextPen = 1, TextPaper;

    // Caractères (lot H4, D075) : premier caractère redessinable (240 au départ, comme le BASIC), dessins reçus,
    // tables données, TAG / TAGOFF
    public int FirstUserChar = 240;
    public readonly List<(byte Char, byte[] Rows)> Matrices = new();
    public readonly List<(int First, ushort Table)> MatrixTables = new();
    public readonly List<bool> Tags = new();
    public int MatrixReads;

    /// <summary>Dessins écrits par GRA WR CHAR (&amp;BBFC), dans l'ordre (TYPO, D170).</summary>
    public readonly List<byte[]> GraphicChars = new();

    // Minuteries (lot I1, D079) : routine branchée par KL INIT EVENT puis KL ADD TICKER, appelée tous les TickSteps pas
    public ushort EventRoutine, TickRoutine;
    public int TickSteps = 300, Ticks;

    // Files sonores (ON SQ, D082) : si SoundQueueModel, chaque canal joue un son (durée en tops de 1/50 s) et en garde
    // 4 en attente ; SOUND ARM EVENT appelle la routine de l'événement dès qu'il y a une place, une seule fois.
    public bool SoundQueueModel;

    // Graphisme (D091) : curseur graphique, points tracés (couleur), réglages SPEED INK / SPEED KEY
    public short GraphicsX, GraphicsY;
    /// <summary>Traits tracés par GRA LINE ABSOLUTE : départ, arrivée, stylo (STAR, D151).</summary>
    public readonly List<(short X1, short Y1, short X2, short Y2, byte Pen)> Lines = new();
    public byte GraphicsPen = 1;

    /// <summary>Encre de GRAPHICS PAPER (GRA SET PAPER, D110).</summary>
    public byte GraphicsPaper;

    // Lignes avec SCR WRITE détourné (D110) : les points (adresse, masque) qui restent à écrire
    readonly Queue<(int, byte)> lineQueue = new();

    public MiniZ80()
    {
        Memory[0xBDE8] = 0xC3;                                         // SCR WRITE : JP &BDFC (le firmware simulé)
        Memory[0xBDE9] = 0xFC;
        Memory[0xBDEA] = 0xBD;
    }

    // Points d'une ligne du BASIC (Bresenham, en pixels du firmware, les deux bouts compris)
    void QueueLine(int x0, int y0, int x1, int y1)
    {
        int shift = ScreenMode switch { 0 => 2, 1 => 1, _ => 0 };
        x0 >>= shift;
        x1 >>= shift;
        y0 >>= 1;
        y1 >>= 1;
        int dx = Math.Abs(x1 - x0), dy = -Math.Abs(y1 - y0), sx = x0 < x1 ? 1 : -1, sy = y0 < y1 ? 1 : -1, err = dx + dy;
        while (true)
        {
            if (x0 >= 0 && y0 >= 0 && y0 < 200 && x0 < 80 * PixelsPerByte)
            {
                // Comme le firmware : les points qui se suivent dans le même octet sont écrits d'un seul appel (D110)
                (int dot, byte dotMask) = DotPosition(x0, y0);
                if (lastLineDot == dot)
                    lineMerge |= dotMask;
                else
                {
                    FlushLineDot();
                    lastLineDot = dot;
                    lineMerge = dotMask;
                }
            }
            if (x0 == x1 && y0 == y1)
                break;
            int e2 = 2 * err;
            if (e2 >= dy) { err += dy; x0 += sx; }
            if (e2 <= dx) { err += dx; y0 += sy; }
        }
        FlushLineDot();
        lastLineDot = -1;
    }

    int lastLineDot = -1;
    byte lineMerge;

    void FlushLineDot()
    {
        if (lastLineDot >= 0)
            lineQueue.Enqueue((lastLineDot, lineMerge));
        lastLineDot = -1;
    }
    public readonly Dictionary<(int X, int Y), byte> Points = new();
    public readonly List<(string Kind, byte First, byte Second)> Speeds = new();
    // KEY, KEY DEF (D092) : appels du firmware (routine, A, B) et textes des touches de fonction
    public readonly List<(int Routine, byte A, byte B)> KeyCalls = new();
    public readonly Dictionary<int, string> Expansions = new();

    // Commandes RSX (D089) : nom -> adresse de la routine (KL FIND COMMAND)
    public readonly Dictionary<string, ushort> RsxCommands = new();
    public ushort IX;

    // Fichiers de données (D084) : le disque, rempli par CAS OUT et lu par CAS IN (noms en majuscules)
    public readonly Dictionary<string, List<byte>> Files = new();
    public readonly Dictionary<string, (byte Type, int Address)> FileHeaders = new();   // fichiers binaires (D085)
    public int Catalogs, SoundResets;
    public readonly List<(int HalfBit, byte Precompensation)> TapeSpeeds = new();

    /// <summary>Valeurs données à CAS NOISY (&amp;BC6B) : 0 = messages de la cassette, sinon pas de messages (D224).</summary>
    public readonly List<byte> Noisy = new();
    string outFileName = "";
    int outHeader = 0x3800;                                  // D267 : en-tête rendu par CAS OUT OPEN
    string inFileName = "";
    List<byte>? fileOut;
    List<byte>? fileIn;
    int fileInPos;

    string FileName() => System.Text.Encoding.ASCII.GetString(Memory, HL, B).Trim().ToUpperInvariant();

    // Touches tapées à un moment donné (D083) : au top Tick, la touche arrive dans la file du clavier ; ESC (&FC) est
    // aussi enfoncée pendant 2 tops (KM TEST KEY 66). KM WAIT CHAR sans touche prête fait avancer le temps jusqu'à la
    // prochaine.
    public readonly List<(int Tick, byte Key)> TimedKeys = new();
    int escReleaseAt;

    void PressKey(byte key)
    {
        if (key == 0xFC)
        {
            Keys[66] = 1;
            escReleaseAt = Ticks + 2;
        }
        KeyQueue.Enqueue(key);
    }

    void TimedKeysTick()
    {
        if (escReleaseAt > 0 && Ticks >= escReleaseAt)
        {
            Keys.Remove(66);
            escReleaseAt = 0;
        }
        while (TimedKeys.Count > 0 && TimedKeys[0].Tick <= Ticks)
        {
            byte key = TimedKeys[0].Key;
            TimedKeys.RemoveAt(0);
            PressKey(key);
        }
    }
    readonly Dictionary<int, ushort> eventBlocks = new();
    readonly int[] soundPlaying = new int[3];
    readonly Queue<int>[] soundWaiting = [new(), new(), new()];
    readonly ushort[] soundArmed = new ushort[3];

    // Une place libre dans la file du canal armé : la routine de l'événement est appelée (comme un CALL)
    void KickSoundEvent(int channel)
    {
        if (soundArmed[channel] == 0 || soundWaiting[channel].Count >= 4)
            return;
        ushort routine = eventBlocks[soundArmed[channel]];
        soundArmed[channel] = 0;
        Push((ushort)pc);
        pc = routine;
    }

    void SoundTick()
    {
        for (int k = 0; k < 3; k++)
        {
            if (soundPlaying[k] > 0 && --soundPlaying[k] == 0 && soundWaiting[k].Count > 0)
                soundPlaying[k] = soundWaiting[k].Dequeue();
            KickSoundEvent(k);
        }
    }
    public bool InterruptsEnabled = true;

    // Éditeur de la ligne tapée (lot H5, D076) : positions données à TXT SET CURSOR, caractères lus par TXT RD CHAR
    public readonly List<(byte Col, byte Row)> CursorMoves = new();
    public readonly Dictionary<(byte Col, byte Row), byte> ScreenChars = new();                     // largeur rendue par TXT GET WINDOW (lot H2, D073)
    public readonly List<byte> StreamSelects = new();
    public readonly Dictionary<byte, StringBuilder> StreamOutput = new();
    public readonly List<(byte Stream, byte Left, byte Right, byte Top, byte Bottom)> Windows = new();
    public readonly List<(byte First, byte Second)> Swaps = new();

    /// <summary>Texte écrit dans la fenêtre n (#0 : tout ce qui n'est pas dans une autre fenêtre).</summary>
    public string StreamText(byte stream) => StreamOutput.TryGetValue(stream, out StringBuilder? text) ? text.ToString() : "";

    /// <summary>TXT STR SELECT : A = fenêtre choisie -> A = fenêtre d'avant.</summary>
    void SelectStream()
    {
        byte previous = CurrentStream;
        CurrentStream = A;
        StreamSelects.Add(A);
        A = previous;
    }

    void TextOutput(byte character)
    {
        Output.Append((char)character);
        if (!StreamOutput.TryGetValue(CurrentStream, out StringBuilder? text))
            StreamOutput[CurrentStream] = text = new StringBuilder();
        text.Append((char)character);
    }

    /// <summary>État rendu par SOUND CHECK (&amp;BCAD) : 4 places libres, canal arrêté.</summary>
    public byte SoundStatus = 4;

    /// <summary>Angles en degrés (SET ANGLE MODE avec A différent de 0), sinon en radians.</summary>
    public bool AngleDegrees;

    /// <summary>Lit un nombre à virgule de 5 octets à cette adresse.</summary>
    public double ReadReal(int address) => LocoReal.Decode(Memory.AsSpan(address & 0xFFFF, 5));

    /// <summary>Range un nombre à virgule de 5 octets ; faux s'il est trop grand (Overflow).</summary>
    public bool WriteReal(int address, double value)
    {
        byte[]? bytes = LocoReal.Encode(value);
        if (bytes is null)
            return false;
        Array.Copy(bytes, 0, Memory, address & 0xFFFF, 5);
        return true;
    }

    /// <summary>
    /// Vrai si la ROM haute (celle du BASIC) est active : le Z80 lit alors la ROM de &C000 à &FFFF au lieu de l'écran,
    /// comme sur un vrai CPC (les écritures vont toujours dans la RAM). KL U ROM DISABLE (&B903) la coupe.
    /// </summary>
    public bool UpperRomEnabled = true;

    /// <summary>
    /// D210 : octet haut de l'adresse de l'écran rendu par SCR GET LOCATION. Par défaut 0 (« écran ailleurs ») : les DRAW et
    /// PLOT rapides des programmes passent alors par les routines GRA simulées ici (Points, Lines). &amp;C0 : leur propre calcul.
    /// </summary>
    public byte ScreenBaseHigh;

    /// <summary>D204 : les entrées du firmware où le test a posé un saut (JP) vont à ce saut, avant le firmware simulé.</summary>
    public bool UseInstalledFirmware;

    /// <summary>
    /// D207 : les pages d'une cartouche GX4000. Quand elles sont données, la ROM haute montre en &amp;C000 la page choisie
    /// par le port &amp;DF (&amp;80 + numéro), et le Gate Array (port &amp;7F, valeurs &amp;80 à &amp;BF) branche ou coupe la ROM
    /// haute (bit 3 à 0 : branchée).
    /// </summary>
    public byte[][]? CartridgePages;
    int cartridgePage;

    /// <summary>D207 : écriture sur un port (OUT (C),r) qui change la ROM haute de la cartouche.</summary>
    void CartridgeOut(ushort port, byte value)
    {
        if (CartridgePages is null)
            return;
        if (port >> 8 == 0xDF)
            cartridgePage = value & 0x7F;
        else if (port >> 8 == 0x7F && (value & 0xC0) == 0x80)
            UpperRomEnabled = (value & 0x08) == 0;
    }

    /// <summary>Lecture d'un octet de la mémoire, avec le masque de la ROM haute (ou la page de la cartouche, D207).</summary>
    byte ReadMemory(int address) =>
        UpperRomEnabled && address >= 0xC000
            ? CartridgePages is null ? (byte)(0xA5 ^ address)
              : cartridgePage < CartridgePages.Length ? CartridgePages[cartridgePage][address - 0xC000] : (byte)0xFF
            : Memory[address & 0xFFFF];

    int pc;
    int sp;
    int steps;

    public ushort HL
    {
        get => (ushort)((H << 8) | L);
        set { H = (byte)(value >> 8); L = (byte)(value & 0xFF); }
    }

    public ushort DE
    {
        get => (ushort)((D << 8) | E);
        set { D = (byte)(value >> 8); E = (byte)(value & 0xFF); }
    }

    public ushort BC
    {
        get => (ushort)((B << 8) | C);
        set { B = (byte)(value >> 8); C = (byte)(value & 0xFF); }
    }

    public void Load(byte[] code, int origin) => Array.Copy(code, 0, Memory, origin, code.Length);

    /// <summary>Appelle la routine à cette adresse et s'arrête quand elle fait RET.</summary>
    public void Call(int address)
    {
        sp = 0xBF00;           // sous l'écran (&C000) : la pile ne doit pas se mélanger aux tests de tracé
        Push(0x0000);          // adresse de retour : 0 signifie « terminé »
        pc = address;
        steps = 0;

        while (pc != 0x0000)
        {
            if (++steps > 2_000_000)
                throw new InvalidOperationException("Le module tourne sans fin.");
            if (TickRoutine != 0 && InterruptsEnabled && steps % TickSteps == 0)
            {
                Ticks++;
                TimedKeysTick();                    // touches tapées à ce moment (D083)
                Push((ushort)pc);                   // un « top » de 1/50 s : la routine du compteur est appelée (D079)
                pc = TickRoutine;
                if (SoundQueueModel)
                    SoundTick();                    // les sons avancent ; une place libérée appelle ON SQ (D082)
            }
            Step();
        }
    }

    /// <summary>
    /// Simule une routine de calcul à virgule de la ROM (voir FirmwareMaths), aux adresses du 464 si
    /// FirmwareVersion vaut 0, sinon à celles du 664/6128. Rend faux si l'adresse n'en est pas une.
    /// Les calculs se font en double puis sont arrondis sur 5 octets, ce qui suffit pour les tests.
    /// </summary>
    bool FirmwareMathsCall(ushort address)
    {
        FirmwareMathsRoutine? routine = FirmwareMaths.All.FirstOrDefault(
            r => (FirmwareVersion == 0 ? r.Address464 : r.Address6128) == address);
        if (routine is null)
            return false;

        ushort first = HL;
        bool ok = true;
        double Angle(double x) => AngleDegrees ? x * Math.PI / 180 : x;
        bool Result(double value) => !double.IsNaN(value) && WriteReal(first, value);

        switch (routine.Name)
        {
            case "int2real":
            {
                double value = HL;
                if ((A & 0x80) != 0)
                    value = -value;
                ok = WriteReal(DE, value);
                HL = DE;
                break;
            }
            case "real2int":
            {
                double rounded = Math.Floor(Math.Abs(ReadReal(first)) + 0.5);
                ok = rounded <= 65535;
                HL = ok ? (ushort)rounded : (ushort)0;
                break;
            }
            case "fix":                                        // comme le CPC (D069) : entier de 4 octets en place, signe dans B
            case "int":
            {
                double value = ReadReal(first);
                double whole = Math.Abs(routine.Name == "fix" ? Math.Truncate(value) : Math.Floor(value));
                ok = whole < 4294967296.0;
                if (ok)
                {
                    uint binary = (uint)whole;
                    for (int k = 0; k < 4; k++)
                        Memory[(first + k) & 0xFFFF] = (byte)(binary >> (8 * k));
                }
                B = (byte)(value < 0 ? 0x80 : 0);
                break;
            }
            case "bin2real":
            {
                uint binary = (uint)(Memory[first] | (Memory[(first + 1) & 0xFFFF] << 8)
                                     | (Memory[(first + 2) & 0xFFFF] << 16) | (Memory[(first + 3) & 0xFFFF] << 24));
                ok = WriteReal(first, (A & 0x80) != 0 ? -(double)binary : binary);
                break;
            }
            case "x10a": ok = Result(ReadReal(first) * Math.Pow(10, (sbyte)A)); break;
            case "add": ok = Result(ReadReal(first) + ReadReal(DE)); break;
            case "rsub": ok = Result(ReadReal(DE) - ReadReal(first)); break;
            case "mult": ok = Result(ReadReal(first) * ReadReal(DE)); break;
            case "div": ok = ReadReal(DE) != 0 && Result(ReadReal(first) / ReadReal(DE)); break;
            case "cmp":
            {
                double a = ReadReal(first), b = ReadReal(DE);
                A = (byte)(a > b ? 1 : a == b ? 0 : 0xFF);
                ZeroFlag = A == 0;
                break;
            }
            case "neg": ok = Result(-ReadReal(first)); break;
            case "sgn":
            {
                double a = ReadReal(first);
                A = (byte)(a > 0 ? 1 : a == 0 ? 0 : 0xFF);
                ZeroFlag = A == 0;
                break;
            }
            case "angle": AngleDegrees = A != 0; break;
            case "pi": ok = Result(Math.PI); break;
            case "sqr": ok = ReadReal(first) >= 0 && Result(Math.Sqrt(ReadReal(first))); break;
            case "pow": ok = Result(Math.Pow(ReadReal(first), ReadReal(DE))); break;
            case "log": ok = ReadReal(first) > 0 && Result(Math.Log(ReadReal(first))); break;
            case "log10": ok = ReadReal(first) > 0 && Result(Math.Log10(ReadReal(first))); break;
            case "exp": ok = Result(Math.Exp(ReadReal(first))); break;
            case "sin": ok = Result(Math.Sin(Angle(ReadReal(first)))); break;
            case "cos": ok = Result(Math.Cos(Angle(ReadReal(first)))); break;
            case "tan": ok = Result(Math.Tan(Angle(ReadReal(first)))); break;
            case "atn":
            {
                double value = Math.Atan(ReadReal(first));
                ok = Result(AngleDegrees ? value * 180 / Math.PI : value);
                break;
            }
            default:
                throw new InvalidOperationException($"Routine de calcul non simulée : {routine.Name}");
        }

        if (routine.Name != "int2real" && routine.Name != "real2int")
            HL = first;
        CarryFlag = ok;
        return true;
    }

    byte Fetch() => Memory[pc++ & 0xFFFF];

    ushort Fetch16()
    {
        int low = Fetch();
        int high = Fetch();
        return (ushort)(low | (high << 8));
    }

    void Push(ushort value)
    {
        sp -= 2;
        Memory[sp] = (byte)(value & 0xFF);
        Memory[sp + 1] = (byte)(value >> 8);
    }

    ushort Pop()
    {
        ushort value = (ushort)(Memory[sp] | (Memory[sp + 1] << 8));
        sp += 2;
        return value;
    }

    void AddHl(ushort value)
    {
        int result = HL + value;
        CarryFlag = result > 0xFFFF;
        HL = (ushort)result;
    }

    void Add(byte value, bool withCarry = false)
    {
        int total = A + value + (withCarry && CarryFlag ? 1 : 0);
        CarryFlag = total > 0xFF;
        A = (byte)total;
        ZeroFlag = A == 0;
    }

    void And(byte value)
    {
        A &= value;
        ZeroFlag = A == 0;
        CarryFlag = false;
    }

    void Compare(byte value)
    {
        CarryFlag = A < value;
        ZeroFlag = A == value;
    }

    void Sub(byte value)
    {
        CarryFlag = A < value;
        A = (byte)(A - value);
        ZeroFlag = A == 0;
    }

    void Jr(bool condition)
    {
        sbyte offset = (sbyte)Fetch();
        if (condition)
            pc += offset;
    }

    byte Rl_Right(byte value)
    {
        bool carryOut = (value & 0x01) != 0;
        byte result = (byte)((value >> 1) | (CarryFlag ? 0x80 : 0));
        CarryFlag = carryOut;
        ZeroFlag = result == 0;
        return result;
    }

    byte Rl(byte value)
    {
        bool carryOut = (value & 0x80) != 0;
        byte result = (byte)((value << 1) | (CarryFlag ? 1 : 0));
        CarryFlag = carryOut;
        ZeroFlag = result == 0;
        return result;
    }

    void Step()
    {
        if (pc == 0xBDFC)
        {
            Memory[HL] = (byte)((Memory[HL] & ~C) | (B & C));          // SCR WRITE du firmware : le point est écrit (D110)
            pc = Pop();
            return;
        }
        if (pc == 0xBDFE)
        {
            if (lineQueue.Count == 0)
            {
                pc = Pop();                                            // la ligne est finie : retour après GRA LINE
                return;
            }
            (int dot, byte dotMask) = lineQueue.Dequeue();
            HL = (ushort)dot;
            C = dotMask;
            B = EncodeInk(GraphicsPen);
            Push(0xBDFE);
            pc = 0xBDE8;                                               // point suivant : par l'entrée SCR WRITE
            return;
        }
        Execute(pc);
    }

    // JumpTo : simulé par le firmware de MiniZ80, sinon vrai saut (D176 : sorti de l'ancienne grande instruction switch)
    void JumpTo(ushort target)
    {
        do
        {
            if (UseInstalledFirmware && target >= 0xB900 && Memory[target] == 0xC3)
            {
                pc = target;
                break;
            }
            if (target >= 0xB900 && Memory[target] == 0xC3)
            {
                pc = target;                                       // entrée du firmware détournée (PRINT #9, D084)
                break;
            }
            if (target == 0xB90C)
            {
                UpperRomEnabled = (A & 1) != 0;                    // KL ROM RESTORE, puis retour à l'appelant
                pc = Pop();
            }
            else if (target == 0xBB75)
            {
                CursorMoves.Add((H, L));                           // JP TXT SET CURSOR (éditeur de ligne, D076)
                pc = Pop();
            }
            else if (target == 0xBB8A || target == 0xBB8D)
            {
                pc = Pop();                                        // JP TXT PLACE / REMOVE CURSOR (D076)
            }
            else if (target == 0xBCE9)
            {
                TickRoutine = EventRoutine;                        // JP KL ADD TICKER (rt_ev_init, D079)
                pc = Pop();
            }
            else if (target == 0xBBAB)
            {
                FirstUserChar = DE;                                // JP TXT SET M TABLE (sortie de rt_symafter, D075)
                MatrixTables.Add((DE, HL));
                pc = Pop();
            }
            else if (target == 0xBBB4)
            {
                SelectStream();                                    // JP TXT STR SELECT (sortie de rt_stream, D072)
                pc = Pop();
            }
            else if (target == 0xBB5A)
            {
                TextOutput(A);                                     // JP TXT OUTPUT (sortie de rt_fp_out, D070)
                pc = Pop();
            }
            else if (FirmwareMathsCall(target))
            {
                pc = Pop();                                        // routine de calcul : retour à l'appelant
            }
            else
            {
                pc = target;
            }
            break;
        }
        while (false);
    }

    // CallTo : simulé par le firmware de MiniZ80, sinon vrai saut (D176 : sorti de l'ancienne grande instruction switch)
    void CallTo(ushort address)
    {
        do
        {
            if (UseInstalledFirmware && address >= 0xB900 && Memory[address] == 0xC3)
            {
                Push((ushort)pc);                                  // D204 : les sauts posés par le test passent avant
                pc = address;
                break;
            }
            if (address is 0xBB39 or 0xBB27 or 0xBB2D or 0xBB33)
            {
                KeyCalls.Add((address, A, B));                     // KM SET REPEAT / TRANSLATE / SHIFT / CONTROL (D092)
                break;
            }
            if (address == 0xBB0F)
            {
                Expansions[B] = System.Text.Encoding.ASCII.GetString(Memory, HL, C);   // KM SET EXPAND (D092)
                CarryFlag = true;
                break;
            }
            if (address is 0xBBC0 or 0xBBC3 or 0xBBEA or 0xBBED or 0xBBF6 or 0xBBF9 or 0xBBF0 or 0xBBF3 or 0xBBC6
                or 0xBBDE or 0xBC3E or 0xBB3F)
            {
                bool relative = address is 0xBBC3 or 0xBBED or 0xBBF9 or 0xBBF3;   // graphisme (D091)
                switch (address)
                {
                    case 0xBBC6:                                   // GRA ASK CURSOR
                        DE = (ushort)GraphicsX;
                        HL = (ushort)GraphicsY;
                        break;
                    case 0xBBDE: GraphicsPen = A; break;           // GRA SET PEN
                    case 0xBC3E: Speeds.Add(("INK", H, L)); break; // SCR SET FLASHING
                    case 0xBB3F: Speeds.Add(("KEY", H, L)); break; // KM SET DELAY
                    default:                                       // MOVE, PLOT, LINE, TEST : le curseur va au point
                        short fromX = GraphicsX, fromY = GraphicsY;
                        GraphicsX = (short)((relative ? GraphicsX : 0) + (short)DE);
                        GraphicsY = (short)((relative ? GraphicsY : 0) + (short)HL);
                        if (address == 0xBBF6)
                            Lines.Add((fromX, fromY, GraphicsX, GraphicsY, GraphicsPen));
                        if (address is 0xBBF6 or 0xBBF9 && (Memory[0xBDE9] != 0xFC || Memory[0xBDEA] != 0xBD))
                        {
                            // SCR WRITE détourné (MASK, D110) : chaque point de la ligne passe par &BDE8, comme le firmware
                            QueueLine(fromX, fromY, GraphicsX, GraphicsY);
                            Push((ushort)pc);
                            pc = 0xBDFE;
                        }
                        if (address is 0xBBEA or 0xBBED)
                        {
                            Points[(GraphicsX, GraphicsY)] = GraphicsPen;
                            SetPixel(GraphicsX, GraphicsY, GraphicsPen);   // aussi dans la mémoire de l'écran (D109)
                        }
                        if (address is 0xBBF0 or 0xBBF3)
                            A = GetPixel(GraphicsX, GraphicsY);            // lu dans la mémoire de l'écran (D109)
                        break;
                }
                break;
            }
            if (address == 0x001B)
            {
                Push((ushort)pc);                                  // KL FAR PCHL : appel de HL (D089)
                pc = HL;
                break;
            }
            if (address == 0xBCD4)
            {
                var name = new System.Text.StringBuilder();         // KL FIND COMMAND : dernière lettre avec le bit 7 (D089)
                for (int at = HL; ; at++)
                {
                    name.Append((char)(Memory[at] & 0x7F));
                    if ((Memory[at] & 0x80) != 0)
                        break;
                }
                CarryFlag = RsxCommands.TryGetValue(name.ToString(), out ushort routine);
                if (CarryFlag)
                {
                    HL = routine;
                    C = 0xFF;
                }
                break;
            }
            if (address >= 0xB900 && Memory[address] == 0xC3)
            {
                Push((ushort)pc);                                  // entrée du firmware détournée (PRINT #9, D084)
                pc = address;
                break;
            }
            if (address is >= 0xBC77 and <= 0xBC9B or 0xBC68 or 0xBC6B)
            {
                switch (address)                                   // CAS ... (fichiers, D084) : retenue = réussi
                {
                    case 0xBC8C:                                                                    // CAS OUT OPEN
                        outFileName = FileName();
                        fileOut = Files[outFileName] = new();
                        FileHeaders.Remove(outFileName);
                        outHeader = DE;                    // HL = en-tête du fichier (ici dans la zone donnée) ; type 18
                        Memory[outHeader + 18] = 0x16;
                        HL = (ushort)outHeader;
                        CarryFlag = true;
                        break;
                    case 0xBC98:                                                                    // CAS OUT DIRECT (D085)
                        fileOut!.AddRange(Memory[HL..(HL + DE)]);
                        FileHeaders[outFileName] = (A, HL);
                        CarryFlag = true;
                        break;
                    case 0xBC83:                                                                    // CAS IN DIRECT (D085)
                        fileIn!.ToArray().CopyTo(Memory, HL);
                        CarryFlag = true;                          // HL = lancement : l'adresse de chargement ici
                        break;
                    case 0xBC7D: fileIn = null; CarryFlag = true; break;                            // CAS IN ABANDON
                    case 0xBC9B: Catalogs++; CarryFlag = true; break;                               // CAS CATALOG
                    case 0xBC68: TapeSpeeds.Add((HL, A)); break;                                    // CAS SET SPEED
                    case 0xBC6B: Noisy.Add(A); break;                                               // CAS NOISY (D224)
                    case 0xBC95: fileOut!.Add(A); CarryFlag = true; break;                          // CAS OUT CHAR
                    case 0xBC8F:                                                                    // CAS OUT CLOSE
                        if (fileOut is not null && Memory[outHeader + 18] == 2 && !FileHeaders.ContainsKey(outFileName))
                            FileHeaders[outFileName] = (2, 0);   // D267 : type changé dans l'en-tête (PACK)
                        fileOut = null;
                        CarryFlag = true;
                        break;
                    case 0xBC77:                                                                    // CAS IN OPEN
                        inFileName = FileName();
                        CarryFlag = Files.TryGetValue(inFileName, out fileIn);
                        fileInPos = 0;
                        if (CarryFlag)
                        {
                            (byte type, int start) = FileHeaders.TryGetValue(inFileName, out var header) ? header : ((byte)0x16, 0);
                            A = type;                              // texte : &16
                            DE = (ushort)start;
                            BC = (ushort)fileIn!.Count;
                        }
                        else
                        {
                            A = 0x92;                              // AMSDOS : 146, fichier absent (DERR, D099)
                        }
                        break;
                    case 0xBC80:                                                                    // CAS IN CHAR
                        CarryFlag = fileInPos < fileIn!.Count;
                        if (CarryFlag)
                            A = fileIn[fileInPos++];
                        break;
                    case 0xBC86: fileInPos--; CarryFlag = true; break;                              // CAS RETURN
                    case 0xBC89: CarryFlag = fileInPos < fileIn!.Count; break;                      // CAS TEST EOF
                    case 0xBC7A: fileIn = null; CarryFlag = true; break;                            // CAS IN CLOSE
                    default: throw new InvalidOperationException($"Routine CAS non simulée : {address:X4}");
                }
                break;
            }
            if (address == 0xBB5A)
            {
                TextOutput(A);                                     // TXT OUTPUT : caractère affiché
            }
            else if (address == 0xBC11)
            {
                A = ScreenMode;                                    // SCR GET MODE
            }
            else if (address == 0xB903)
            {
                A = (byte)(UpperRomEnabled ? 1 : 0);               // KL U ROM DISABLE : A = état précédent
                UpperRomEnabled = false;
            }
            else if (address == 0xB90C)
            {
                UpperRomEnabled = (A & 1) != 0;                    // KL ROM RESTORE
            }
            else if (address == 0xBB1E)
            {
                ZeroFlag = !Keys.TryGetValue(A, out byte state);   // KM TEST KEY
                C = state;
            }
            else if (address == 0xBB24)
            {
                H = Joystick0;                                     // KM GET JOYSTICK
                L = Joystick1;
            }
            else if (address == 0xBB06)
            {
                if (KeyQueue.Count == 0 && TimedKeys.Count > 0)
                {
                    Ticks = Math.Max(Ticks, TimedKeys[0].Tick);   // on attend la prochaine touche tapée (D083)
                    byte key = TimedKeys[0].Key;
                    TimedKeys.RemoveAt(0);
                    PressKey(key);
                }
                if (KeyQueue.Count == 0)
                    throw new InvalidOperationException("Le programme attend une touche, mais il n'y en a plus de prévues.");
                A = KeyQueue.Dequeue();                            // KM WAIT CHAR
            }
            else if (address == 0xBB09)
            {
                CarryFlag = KeyQueue.Count > 0;                    // KM READ CHAR
                if (CarryFlag)
                    A = KeyQueue.Dequeue();
            }
            else if (address == 0xBB78)
            {
                string shown = StreamText(CurrentStream);          // TXT GET CURSOR : H = colonne, L = ligne
                H = (byte)(shown.Length - shown.LastIndexOf('\n'));
                L = (byte)(1 + shown.Count(c => c == '\n'));
                A = 0;                                             // nombre de défilements : jamais ici (D136)
            }
            else if (address == 0xBCEF)
            {
                EventRoutine = DE;                                 // KL INIT EVENT (D079)
                eventBlocks[HL] = DE;
            }
            else if (address == 0xBB75)
            {
                CursorMoves.Add((H, L));                           // TXT SET CURSOR (D076)
            }
            else if (address == 0xBB8A || address == 0xBB8D)
            {
                // TXT PLACE CURSOR / TXT REMOVE CURSOR : rien à simuler
            }
            else if (address is 0xBBC9 or 0xBB90)
            {
                if (address == 0xBB90)
                    TextPen = A;                                   // TXT SET PEN (FPRINT, D175)
            }
            else if (address == 0xBB93)
            {
                A = TextPen;                                       // TXT GET PEN (FPRINT, D175)
            }
            else if (address == 0xBBAE)
            {
                CarryFlag = FirstUserChar < 256;                   // TXT GET M TABLE (FPRINT, D175) : les dessins sont
                A = (byte)FirstUserChar;                           // rangés comme TXT GET MATRIX (&3800 + 8 x code)
                HL = (ushort)(0x3800 + FirstUserChar * 8);
            }
            else if (address == 0xBB96)
            {
                TextPaper = A;                                     // TXT SET PAPER (FPRINT, D175)
            }
            else if (address == 0xBB99)
            {
                A = TextPaper;                                     // TXT GET PAPER (FPRINT, D175)
            }
            else if (address == 0xBC1A)
            {
                int width = 8 / PixelsPerByte;                     // SCR CHAR POSITION (FPRINT, D175) : H = colonne,
                HL = (ushort)(0xC000 + L * 80 + H * width);        // L = ligne (physiques, depuis 0) -> HL, B = largeur
                B = (byte)width;
            }
            else if (address == 0xBBDB)
            {
                Array.Fill(Memory, EncodeInk(GraphicsPaper), 0xC000, 0x4000);   // GRA CLEAR WINDOW : tout l'écran ici (D110)
            }
            else if (address is 0xBBCF or 0xBBD2 or 0xBB9F or 0xBBE4)
            {
                RegisterCalls.Add((address, A, DE, HL));           // GRA WIN WIDTH / HEIGHT, TXT SET BACK (D104)
                if (address == 0xBBE4)
                    GraphicsPaper = A;                             // GRA SET PAPER (D110)
                if (address == 0xBBCF)
                    (WindowLeft, WindowRight) = ((short)DE, (short)HL);
                else if (address == 0xBBD2)
                    (WindowTop, WindowBottom) = ((short)DE, (short)HL);
            }
            else if (address == 0xBC1D)
            {
                (int dot, byte dotMask) = DotPosition((short)DE, (short)HL);   // SCR DOT POSITION (D109)
                HL = (ushort)dot;
                C = dotMask;
                B = (byte)(PixelsPerByte - 1);
            }
            else if (address == 0xBC26)
            {
                HL = (ushort)((HL & 0x3800) != 0x3800 ? HL + 0x800 : HL - 0x3800 + 80);   // SCR NEXT LINE (D109)
            }
            else if (address == 0xBC29)
            {
                HL = (ushort)((HL & 0x3800) != 0 ? HL - 0x800 : HL + 0x3800 - 80);      // SCR PREV LINE (D109)
            }
            else if (address == 0xBC2C)
            {
                A = EncodeInk(A);                                  // SCR INK ENCODE (D109)
            }
            else if (address == 0xBBE7)
            {
                A = GraphicsPaper;                                 // GRA GET PAPER (D110)
            }
            else if (address == 0xBBE1)
            {
                A = GraphicsPen;                                   // GRA GET PEN (D107)
            }
            else if (address == 0xBBCC)
            {
                DE = 0;                                            // GRA GET ORIGIN : l'origine reste 0,0 ici (D107)
                HL = 0;
            }
            else if (address == 0xBBD5)
            {
                DE = (ushort)WindowLeft;                           // GRA GET W WIDTH (D107)
                HL = (ushort)WindowRight;
            }
            else if (address == 0xBBD8)
            {
                DE = (ushort)WindowTop;                            // GRA GET W HEIGHT (D107)
                HL = (ushort)WindowBottom;
            }
            else if (address is 0xBB81 or 0xBB84 or 0xBB7B or 0xBB7E or 0xBD19)
            {
                FirmwareCalls.Add(address);                        // TXT CUR ON / OFF, ENABLE / DISABLE, MC WAIT FLYBACK (D102)
                if (address == 0xBD19)
                    Clock += FlybackClock;                         // l'image suivante : le temps avance (SCROLL, D232)
            }
            else if (address == 0xBB60)
            {
                (byte col, byte row) = CursorMoves.Count > 0 ? CursorMoves[^1] : ((byte)1, (byte)1);
                CarryFlag = ScreenChars.TryGetValue((col, row), out byte shown);   // TXT RD CHAR (D076)
                A = shown;
            }
            else if (address == 0xBBA8)
            {
                CarryFlag = A >= FirstUserChar;                    // TXT SET MATRIX (D075)
                if (CarryFlag)
                    Matrices.Add((A, Memory[HL..(HL + 8)]));
            }
            else if (address == 0xBBA5)
            {
                HL = (ushort)(0x3800 + A * 8);                     // TXT GET MATRIX : dessin (mémoire vide ici)
                CarryFlag = A >= FirstUserChar;                    // retenue : caractère redessinable (D170)
                MatrixReads++;
            }
            else if (address == 0xBBFC)
            {
                GraphicChars.Add(Memory[(0x3800 + A * 8)..(0x3800 + A * 8 + 8)]);   // GRA WR CHAR : le dessin écrit (D170)
            }
            else if (address == 0xBBAB)
            {
                FirstUserChar = DE;                                // TXT SET M TABLE (D075)
                MatrixTables.Add((DE, HL));
            }
            else if (address == 0xB906)
            {
                A = 0;                                             // KL L ROM ENABLE : état d'avant
            }
            else if (address == 0xBB63)
            {
                Tags.Add(A != 0);                                  // TXT SET GRAPHIC (TAG, TAGOFF)
            }
            else if (address == 0xBB69)
            {
                H = 0;                                             // TXT GET WINDOW : gauche, droite, haut, bas (D073)
                D = (byte)(WindowWidth - 1);
                L = 0;
                E = 24;
            }
            else if (address == 0xBB87)
            {
                if (H > WindowWidth)                               // TXT VALIDATE (D072) : au-delà du bord droit,
                {                                                  // le caractère suivant ira à la ligne (D073)
                    L = (byte)(L + (H - 1) / WindowWidth);
                    H = (byte)((H - 1) % WindowWidth + 1);
                }
                CarryFlag = true;
            }
            else if (address == 0xBBB4)
            {
                SelectStream();                                    // TXT STR SELECT (D072)
            }
            else if (address == 0xBB66)
            {
                Windows.Add((CurrentStream, H, D, L, E));          // TXT WIN ENABLE (WINDOW, D072)
            }
            else if (address == 0xBBB7)
            {
                Swaps.Add((B, C));                                 // TXT SWAP STREAMS (WINDOW SWAP, D072)
            }
            else if (address == 0xBCAA)
            {
                if (SoundQueueModel)                               // SOUND QUEUE avec files (D082)
                {
                    int channel = (Memory[HL] & 1) != 0 ? 0 : (Memory[HL] & 2) != 0 ? 1 : 2;
                    int ticks = Math.Max(1, (Memory[HL + 7] | (Memory[HL + 8] << 8)) / 2);
                    CarryFlag = soundWaiting[channel].Count < 4;
                    if (CarryFlag)
                    {
                        Sounds.Add(Memory[HL..(HL + 9)]);
                        if (soundPlaying[channel] == 0)
                            soundPlaying[channel] = ticks;
                        else
                            soundWaiting[channel].Enqueue(ticks);
                    }
                }
                else
                {
                    Sounds.Add(Memory[HL..(HL + 9)]);              // SOUND QUEUE : toujours une place
                    CarryFlag = true;
                }
            }
            else if (address == 0xBCB0)
            {
                int channel = A == 1 ? 0 : A == 2 ? 1 : 2;         // SOUND ARM EVENT (ON SQ, D082)
                soundArmed[channel] = HL;
                KickSoundEvent(channel);
            }
            else if (address == 0xBCEC)
            {
                TickRoutine = 0;                                   // KL DEL TICKER (RUN "nom", D086)
            }
            else if (address == 0xBCA7)
            {
                SoundResets++;                                     // SOUND RESET (RUN "nom", D086)
            }
            else if (address == 0xBCAD)
            {
                A = SoundStatus;                                   // SOUND CHECK
            }
            else if (address == 0xBCB3)
            {
                Released.Add(A);                                   // SOUND RELEASE
            }
            else if (address == 0xBCBC || address == 0xBCBF)
            {
                Envelopes.Add((address == 0xBCBF, A, Memory[HL..(HL + 16)]));   // ENV / ENT
            }
            else if (address == 0xBC0B)
            {
                A = ScreenBaseHigh;                                // SCR GET LOCATION (D210) : écran, décalage 0
                HL = 0;
            }
            else if (address == FirmwareMaths.KlProbeRom)
            {
                A = 0x80;                                          // KL PROBE ROM : ROM 0 = BASIC
                H = FirmwareVersion;
                L = 0;
            }
            else if (FirmwareMathsCall(address))
            {
                // routine de calcul à virgule simulée
            }
            else if (address == 0xBD2B)
            {
                Printed.Append((char)A);                           // MC PRINT CHAR : l'imprimante prend le caractère (D100)
                CarryFlag = true;
            }
            else if (address == 0xBD0D)
            {
                DE = (ushort)(Clock >> 16);                        // KL TIME PLEASE : temps dans DEHL
                HL = (ushort)(Clock & 0xFFFF);
                Clock += ClockStep;
            }
            else
            {
                Push((ushort)pc);
                pc = address;
            }
            break;
        }
        while (false);
    }

}
