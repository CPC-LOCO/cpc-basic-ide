// Copyright (C) 2026 RetroPoke
// Ce programme est un logiciel libre : vous pouvez le redistribuer et/ou le modifier
// selon les termes de la licence publique générale GNU, version 3.
// Il est distribué sans aucune garantie. Voir le fichier LICENSE.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using CpcBasic.Core.Editing;

namespace CpcIde;

/// <summary>
/// Une page de la bible dans l'éditeur (D258) : le Markdown de docs\bible mis en forme simplement (titres, listes,
/// tableaux, exemples en caractères à chasse fixe, gras et `code`). Boutons : « Essayer l'exemple » (le premier exemple
/// de la page dans un nouveau programme), « Sommaire » (la liste des pages, chaque nom ouvre sa page), « Fermer » (Échap).
/// Taille du texte et contraste élevé de l'éditeur.
/// </summary>
public sealed class BibleWindow : Window
{
    readonly string folder;
    readonly double fontSize;
    readonly IBrush back, fore, codeBack, codeFore, accent;
    readonly StackPanel body = new() { Margin = new Avalonia.Thickness(24, 16) };
    readonly ScrollViewer scroller;
    readonly Button tryButton;
    readonly Action<string> tryExample;
    string? example;

    public BibleWindow(string folder, string page, double fontSize, bool highContrast, Action<string> tryExample)
    {
        this.folder = folder;
        this.fontSize = fontSize;
        this.tryExample = tryExample;
        Width = 900;
        Height = 700;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;

        back = Brush(highContrast ? "#000000" : "#FFFFFF");
        fore = Brush(highContrast ? "#FFFFFF" : "#000000");
        codeBack = Brush(highContrast ? "#000000" : "#000080");
        codeFore = Brush(highContrast ? "#FFFFFF" : "#FFFF00");
        accent = Brush(highContrast ? "#FFFF00" : "#000080");
        Background = back;
        foreach (string state in new[] { "", "PointerOver", "Pressed" })   // boutons lisibles en contraste élevé (D252)
        {
            Resources["ButtonBackground" + state] = Brush(highContrast ? (state == "" ? "#000000" : "#404040")
                                                                       : (state == "" ? "#E8E8E8" : "#D0D0D0"));
            Resources["ButtonForeground" + state] = fore;
            Resources["ButtonBorderBrush" + state] = fore;
        }

        tryButton = MakeButton("Essayer l'exemple (E)", () =>
        {
            if (example is not null)
            {
                tryExample(example);
                Close();
            }
        });
        Button contents = MakeButton("Sommaire (S)", () => ShowPage(BibleIndex.ContentsPage));
        Button close = MakeButton("Fermer (Échap)", Close);
        close.IsCancel = true;

        var buttons = new WrapPanel { Orientation = Orientation.Horizontal, Margin = new Avalonia.Thickness(24, 12, 24, 4) };
        buttons.Children.Add(tryButton);
        buttons.Children.Add(contents);
        buttons.Children.Add(close);

        scroller = new ScrollViewer { Content = body };
        var dock = new DockPanel();
        DockPanel.SetDock(buttons, Dock.Top);
        dock.Children.Add(buttons);
        dock.Children.Add(scroller);
        Content = dock;

        KeyDown += (_, e) =>
        {
            if (e.Key == Key.E && example is not null)
            {
                e.Handled = true;
                tryExample(example);
                Close();
            }
            else if (e.Key == Key.S)
            {
                e.Handled = true;
                ShowPage(BibleIndex.ContentsPage);
            }
        };

        ShowPage(page);
    }

    static IBrush Brush(string color) => new SolidColorBrush(Color.Parse(color));

    Button MakeButton(string text, Action action)
    {
        var button = new Button
        {
            Content = text,
            FontSize = fontSize,
            MinHeight = 44,
            Padding = new Avalonia.Thickness(14, 6),
            Margin = new Avalonia.Thickness(0, 0, 8, 8),
            BorderThickness = new Avalonia.Thickness(2),
            VerticalContentAlignment = VerticalAlignment.Center
        };
        button.Click += (_, _) => action();
        return button;
    }

    /// <summary>Affiche une page du dossier de la bible (nom du fichier, par exemple « BOX.md »).</summary>
    void ShowPage(string page)
    {
        body.Children.Clear();
        string path = Path.Combine(folder, page);
        string text;
        try
        {
            text = File.ReadAllText(path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            body.Children.Add(Paragraph($"La page {page} est introuvable dans {folder}."));
            return;
        }
        example = BibleIndex.FirstExample(text);
        tryButton.IsEnabled = example is not null;
        Title = "Bible : " + (text.Split('\n')[0].TrimStart('#').Trim());
        Render(text.Replace("\r\n", "\n").Split('\n'));
        scroller.Offset = new Avalonia.Vector(0, 0);
    }

    void Render(string[] lines)
    {
        var table = new List<string[]>();
        var code = new List<string>();
        bool inCode = false;

        void FlushTable()
        {
            if (table.Count > 0)
                body.Children.Add(Table(table));
            table.Clear();
        }

        foreach (string raw in lines)
        {
            string line = raw.TrimEnd();
            if (line.StartsWith("```"))
            {
                if (inCode)
                {
                    body.Children.Add(Code(string.Join("\n", code)));
                    code.Clear();
                }
                inCode = !inCode;
                continue;
            }
            if (inCode)
            {
                code.Add(raw);
                continue;
            }
            if (line.StartsWith('|'))
            {
                string[] cells = line.Trim('|').Split('|');
                if (!Regex.IsMatch(line, @"^\|[-\s|:]+\|$"))         // la ligne |---|---| ne s'affiche pas
                    table.Add(cells);
                continue;
            }
            FlushTable();
            if (line.Length == 0)
                continue;
            if (line.StartsWith("# "))
                body.Children.Add(Heading(line[2..], 1.6));
            else if (line.StartsWith("## "))
                body.Children.Add(Heading(line[3..], 1.25));
            else if (Regex.Match(line, @"^- \[(.+)\]\((.+\.md)\)$") is { Success: true } link)
                body.Children.Add(Link(link.Groups[1].Value, link.Groups[2].Value));
            else if (line.StartsWith("- "))
                body.Children.Add(Paragraph("•  " + line[2..], 18));
            else if (line.StartsWith("> "))
                body.Children.Add(Paragraph(line[2..]));
            else
                body.Children.Add(Paragraph(line));
        }
        FlushTable();
    }

    Control Heading(string text, double scale) => new TextBlock
    {
        Text = text,
        FontSize = fontSize * scale,
        FontWeight = FontWeight.Bold,
        Foreground = accent,
        TextWrapping = TextWrapping.Wrap,
        Margin = new Avalonia.Thickness(0, 14, 0, 8)
    };

    // un paragraphe : **gras** et `code` mis en forme
    TextBlock Paragraph(string text, double indent = 0)
    {
        var block = new SelectableTextBlock
        {
            FontSize = fontSize,
            Foreground = fore,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Avalonia.Thickness(indent, 0, 0, 8)
        };
        var inlines = new InlineCollection();
        foreach (Match part in Regex.Matches(text, @"\*\*(.+?)\*\*|`(.+?)`|[^*`]+|[*`]"))
        {
            if (part.Groups[1].Success)
                inlines.Add(new Run(part.Groups[1].Value) { FontWeight = FontWeight.Bold });
            else if (part.Groups[2].Success)
                inlines.Add(new Run(part.Groups[2].Value) { FontFamily = new FontFamily("Consolas, Courier New, monospace") });
            else
                inlines.Add(new Run(part.Value));
        }
        block.Inlines = inlines;
        return block;
    }

    Control Code(string text) => new Border
    {
        Background = codeBack,
        BorderBrush = fore,
        BorderThickness = new Avalonia.Thickness(1),
        Padding = new Avalonia.Thickness(10, 6),
        Margin = new Avalonia.Thickness(0, 0, 0, 10),
        Child = new SelectableTextBlock
        {
            Text = text,
            FontFamily = new FontFamily("Consolas, Courier New, monospace"),
            FontSize = fontSize,
            Foreground = codeFore,
            TextWrapping = TextWrapping.Wrap
        }
    };

    Control Table(List<string[]> rows)
    {
        var grid = new Grid { Margin = new Avalonia.Thickness(0, 0, 0, 10) };
        int columns = 0;
        foreach (string[] row in rows)
            columns = Math.Max(columns, row.Length);
        for (int c = 0; c < columns; c++)
            grid.ColumnDefinitions.Add(new ColumnDefinition(c == columns - 1 ? GridLength.Star : GridLength.Auto));
        for (int r = 0; r < rows.Count; r++)
        {
            grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            for (int c = 0; c < rows[r].Length; c++)
            {
                TextBlock cell = Paragraph(rows[r][c].Trim());
                cell.Margin = new Avalonia.Thickness(0, 0, 18, 4);
                if (r == 0)
                    cell.FontWeight = FontWeight.Bold;
                Grid.SetRow(cell, r);
                Grid.SetColumn(cell, c);
                grid.Children.Add(cell);
            }
        }
        return grid;
    }

    Control Link(string text, string page)
    {
        var button = MakeButton(text, () => ShowPage(page));
        button.HorizontalAlignment = HorizontalAlignment.Left;
        button.MinHeight = 0;
        button.Margin = new Avalonia.Thickness(18, 0, 0, 4);
        return button;
    }
}
