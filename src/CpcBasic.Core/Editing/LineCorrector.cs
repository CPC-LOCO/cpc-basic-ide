// Copyright (C) 2026 RetroPoke
// Ce programme est un logiciel libre : vous pouvez le redistribuer et/ou le modifier
// selon les termes de la licence publique générale GNU, version 3.
// Il est distribué sans aucune garantie. Voir le fichier LICENSE.

using CpcBasic.Core.Language;

namespace CpcBasic.Core.Editing;

/// <summary>
/// Une correction proposée par le correcteur ligne par ligne (D252) : la rangée de l'éditeur (à partir de 1), le signe à
/// mettre à la place des espaces qui précèdent la colonne Column (à partir de 1 ; ces espaces commencent à la colonne
/// Start), le message de l'erreur, la rangée telle qu'elle est (Current) et telle qu'elle sera (Replacement).
/// « INK 1,2 3 » devient « INK 1,2,3 » et « A=5 PRINT A » devient « A=5:PRINT A ».
/// </summary>
public sealed record LineCorrection(int Row, int Start, int Column, string Insert, string Message, string Current, string Replacement)
{
    /// <summary>Repère d'une correction passée (PASSER) : elle n'est plus proposée tant que la rangée ne change pas.</summary>
    public string Key => $"{Row}|{Column}|{Insert}|{Current}";

    /// <summary>
    /// Le changement dit en mots, pour ceux qui voient mal la différence entre les deux lignes :
    /// « Ajout d'une virgule juste avant « 3 ». »
    /// </summary>
    public string Explanation
    {
        get
        {
            string sign = Insert switch
            {
                "," => "d'une virgule",
                ";" => "d'un point-virgule",
                ":" => "de deux-points",
                _ => $"de « {Insert} »"
            };
            string after = new string(Current[(Column - 1)..].TakeWhile(c => !char.IsWhiteSpace(c)).Take(12).ToArray());
            return after.Length == 0 ? $"Ajout {sign} en fin de ligne." : $"Ajout {sign} juste avant « {after} ».";
        }
    }
}

/// <summary>
/// Correcteur ligne par ligne (D252, idée de l'utilisateur du 1er déc. 2026) : pour chaque erreur qui a une correction sûre
/// (D238, « EXEMPLE : »), la ligne actuelle et la ligne de remplacement ; l'éditeur les montre une par une avec ACCEPTER,
/// PASSER et FERMER. Seule la correction est ajoutée : les espaces et le reste de la ligne ne changent pas.
/// </summary>
public static class LineCorrector
{
    /// <summary>Les rangées du programme, comme le compilateur les compte.</summary>
    public static string[] Rows(string source) => source.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');

    /// <summary>
    /// Les corrections sûres des erreurs du programme ouvert (pas celles des autres fichiers, D087), rangée par rangée,
    /// de gauche à droite ; une seule par endroit.
    /// </summary>
    public static IReadOnlyList<LineCorrection> Find(string source, IEnumerable<Diagnostic> diagnostics)
    {
        string[] rows = Rows(source);
        var found = new Dictionary<(int, int), LineCorrection>();
        foreach (Diagnostic d in diagnostics)
        {
            if (d.File is not null || d.FixColumn is not int column || d.FixInsert is not string insert)
                continue;
            if (d.Line < 1 || d.Line > rows.Length)
                continue;
            string row = rows[d.Line - 1];
            if (column < 1 || column > row.Length + 1)
                continue;
            int start = column;
            while (start > 1 && row[start - 2] is ' ' or '\t')
                start--;
            found.TryAdd((d.Line, column),
                         new LineCorrection(d.Line, start, column, insert, d.Message, row,
                                            row[..(start - 1)] + insert + row[(column - 1)..]));
        }
        return found.Values.OrderBy(c => c.Row).ThenBy(c => c.Column).ToList();
    }

    /// <summary>La première correction qui n'a pas été passée, ou null s'il n'y en a plus.</summary>
    public static LineCorrection? Next(IReadOnlyList<LineCorrection> found, ISet<string> skipped) =>
        found.FirstOrDefault(c => !skipped.Contains(c.Key));

    /// <summary>
    /// Le programme avec la correction faite ; les fins de lignes ne changent pas. null si la rangée n'est plus celle
    /// qui a été montrée (programme changé entre-temps).
    /// </summary>
    public static string? Apply(string source, LineCorrection correction)
    {
        int offset = 0;
        for (int row = 1; row < correction.Row; row++)
        {
            int end = source.IndexOfAny(['\r', '\n'], offset);
            if (end < 0)
                return null;
            offset = end + (source[end] == '\r' && end + 1 < source.Length && source[end + 1] == '\n' ? 2 : 1);
        }
        int stop = source.IndexOfAny(['\r', '\n'], offset);
        if (stop < 0)
            stop = source.Length;
        if (source[offset..stop] != correction.Current)
            return null;
        return source[..(offset + correction.Start - 1)] + correction.Insert + source[(offset + correction.Column - 1)..];
    }
}
