// Copyright (C) 2026 RetroPoke
// Ce programme est un logiciel libre : vous pouvez le redistribuer et/ou le modifier
// selon les termes de la licence publique générale GNU, version 3.
// Il est distribué sans aucune garantie. Voir le fichier LICENSE.

using System.Text.RegularExpressions;

namespace CpcBasic.Core.Editing;

/// <summary>
/// Éditeur de caractères (D229, idée de l'utilisateur du 24 nov. 2026) : un dessin de 8 x 8 points (8 octets, du haut
/// vers le bas, bit 7 à gauche) devient une ligne SYMBOL du Locomotive, ajoutée au programme au numéro choisi.
/// </summary>
public static class CharacterDesign
{
    /// <summary>« 1000 SYMBOL 240,24,60,126,219,255,36,90,165 ».</summary>
    public static string SymbolLine(int number, int code, IReadOnlyList<byte> rows) =>
        $"{number} SYMBOL {code},{string.Join(",", rows)}";

    static readonly Regex Symbol = new(@"^\s*(\d+)\s+SYMBOL\s+(\d+)\s*((?:,\s*(?:&[0-9A-F]+|\d+)\s*){1,8})$",
                                       RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    /// <summary>
    /// Relit une ligne « N SYMBOL code, a, b... » (nombres, ou &amp;hex) : numéro, code et les 8 octets (ceux qui
    /// manquent valent 0, comme sur le CPC) ; null si la ligne n'est pas de cette forme.
    /// </summary>
    public static (int Number, int Code, byte[] Rows)? ReadSymbol(string line)
    {
        Match m = Symbol.Match(line.TrimEnd('\r'));
        if (!m.Success || !int.TryParse(m.Groups[1].Value, out int number) || !int.TryParse(m.Groups[2].Value, out int code)
            || code > 255)
            return null;
        byte[] rows = new byte[8];
        string[] values = m.Groups[3].Value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        for (int i = 0; i < values.Length; i++)
        {
            string v = values[i];
            int value = v.StartsWith('&') ? Convert.ToInt32(v[1..], 16) : int.Parse(v);
            if (value > 255)
                return null;
            rows[i] = (byte)value;
        }
        return (number, code, rows);
    }

    /// <summary>Décale le dessin d'un point (dx : -1 gauche, 1 droite ; dy : -1 haut, 1 bas) ; ce qui sort est perdu.</summary>
    public static byte[] Shift(IReadOnlyList<byte> rows, int dx, int dy)
    {
        byte[] result = new byte[8];
        for (int y = 0; y < 8; y++)
        {
            int from = y - dy;
            if (from is < 0 or > 7)
                continue;
            int value = rows[from];
            result[y] = (byte)(dx < 0 ? value << 1 : dx > 0 ? value >> 1 : value);
        }
        return result;
    }

    /// <summary>Miroir : gauche-droite (horizontal) ou haut-bas.</summary>
    public static byte[] Mirror(IReadOnlyList<byte> rows, bool leftRight)
    {
        byte[] result = new byte[8];
        for (int y = 0; y < 8; y++)
        {
            if (!leftRight)
            {
                result[y] = rows[7 - y];
                continue;
            }
            int value = 0;
            for (int x = 0; x < 8; x++)
                if ((rows[y] & (0x80 >> x)) != 0)
                    value |= 0x01 << x;
            result[y] = (byte)value;
        }
        return result;
    }

    /// <summary>Points allumés et éteints échangés.</summary>
    public static byte[] Invert(IReadOnlyList<byte> rows) => rows.Select(b => (byte)~b).ToArray();
}

/// <summary>
/// Place d'une ligne numérotée dans le programme (D229) : elle remplace la ligne qui a déjà ce numéro, sinon elle va
/// avant la première ligne de numéro plus grand, sinon à la fin. Rend la modification à faire dans le texte.
/// </summary>
public static class ProgramLinePlacer
{
    public static (int Offset, int Length, string Insert, bool Replaced) Place(string text, int number, string content)
    {
        string newLine = text.Contains("\r\n") ? "\r\n" : "\n";
        int offset = 0;
        while (offset <= text.Length)
        {
            int end = text.IndexOf('\n', offset);
            int lineEnd = end < 0 ? text.Length : end;
            string line = text[offset..lineEnd].TrimEnd('\r');
            if (DirectCommands.LeadingNumber(line, out _) is int n)
            {
                if (n == number)
                    return (offset, line.Length, content, true);
                if (n > number)
                    return (offset, 0, content + newLine, false);
            }
            if (end < 0)
                break;
            offset = end + 1;
        }
        // à la fin : après un retour à la ligne s'il en manque un (un texte vide reçoit la ligne seule)
        bool needsBreak = text.Length > 0 && !text.EndsWith('\n');
        return (text.Length, 0, (needsBreak ? newLine : "") + content, false);
    }

    /// <summary>Le numéro proposé : 10 de plus que le plus grand du programme (1000 s'il n'y en a pas).</summary>
    public static int Suggest(string text)
    {
        int max = text.Split('\n').Select(l => DirectCommands.LeadingNumber(l, out _) ?? 0).DefaultIfEmpty(0).Max();
        return max == 0 ? 1000 : Math.Min(max + 10, 65535);
    }
}
