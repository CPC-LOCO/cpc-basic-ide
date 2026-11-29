// Copyright (C) 2026 RetroPoke
// Ce programme est un logiciel libre : vous pouvez le redistribuer et/ou le modifier
// selon les termes de la licence publique générale GNU, version 3.
// Il est distribué sans aucune garantie. Voir le fichier LICENSE.

using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using CpcBasic.Core;
using CpcBasic.Core.Editing;

namespace CpcIde;

/// <summary>Un caractère du CPC dessiné en gros (8 x 8 points), jaune sur bleu comme l'éditeur.</summary>
sealed class GlyphView : Control
{
    readonly byte[] font;
    readonly int code;
    const int Dot = 3;

    public GlyphView(byte[] font, int code)
    {
        this.font = font;
        this.code = code;
        Width = 8 * Dot + 4;
        Height = 8 * Dot + 4;
    }

    public override void Render(DrawingContext context)
    {
        context.FillRectangle(new SolidColorBrush(Color.FromRgb(0, 0, 128)), new Rect(0, 0, Width, Height));
        var ink = new SolidColorBrush(Color.FromRgb(255, 255, 0));
        for (int row = 0; row < 8; row++)
        {
            byte bits = font[code * 8 + row];
            for (int x = 0; x < 8; x++)
                if ((bits & (0x80 >> x)) != 0)
                    context.FillRectangle(ink, new Rect(2 + x * Dot, 2 + row * Dot, Dot, Dot));
        }
    }
}

/// <summary>
/// Aide, planche des caractères (D228) : les 256 codes, 16 par ligne. Un clic montre le code (décimal, &amp;hex) ;
/// un bouton écrit CHR$(code) dans le programme. Nos propres dessins (aucune ROM d'Amstrad) ; un caractère que nous ne
/// dessinons pas point par point, mais dont on connaît l'équivalent (é, £, flèches...), est montré par cet équivalent,
/// selon la version du CPC choisie (française ou anglaise).
/// </summary>
public sealed class CharacterChartWindow : Window
{
    readonly TextBlock chosen = new() { FontSize = 18, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 16, 0) };
    readonly Button write = new() { FontSize = 16, MinHeight = 40, IsEnabled = false };
    int selected = -1;

    public CharacterChartWindow(CpcLanguage language, Action<string> insert)
    {
        Title = "Planche des caractères";
        SizeToContent = SizeToContent.WidthAndHeight;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;

        write.Click += (_, _) =>
        {
            if (selected >= 0)
                insert($"CHR$({selected})");
        };

        var note = new TextBlock
        {
            Text = $"CPC {CharacterSet.Name(language)}. Les codes 0 à 31 sont des commandes de l'écran (CHR$(7) fait un bip...).",
            FontSize = 15,
            TextWrapping = TextWrapping.Wrap,
            MaxWidth = 640,
            Margin = new Thickness(0, 0, 0, 8)
        };
        var bottom = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 8, 0, 0) };
        bottom.Children.Add(chosen);
        bottom.Children.Add(write);

        var panel = new StackPanel { Margin = new Thickness(16) };
        panel.Children.Add(note);
        panel.Children.Add(BuildGrid(language));
        panel.Children.Add(bottom);
        Content = new ScrollViewer { Content = panel };
        Select(-1);
    }

    Grid BuildGrid(CpcLanguage language)
    {
        byte[] font = CharacterChart.OwnFont();
        var grid = new Grid();
        for (int i = 0; i < 17; i++)
            grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        for (int i = 0; i < 17; i++)
            grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        for (int i = 0; i < 16; i++)
        {
            AddLabel(grid, $"+{i}", 0, i + 1);                  // colonnes : + 0 à + 15
            AddLabel(grid, $"{i * 16}", i + 1, 0);              // lignes : 0, 16, 32...
        }
        for (int code = 0; code < 256; code++)
        {
            int c = code;
            char? glyph = CharacterSet.Glyph(code, language);
            Control drawing = glyph is char g && (code > 126 || g != (char)code)
                ? new Border                                    // équivalent connu (é sur un CPC français, £, flèches...)
                {
                    Width = 28,
                    Height = 28,
                    Background = new SolidColorBrush(Color.FromRgb(0, 0, 128)),
                    Child = new TextBlock
                    {
                        Text = g.ToString(),
                        FontSize = 20,
                        FontWeight = FontWeight.Bold,
                        Foreground = new SolidColorBrush(Color.FromRgb(255, 255, 0)),
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center
                    }
                }
                : new GlyphView(font, code);
            var button = new Button
            {
                Content = drawing,
                Padding = new Thickness(1),
                Margin = new Thickness(1),
                Background = Brushes.Transparent
            };
            ToolTip.SetTip(button, CharacterChart.Describe(code));
            Avalonia.Automation.AutomationProperties.SetName(button, CharacterChart.Describe(code));
            button.Click += (_, _) => Select(c);
            Grid.SetRow(button, code / 16 + 1);
            Grid.SetColumn(button, code % 16 + 1);
            grid.Children.Add(button);
        }
        return grid;
    }

    static void AddLabel(Grid grid, string text, int row, int column)
    {
        var label = new TextBlock
        {
            Text = text,
            FontSize = 13,
            Margin = new Thickness(4, 2),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        Grid.SetRow(label, row);
        Grid.SetColumn(label, column);
        grid.Children.Add(label);
    }

    void Select(int code)
    {
        selected = code;
        chosen.Text = code < 0 ? "Cliquez sur un caractère." : CharacterChart.Describe(code);
        write.Content = code < 0 ? "Écrire dans le programme" : $"Écrire CHR$({code}) dans le programme";
        write.IsEnabled = code >= 0;
    }
}

/// <summary>Aide, planche des couleurs (D228) : les 27 encres du CPC, avec leur numéro et leur nom.</summary>
public sealed class PaletteWindow : Window
{
    public PaletteWindow()
    {
        Title = "Planche des couleurs";
        SizeToContent = SizeToContent.WidthAndHeight;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;

        var grid = new Grid();
        for (int i = 0; i < 3; i++)
            grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        for (int i = 0; i < 9; i++)
            grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        for (int ink = 0; ink < CpcPalette.Count; ink++)
        {
            (byte r, byte g, byte b) = CpcPalette.Rgb(ink);
            bool light = r * 3 + g * 6 + b > 900;               // texte noir sur les couleurs claires
            var cell = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(r, g, b)),
                BorderBrush = Brushes.Gray,
                BorderThickness = new Thickness(1),
                Width = 220,
                Height = 56,
                Margin = new Thickness(3),
                Child = new TextBlock
                {
                    Text = $"{ink} : {CpcPalette.Name(ink)}",
                    FontSize = 18,
                    Foreground = light ? Brushes.Black : Brushes.White,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(10, 0)
                }
            };
            Grid.SetRow(cell, ink % 9);                         // trois colonnes de 9 : 0 à 8, 9 à 17, 18 à 26
            Grid.SetColumn(cell, ink / 9);
            grid.Children.Add(cell);
        }

        var note = new TextBlock
        {
            Text = "INK stylo, couleur : par exemple INK 1,24 (jaune vif). BORDER couleur : par exemple BORDER 1.",
            FontSize = 15,
            Margin = new Thickness(3, 10, 3, 0),
            TextWrapping = TextWrapping.Wrap,
            MaxWidth = 680
        };
        var panel = new StackPanel { Margin = new Thickness(16) };
        panel.Children.Add(grid);
        panel.Children.Add(note);
        Content = panel;
    }
}
