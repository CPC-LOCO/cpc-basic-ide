// Copyright (C) 2026 RetroPoke
// Ce programme est un logiciel libre : vous pouvez le redistribuer et/ou le modifier
// selon les termes de la licence publique générale GNU, version 3.
// Il est distribué sans aucune garantie. Voir le fichier LICENSE.

namespace CpcBasic.Core.Output;

/// <summary>
/// Compactage des écrans et de la mémoire (PACK et UNPACK, D267), d'après le compacteur de zones d'écran de RetroPoke
/// (RSX ZIP et DEZIP, 2020) : un octet seul est écrit tel quel ; plusieurs octets pareils deviennent « jeton, nombre,
/// octet » ; en plus, « jeton, 0, nombre » recopie les octets de la ligne de points du dessus (traits verticaux, côtés
/// des boîtes...). Le jeton est l'octet le plus grand que l'image n'utilise pas (255 si elle les utilise tous).
/// Un rectangle de l'écran est lu ligne de points par ligne de points (la ligne suivante est à +&amp;800, ou revient
/// au rang de caractères suivant), un morceau de mémoire d'un seul tenant.
/// Fichier : « P », genre (0 mémoire, 1 écran), adresse de départ, début de l'écran (pour le déplacer), largeur en
/// octets (ou longueur), nombre de lignes, jeton, puis les données. Cette classe sert de référence aux tests du module
/// Z80 (PackRuntime), qui fait exactement les mêmes choix.
/// </summary>
public static class ScreenPack
{
    public const byte Magic = (byte)'P';
    public const int HeaderSize = 10;

    /// <summary>Ce qui est compacté : un rectangle de l'écran (Rect) ou un morceau de mémoire.</summary>
    public sealed record Area(bool Rect, int Start, int Base, int Width, int Rows);

    /// <summary>Tout l'écran qui commence à l'adresse donnée : 80 octets sur 200 lignes.</summary>
    public static Area Full(int screen) => new(true, screen & 0xFFFF, screen & 0xFFFF, 80, 200);

    /// <summary>Un morceau de mémoire de la longueur donnée (1 à 65535).</summary>
    public static Area Block(int start, int length) => new(false, start & 0xFFFF, start & 0xFFFF, length, 1);

    /// <summary>
    /// Un rectangle de l'écran en points du MODE (coin en haut à gauche, comme BOX), arrondi à l'octet en largeur ;
    /// null s'il sort de l'écran (160, 320 ou 640 points de large selon le MODE, 200 lignes).
    /// </summary>
    public static Area? Rectangle(int screen, int mode, int x, int y, int width, int height)
    {
        int shift = mode + 1;                                    // points par octet : 2, 4 ou 8
        if (x < 0 || y < 0 || width < 1 || height < 1 || x + width > 160 << mode || y + height > 200)
            return null;
        int left = x >> shift, right = (x + width - 1) >> shift;
        int start = screen + (y >> 3) * 80 + (y & 7) * 0x800 + left;
        return new Area(true, start & 0xFFFF, screen & 0xFFFF, right - left + 1, height);
    }

    /// <summary>L'adresse de la ligne de points du dessous, sur l'écran du CPC.</summary>
    public static int NextLine(int address) =>
        ((address & 0x3800) == 0x3800 ? address - 0x3800 + 80 : address + 0x800) & 0xFFFF;

    sealed class Cursor(Area area)
    {
        public int Cur = area.Start, Above, RowStart = area.Start, Column = area.Width, Rows = area.Rows;
        public bool HasAbove, Done;

        public Cursor Copy() => (Cursor)MemberwiseClone();

        public void Next()
        {
            Cur = (Cur + 1) & 0xFFFF;
            Above = (Above + 1) & 0xFFFF;
            if (--Column > 0)
                return;
            if (--Rows == 0)
            {
                Done = true;
                return;
            }
            Above = RowStart;
            RowStart = NextLine(RowStart);
            Cur = RowStart;
            Column = area.Width;
            HasAbove = true;
        }
    }

    /// <summary>Compacte la zone de la mémoire (64 Ko) : le contenu du fichier.</summary>
    public static byte[] Pack(byte[] memory, Area area)
    {
        var used = new bool[256];
        for (var c = new Cursor(area); !c.Done; c.Next())
            used[memory[c.Cur]] = true;
        int token = 255;
        while (token > 0 && used[token])
            token--;
        if (used[token])
            token = 255;

        var output = new List<byte>
        {
            Magic, (byte)(area.Rect ? 1 : 0), (byte)area.Start, (byte)(area.Start >> 8), (byte)area.Base, (byte)(area.Base >> 8),
            (byte)area.Width, (byte)(area.Width >> 8), (byte)area.Rows, (byte)token
        };
        var cursor = new Cursor(area);
        while (!cursor.Done)
        {
            byte value = memory[cursor.Cur];
            int run = RunLength(memory, cursor);
            int above = AboveLength(memory, cursor);
            int count;
            if (above >= 3 && above >= run)
            {
                output.AddRange([(byte)token, 0, (byte)above]);
                count = above;
            }
            else if (run >= 3 || value == token)
            {
                output.AddRange([(byte)token, (byte)run, value]);
                count = run;
            }
            else
            {
                output.Add(value);
                count = 1;
            }
            for (int i = 0; i < count; i++)
                cursor.Next();
        }
        return output.ToArray();
    }

    // Combien d'octets pareils à partir d'ici (1 à 255)
    static int RunLength(byte[] memory, Cursor start)
    {
        Cursor c = start.Copy();
        byte value = memory[c.Cur];
        int n = 1;
        while (n < 255)
        {
            c.Next();
            if (c.Done || memory[c.Cur] != value)
                break;
            n++;
        }
        return n;
    }

    // Combien d'octets pareils à ceux de la ligne du dessus à partir d'ici (0 à 255)
    static int AboveLength(byte[] memory, Cursor start)
    {
        if (!start.HasAbove)
            return 0;
        Cursor c = start.Copy();
        int n = 0;
        while (n < 255 && !c.Done && memory[c.Cur] == memory[c.Above])
        {
            n++;
            c.Next();
        }
        return n;
    }

    /// <summary>
    /// Décompacte dans la mémoire (64 Ko). Avec une adresse : un écran est remis dans l'écran qui commence à cette
    /// adresse (même place), un morceau de mémoire à cette adresse. Rend faux si ce n'est pas un fichier de PACK.
    /// </summary>
    public static bool Unpack(byte[] data, byte[] memory, int? address = null) => Unpack(data, memory, address, null);

    /// <summary>
    /// Décompacte un fichier d'écran avec son coin en haut à gauche en x, y (points du MODE, x arrondi à l'octet), dans
    /// l'écran qui commence à l'adresse. Rend faux si ce n'est pas un fichier d'écran de PACK, ou s'il sortirait de l'écran.
    /// </summary>
    public static bool Unpack(byte[] data, byte[] memory, int address, int x, int y, int mode) =>
        Unpack(data, memory, address, (x, y, mode));

    static bool Unpack(byte[] data, byte[] memory, int? address, (int X, int Y, int Mode)? corner)
    {
        if (data.Length < HeaderSize || data[0] != Magic)
            return false;
        bool rect = data[1] != 0;
        int start = data[2] | data[3] << 8, screen = data[4] | data[5] << 8;
        int width = data[6] | data[7] << 8, rows = data[8], token = data[9];
        if (corner is { } place)
        {
            (int x, int y, int mode) = place;
            int left = x >> (mode + 1);
            if (!rect || x < 0 || y < 0 || left + width > 80 || y + rows > 200)
                return false;
            start = (address!.Value + (y >> 3) * 80 + (y & 7) * 0x800 + left) & 0xFFFF;
        }
        else if (address is int at)
            start = rect ? (start - screen + at) & 0xFFFF : at & 0xFFFF;
        var c = new Cursor(new Area(rect, start, screen, width, rows));
        int pos = HeaderSize;
        int Get() => pos < data.Length ? data[pos++] : 0;
        void Put(int value)
        {
            if (c.Done)
                return;
            memory[c.Cur] = (byte)value;
            c.Next();
        }
        while (!c.Done && pos < data.Length)
        {
            int value = Get();
            if (value != token)
            {
                Put(value);
                continue;
            }
            int n = Get();
            if (n == 0)
            {
                int k = Get();
                for (int i = 0; i < k && !c.Done; i++)
                    Put(memory[c.Above]);
            }
            else
            {
                int b = Get();
                for (int i = 0; i < n; i++)
                    Put(b);
            }
        }
        return true;
    }
}
