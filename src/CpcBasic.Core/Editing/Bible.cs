// Copyright (C) 2026 RetroPoke
// Ce programme est un logiciel libre : vous pouvez le redistribuer et/ou le modifier
// selon les termes de la licence publique générale GNU, version 3.
// Il est distribué sans aucune garantie. Voir le fichier LICENSE.

using System.Text.RegularExpressions;

namespace CpcBasic.Core.Editing;

/// <summary>
/// La bible dans l'éditeur (D258) : quelle page de docs\bible parle d'un mot du programme. Chaque page commence par un
/// titre « # PLOT, PLOTR » : chaque morceau du titre (séparé par des virgules) donne une clé forte (« PLOT », « PLOTR »,
/// « ON ERROR GOTO », « PRINT #9 »), et chaque mot du titre une clé faible (WEND pour « WHILE … WEND »). On cherche
/// d'abord les trois mots qui suivent le curseur, puis deux, puis un ; les clés fortes avant les faibles.
/// </summary>
public sealed class BibleIndex
{
    /// <summary>Le sommaire de la bible (liste des pages par chapitre).</summary>
    public const string ContentsPage = "LISEZMOI.md";

    // un mot du langage : en majuscules, éventuellement après « | » et avec « $ » ; ou un numéro de fenêtre « #9 »
    static readonly Regex Token = new(@"(?<![A-Za-zÀ-ÿ0-9])\|?[A-Z][A-Z0-9]*\$?(?![a-zà-ÿ])|#\d+", RegexOptions.Compiled);

    readonly Dictionary<string, string> strong = new();
    readonly Dictionary<string, string> weak = new();

    public string Folder { get; }

    BibleIndex(string folder) => Folder = folder;

    /// <summary>Lit les titres de toutes les pages du dossier (le sommaire n'est pas une page de mot).</summary>
    public static BibleIndex Load(string folder)
    {
        var index = new BibleIndex(folder);
        var titles = new List<(string File, string Title)>();
        foreach (string file in Directory.GetFiles(folder, "*.md").OrderBy(f => f, StringComparer.Ordinal))
        {
            string name = Path.GetFileName(file);
            if (name == ContentsPage)
                continue;
            string? first = File.ReadLines(file).FirstOrDefault();
            if (first is not null && first.StartsWith('#'))
                titles.Add((name, first.TrimStart('#').Trim()));
        }
        foreach ((string file, string title) in titles)            // clés fortes d'abord, pour toutes les pages
            foreach (string part in title.Replace("★", "").Split(','))
            {
                string trimmed = part.Trim();
                string key = trimmed is "?" or "'" ? trimmed : string.Join(" ", Token.Matches(trimmed).Select(m => m.Value));
                if (key.Length > 0)
                    index.strong.TryAdd(key, file);
            }
        foreach ((string file, string title) in titles)
            foreach (Match m in Token.Matches(title))
                index.weak.TryAdd(m.Value, file);
        return index;
    }

    /// <summary>La page (nom du fichier) pour les mots qui commencent au curseur, ou null.</summary>
    public string? Find(IReadOnlyList<string> words)
    {
        if (words.Count == 0)
            return null;
        for (int n = Math.Min(3, words.Count); n >= 1; n--)
            if (strong.TryGetValue(string.Join(" ", words.Take(n)), out string? page))
                return page;
        return weak.TryGetValue(words[0], out string? fallback) ? fallback : null;
    }

    /// <summary>
    /// Les mots de la ligne à partir de celui qui est sous le curseur (index de 0 à la longueur de la ligne ; le mot
    /// juste avant le curseur compte aussi), trois au plus. « ù » compte comme « | » (CPC français, D133) ; « ? » et
    /// « ' » sont des mots à eux seuls. Liste vide : pas de mot sous le curseur.
    /// </summary>
    public static IReadOnlyList<string> WordsAt(string line, int caret)
    {
        string text = line.Replace('ù', '|').ToUpperInvariant();
        caret = Math.Clamp(caret, 0, text.Length);
        foreach (char symbol in new[] { '?', '\'' })
            if ((caret < text.Length && text[caret] == symbol) || (caret > 0 && text[caret - 1] == symbol
                && (caret == text.Length || !char.IsLetter(text[caret]))))
                return [symbol.ToString()];
        List<Match> tokens = Token.Matches(text).ToList();
        int at = tokens.FindIndex(m => m.Index <= caret && caret <= m.Index + m.Length);
        if (at < 0)
            return [];
        return tokens.Skip(at).Take(3).Select(m => m.Value).ToList();
    }

    /// <summary>Le premier exemple d'une page (bloc ```basic), ou null.</summary>
    public static string? FirstExample(string markdown)
    {
        Match m = Regex.Match(markdown.Replace("\r\n", "\n"), "```basic\n(.*?)```", RegexOptions.Singleline);
        return m.Success ? m.Groups[1].Value.TrimEnd('\n') : null;
    }
}
