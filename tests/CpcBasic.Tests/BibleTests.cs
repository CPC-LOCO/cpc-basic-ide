// Copyright (C) 2026 RetroPoke
// Ce programme est un logiciel libre : vous pouvez le redistribuer et/ou le modifier
// selon les termes de la licence publique générale GNU, version 3.
// Il est distribué sans aucune garantie. Voir le fichier LICENSE.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using CpcBasic.Core;
using CpcBasic.Core.Language;
using CpcBasic.Core.Libraries;
using Xunit;

namespace CpcBasic.Tests;

/// <summary>
/// La bible (docs\bible, D006, D257) : chaque exemple (bloc ```basic) doit se compiler sans erreur.
/// </summary>
public class BibleTests
{
    static string ProjectFolder(params string[] parts)
    {
        for (DirectoryInfo? folder = new(AppContext.BaseDirectory); folder is not null; folder = folder.Parent)
        {
            string candidate = Path.Combine(new[] { folder.FullName }.Concat(parts).ToArray());
            if (Directory.Exists(candidate))
                return candidate;
        }
        throw new DirectoryNotFoundException(string.Join("\\", parts) + " introuvable");
    }

    static string BibleFolder() => ProjectFolder("docs", "bible");

    // les commandes des bibliothèques du projet (STAR...) font partie de la bible
    static readonly CompilerOptions Options = new(Libraries: LibraryCatalog.Load(ProjectFolder("bibliotheques"), null));

    public static IEnumerable<object[]> Examples()
    {
        foreach (string file in Directory.GetFiles(BibleFolder(), "*.md").OrderBy(f => f))
        {
            string text = File.ReadAllText(file).Replace("\r\n", "\n");
            int n = 0;
            foreach (Match block in Regex.Matches(text, "```basic\n(.*?)```", RegexOptions.Singleline))
                yield return [Path.GetFileName(file), ++n, block.Groups[1].Value];
        }
    }

    [Theory]
    [MemberData(nameof(Examples))]
    public void Chaque_exemple_de_la_bible_se_compile(string page, int number, string source)
    {
        AnalysisResult analysis = BasicAnalyzer.Analyze(source, Options);
        Assert.False(analysis.HasErrors,
                     $"{page}, exemple {number} : " + string.Join(" / ", analysis.Diagnostics.Select(d => d.Message)));
    }

    [Fact]
    public void La_bible_a_des_exemples() => Assert.NotEmpty(Examples());
}
