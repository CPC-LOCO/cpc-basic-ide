// Copyright (C) 2026 RetroPoke
// Ce programme est un logiciel libre : vous pouvez le redistribuer et/ou le modifier
// selon les termes de la licence publique générale GNU, version 3.
// Il est distribué sans aucune garantie. Voir le fichier LICENSE.

using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using CpcBasic.Core.Editing;

namespace CpcIde;

/// <summary>
/// Outils, éditeur de caractères (D229) : une grille de 8 x 8 cases (un clic allume ou éteint un point), le code du
/// caractère et un numéro de ligne ; « Ajouter au programme » écrit la ligne SYMBOL à sa place (elle remplace celle
/// qui a déjà ce numéro, après une question). « Reprendre la ligne du curseur » relit une ligne SYMBOL du programme.
/// </summary>
public sealed class CharacterEditorWindow : Window
{
    static readonly IBrush Off = new SolidColorBrush(Color.FromRgb(0, 0, 128));
    static readonly IBrush On = new SolidColorBrush(Color.FromRgb(255, 255, 0));

    readonly byte[] rows = new byte[8];
    readonly Button[,] cells = new Button[8, 8];
    readonly GlyphView preview;
    readonly TextBox code = new() { Text = "240", Width = 80, FontSize = 18 };
    readonly TextBox number = new() { Width = 100, FontSize = 18 };
    readonly TextBlock line = new() { FontSize = 18, FontFamily = new FontFamily("Consolas, Courier New, monospace"), Margin = new Thickness(0, 8) };
    readonly TextBlock note = new() { FontSize = 15, TextWrapping = TextWrapping.Wrap, MaxWidth = 620 };
    readonly Func<string> programText;
    readonly Func<string> cursorLine;
    readonly Func<int, string, bool, System.Threading.Tasks.Task<bool>> addLine;

    /// <param name="programText">Le texte du programme (pour proposer un numéro de ligne).</param>
    /// <param name="cursorLine">La ligne où est le curseur dans l'éditeur.</param>
    /// <param name="addLine">Écrit la ligne (numéro, texte, fenêtre qui pose la question) ; rend faux si annulé.</param>
    public CharacterEditorWindow(Func<string> programText, Func<string> cursorLine,
                                 Func<int, string, bool, System.Threading.Tasks.Task<bool>> addLine)
    {
        this.programText = programText;
        this.cursorLine = cursorLine;
        this.addLine = addLine;
        Title = "Éditeur de caractères";
        SizeToContent = SizeToContent.WidthAndHeight;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        number.Text = ProgramLinePlacer.Suggest(programText()).ToString();
        preview = new GlyphView(rows, 0);

        var grid = new Grid { Margin = new Thickness(0, 0, 16, 0) };
        for (int i = 0; i < 8; i++)
        {
            grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        }
        for (int y = 0; y < 8; y++)
            for (int x = 0; x < 8; x++)
            {
                int cx = x, cy = y;
                var cell = new Button { Width = 40, Height = 40, Margin = new Thickness(1), Background = Off };
                Avalonia.Automation.AutomationProperties.SetName(cell, $"point colonne {x + 1}, ligne {y + 1}");
                cell.Click += (_, _) =>
                {
                    rows[cy] ^= (byte)(0x80 >> cx);
                    Refresh();
                };
                Grid.SetRow(cell, y);
                Grid.SetColumn(cell, x);
                grid.Children.Add(cell);
                cells[x, y] = cell;
            }

        var tools = new StackPanel { Spacing = 6 };
        tools.Children.Add(new TextBlock { Text = "Taille réelle :", FontSize = 15 });
        tools.Children.Add(preview);
        tools.Children.Add(Tool("Effacer", () => Array.Clear(rows)));
        tools.Children.Add(Tool("Inverser", () => Set(CharacterDesign.Invert(rows))));
        tools.Children.Add(Tool("Miroir ↔", () => Set(CharacterDesign.Mirror(rows, true))));
        tools.Children.Add(Tool("Miroir ↕", () => Set(CharacterDesign.Mirror(rows, false))));
        var arrows = new WrapPanel { MaxWidth = 200 };
        arrows.Children.Add(Tool("←", () => Set(CharacterDesign.Shift(rows, -1, 0))));
        arrows.Children.Add(Tool("→", () => Set(CharacterDesign.Shift(rows, 1, 0))));
        arrows.Children.Add(Tool("↑", () => Set(CharacterDesign.Shift(rows, 0, -1))));
        arrows.Children.Add(Tool("↓", () => Set(CharacterDesign.Shift(rows, 0, 1))));
        tools.Children.Add(new TextBlock { Text = "Décaler :", FontSize = 15 });
        tools.Children.Add(arrows);

        var top = new StackPanel { Orientation = Orientation.Horizontal };
        top.Children.Add(grid);
        top.Children.Add(tools);

        var fields = new WrapPanel();
        fields.Children.Add(Label("Caractère (0 à 255) :"));
        fields.Children.Add(code);
        fields.Children.Add(Label("   Numéro de ligne :"));
        fields.Children.Add(number);
        code.TextChanged += (_, _) => Refresh();
        number.TextChanged += (_, _) => Refresh();

        var add = new Button { Content = "Ajouter au programme", FontSize = 16, MinHeight = 40, Margin = new Thickness(0, 0, 8, 0) };
        add.Click += async (_, _) =>
        {
            if (!TryValues(out int c, out int n))
                return;
            if (await addLine(n, CharacterDesign.SymbolLine(n, c, rows), true))
                number.Text = Math.Min(n + 10, 65535).ToString();
        };
        var read = new Button { Content = "Reprendre la ligne du curseur", FontSize = 16, MinHeight = 40 };
        read.Click += (_, _) =>
        {
            if (CharacterDesign.ReadSymbol(cursorLine()) is { } symbol)
            {
                Set(symbol.Rows);
                code.Text = symbol.Code.ToString();
                number.Text = symbol.Number.ToString();
                Refresh();
            }
            else
            {
                note.Text = "La ligne du curseur n'est pas une ligne « numéro SYMBOL caractère, valeurs » : rien n'est repris.";
            }
        };
        var buttons = new StackPanel { Orientation = Orientation.Horizontal };
        buttons.Children.Add(add);
        buttons.Children.Add(read);

        var panel = new StackPanel { Margin = new Thickness(16), Spacing = 8 };
        panel.Children.Add(top);
        panel.Children.Add(fields);
        panel.Children.Add(line);
        panel.Children.Add(note);
        panel.Children.Add(buttons);
        Content = panel;
        Refresh();
    }

    static TextBlock Label(string text) => new() { Text = text, FontSize = 16, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 6, 0) };

    Button Tool(string text, Action action)
    {
        var button = new Button { Content = text, FontSize = 16, MinHeight = 36, MinWidth = 44, Margin = new Thickness(0, 0, 4, 4) };
        button.Click += (_, _) =>
        {
            action();
            Refresh();
        };
        return button;
    }

    void Set(byte[] values) => values.CopyTo(rows, 0);

    bool TryValues(out int c, out int n)
    {
        bool okCode = int.TryParse(code.Text, out c) && c is >= 0 and <= 255;
        bool okNumber = int.TryParse(number.Text, out n) && n is >= 1 and <= 65535;
        return okCode && okNumber;
    }

    void Refresh()
    {
        for (int y = 0; y < 8; y++)
            for (int x = 0; x < 8; x++)
                cells[x, y].Background = (rows[y] & (0x80 >> x)) != 0 ? On : Off;
        preview.InvalidateVisual();

        if (!TryValues(out int c, out int n))
        {
            line.Text = "";
            note.Text = "Le caractère va de 0 à 255, le numéro de ligne de 1 à 65535.";
            return;
        }
        line.Text = CharacterDesign.SymbolLine(n, c, rows);
        note.Text = c >= 240
            ? $"Ensuite, PRINT CHR$({c}) montre le dessin."
            : $"Sur le CPC, seuls les caractères 240 à 255 se redéfinissent tout de suite : pour {c}, écrivez avant, " +
              $"une seule fois au début du programme, SYMBOL AFTER {c} (ou plus petit).";
    }
}
