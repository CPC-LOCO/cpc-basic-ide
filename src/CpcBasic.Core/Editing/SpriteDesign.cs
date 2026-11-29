// Copyright (C) 2026 RetroPoke
// Ce programme est un logiciel libre : vous pouvez le redistribuer et/ou le modifier
// selon les termes de la licence publique générale GNU, version 3.
// Il est distribué sans aucune garantie. Voir le fichier LICENSE.

using System.Text.RegularExpressions;

namespace CpcBasic.Core.Editing;

/// <summary>
/// Éditeur de sprites (D230, idée de l'utilisateur du 24 nov. 2026) : un dessin de 16 x 16 points au plus, chaque point
/// « . » (le décor reste visible) ou un stylo 0 à 9, A à F (D198), devient des lignes DEFSPR ajoutées au programme.
/// 8 rangées par ligne BASIC au plus (une ligne reste courte) ; les lignes suivantes ont les numéros qui suivent (N, N+1),
/// pour que les DEFSPR du même numéro se suivent dans le programme et forment un seul dessin.
/// </summary>
public static class SpriteDesign
{
    public const int MaxSize = 16;
    public const int RowsPerLine = 8;

    /// <summary>Encres des stylos 0 à 15 au démarrage du CPC (la première couleur pour les stylos qui clignotent).</summary>
    public static readonly IReadOnlyList<int> DefaultInks = [1, 24, 20, 6, 26, 0, 2, 8, 10, 12, 14, 16, 18, 22, 1, 16];

    /// <summary>Nombre de stylos du MODE : 16, 4 ou 2.</summary>
    public static int Pens(int mode) => mode switch { 0 => 16, 1 => 4, _ => 2 };

    /// <summary>Les lignes DEFSPR du dessin, à partir du numéro donné.</summary>
    public static IReadOnlyList<string> Lines(int number, int sprite, IReadOnlyList<string> rows)
    {
        var lines = new List<string>();
        for (int i = 0; i < rows.Count; i += RowsPerLine)
            lines.Add($"{number + i / RowsPerLine} DEFSPR {sprite}," +
                      string.Join(",", rows.Skip(i).Take(RowsPerLine).Select(r => $"\"{r}\"")));
        return lines;
    }

    static readonly Regex Line = new(@"^\s*(\d+)\s+DEFSPR\s+(\d+)\s*((?:,\s*""[.0-9A-Fa-f]*""\s*)+)$",
                                     RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    static (int Number, int Sprite, List<string> Rows)? ReadOne(string line)
    {
        Match m = Line.Match(line.TrimEnd('\r'));
        if (!m.Success || !int.TryParse(m.Groups[1].Value, out int number) || !int.TryParse(m.Groups[2].Value, out int sprite))
            return null;
        var rows = Regex.Matches(m.Groups[3].Value, "\"([^\"]*)\"").Select(x => x.Groups[1].Value.ToUpperInvariant()).ToList();
        return (number, sprite, rows);
    }

    /// <summary>
    /// Relit le dessin qui commence à la ligne donnée de l'éditeur (comptée à partir de 0) : cette ligne DEFSPR et celles
    /// du même numéro de sprite qui la suivent. Null si ce n'est pas une ligne DEFSPR, ou si le dessin est trop grand ou
    /// n'a pas la même largeur partout.
    /// </summary>
    public static (int Number, int Sprite, List<string> Rows)? Read(IReadOnlyList<string> lines, int index)
    {
        if (index < 0 || index >= lines.Count || ReadOne(lines[index]) is not { } first)
            return null;
        var rows = new List<string>(first.Rows);
        for (int i = index + 1; i < lines.Count; i++)
        {
            if (ReadOne(lines[i]) is not { } next || next.Sprite != first.Sprite)
                break;
            rows.AddRange(next.Rows);
        }
        if (rows.Count == 0 || rows.Count > MaxSize || rows[0].Length is 0 or > MaxSize || rows.Any(r => r.Length != rows[0].Length))
            return null;
        return (first.Number, first.Sprite, rows);
    }

    /// <summary>Décale le dessin d'un point ; ce qui sort est perdu, ce qui entre est « . ».</summary>
    public static List<string> Shift(IReadOnlyList<string> rows, int dx, int dy)
    {
        int width = rows[0].Length;
        var result = new List<string>();
        for (int y = 0; y < rows.Count; y++)
        {
            int from = y - dy;
            if (from < 0 || from >= rows.Count)
            {
                result.Add(new string('.', width));
                continue;
            }
            string row = rows[from];
            result.Add(dx > 0 ? "." + row[..^1] : dx < 0 ? row[1..] + "." : row);
        }
        return result;
    }

    /// <summary>Miroir gauche-droite ou haut-bas.</summary>
    public static List<string> Mirror(IReadOnlyList<string> rows, bool leftRight) =>
        leftRight ? rows.Select(r => new string(r.Reverse().ToArray())).ToList() : rows.Reverse().ToList();

    /// <summary>Le dessin à une autre taille : ce qui dépasse est coupé, ce qui manque est « . ».</summary>
    public static List<string> Resize(IReadOnlyList<string> rows, int width, int height)
    {
        var result = new List<string>();
        for (int y = 0; y < height; y++)
        {
            string row = y < rows.Count ? rows[y] : "";
            result.Add(row.Length >= width ? row[..width] : row + new string('.', width - row.Length));
        }
        return result;
    }
}
