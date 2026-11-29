// Copyright (C) 2026 RetroPoke
// Ce programme est un logiciel libre : vous pouvez le redistribuer et/ou le modifier
// selon les termes de la licence publique générale GNU, version 3.
// Il est distribué sans aucune garantie. Voir le fichier LICENSE.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using CpcBasic.Core.Editing;

namespace CpcIde;

/// <summary>
/// Outils, éditeur de sprites (D230) : jusqu'à 16 x 16 points ; on choisit un stylo (ou « . » : le décor reste
/// visible), puis un clic sur une case la peint. Le MODE choisit le nombre de stylos (16, 4 ou 2) et la forme des points
/// (larges en MODE 0, fins en MODE 2) ; les couleurs sont celles du CPC au démarrage. « Ajouter au programme » écrit les
/// lignes DEFSPR à leur place ; « Reprendre la ligne du curseur » relit un dessin du programme.
/// </summary>
/// <summary>
/// Aperçu du sprite (D230) : à peu près à la taille de l'écran du CPC (un point du MODE 1 = 2 x 2 points du PC, deux fois
/// plus large en MODE 0, deux fois plus fin en MODE 2), sur le papier du CPC (stylo 0) ; « . » laisse voir le papier.
/// </summary>
sealed class SpritePreview : Control
{
    public IReadOnlyList<string> Rows { get; set; } = [];
    public int Mode { get; set; }
    public Func<char, int, IBrush>? Paint { get; set; }

    public void Update()
    {
        Width = SpriteDesign.MaxSize * 6 + 8;                   // la place du plus grand sprite en MODE 0
        Height = SpriteDesign.MaxSize * 3 + 8;
        InvalidateVisual();
    }

    public override void Render(DrawingContext context)
    {
        if (Paint is null)
            return;
        context.FillRectangle(Paint('0', Mode), new Rect(0, 0, Bounds.Width, Bounds.Height));
        double dotWidth = Mode switch { 0 => 6, 1 => 3, _ => 1.5 };
        const double dotHeight = 3;
        for (int y = 0; y < Rows.Count; y++)
            for (int x = 0; x < Rows[y].Length; x++)
                if (Rows[y][x] != '.')
                    context.FillRectangle(Paint(Rows[y][x], Mode), new Rect(4 + x * dotWidth, 4 + y * dotHeight, dotWidth, dotHeight));
    }
}

public sealed class SpriteEditorWindow : Window
{
    const int Cell = 28;
    static readonly IBrush Decor = new SolidColorBrush(Color.FromRgb(70, 70, 70));

    List<string> rows = SpriteDesign.Resize([], 8, 8);
    readonly Button[,] cells = new Button[SpriteDesign.MaxSize, SpriteDesign.MaxSize];
    readonly StackPanel palette = new() { Orientation = Orientation.Horizontal };
    readonly ComboBox mode = new() { FontSize = 16, ItemsSource = new[] { "MODE 0 (16 stylos)", "MODE 1 (4 stylos)", "MODE 2 (2 stylos)" }, SelectedIndex = 0 };
    readonly TextBox sprite = new() { Text = "1", Width = 60, FontSize = 18 };
    readonly TextBox width = new() { Text = "8", Width = 60, FontSize = 18 };
    readonly TextBox height = new() { Text = "8", Width = 60, FontSize = 18 };
    readonly TextBox number = new() { Width = 100, FontSize = 18 };
    readonly TextBlock lines = new() { FontSize = 15, FontFamily = new FontFamily("Consolas, Courier New, monospace"), TextWrapping = TextWrapping.Wrap, MaxWidth = 760 };
    readonly TextBlock note = new() { FontSize = 15, TextWrapping = TextWrapping.Wrap, MaxWidth = 760 };
    char pen = '1';
    readonly SpritePreview preview = new() { Paint = Brush, HorizontalAlignment = HorizontalAlignment.Left };

    /// <param name="programText">Le texte du programme (pour proposer un numéro de ligne).</param>
    /// <param name="cursor">Les lignes du programme et celle du curseur (comptée à partir de 0).</param>
    /// <param name="addLine">Écrit une ligne (numéro, texte) à sa place ; rend faux si la personne garde l'ancienne.</param>
    public SpriteEditorWindow(Func<string> programText, Func<(string[] Lines, int Index)> cursor, Func<int, string, Task<bool>> addLine)
    {
        Title = "Éditeur de sprites";
        SizeToContent = SizeToContent.WidthAndHeight;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        number.Text = ProgramLinePlacer.Suggest(programText()).ToString();

        var grid = new Grid { Margin = new Thickness(0, 0, 16, 0) };
        for (int i = 0; i < SpriteDesign.MaxSize; i++)
        {
            grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        }
        for (int y = 0; y < SpriteDesign.MaxSize; y++)
            for (int x = 0; x < SpriteDesign.MaxSize; x++)
            {
                int cx = x, cy = y;
                var cell = new Button { Height = Cell, Margin = new Thickness(0.5), Padding = new Thickness(0) };
                Avalonia.Automation.AutomationProperties.SetName(cell, $"point colonne {x + 1}, ligne {y + 1}");
                cell.Click += (_, _) =>
                {
                    char[] row = rows[cy].ToCharArray();
                    row[cx] = row[cx] == pen ? '.' : pen;        // un deuxième clic avec le même stylo efface
                    rows[cy] = new string(row);
                    Refresh();
                };
                Grid.SetRow(cell, y);
                Grid.SetColumn(cell, x);
                grid.Children.Add(cell);
                cells[x, y] = cell;
            }

        var tools = new StackPanel { Spacing = 6 };
        tools.Children.Add(new TextBlock { Text = "Aperçu :", FontSize = 15 });
        tools.Children.Add(preview);
        tools.Children.Add(Tool("Effacer", () => rows = SpriteDesign.Resize([], rows[0].Length, rows.Count)));
        tools.Children.Add(Tool("Miroir ↔", () => rows = SpriteDesign.Mirror(rows, true)));
        tools.Children.Add(Tool("Miroir ↕", () => rows = SpriteDesign.Mirror(rows, false)));
        tools.Children.Add(new TextBlock { Text = "Décaler :", FontSize = 15 });
        var arrows = new WrapPanel { MaxWidth = 200 };
        arrows.Children.Add(Tool("←", () => rows = SpriteDesign.Shift(rows, -1, 0)));
        arrows.Children.Add(Tool("→", () => rows = SpriteDesign.Shift(rows, 1, 0)));
        arrows.Children.Add(Tool("↑", () => rows = SpriteDesign.Shift(rows, 0, -1)));
        arrows.Children.Add(Tool("↓", () => rows = SpriteDesign.Shift(rows, 0, 1)));
        tools.Children.Add(arrows);

        var top = new StackPanel { Orientation = Orientation.Horizontal };
        top.Children.Add(grid);
        top.Children.Add(tools);

        var settingsRow = new WrapPanel();
        settingsRow.Children.Add(mode);
        settingsRow.Children.Add(Label("   Sprite (1 à 16) :"));
        settingsRow.Children.Add(sprite);
        settingsRow.Children.Add(Label("   Largeur :"));
        settingsRow.Children.Add(width);
        settingsRow.Children.Add(Label("   Hauteur :"));
        settingsRow.Children.Add(height);
        settingsRow.Children.Add(Label("   Numéro de ligne :"));
        settingsRow.Children.Add(number);
        mode.SelectionChanged += (_, _) => { BuildPalette(); Refresh(); };
        foreach (TextBox box in new[] { sprite, number })
            box.TextChanged += (_, _) => Refresh();
        foreach (TextBox box in new[] { width, height })
            box.TextChanged += (_, _) =>
            {
                if (ParseSize(width) is int w && ParseSize(height) is int h)
                    rows = SpriteDesign.Resize(rows, w, h);
                Refresh();
            };

        var add = new Button { Content = "Ajouter au programme", FontSize = 16, MinHeight = 40, Margin = new Thickness(0, 0, 8, 0) };
        add.Click += async (_, _) =>
        {
            if (!TryValues(out int s, out int n))
                return;
            IReadOnlyList<string> text = SpriteDesign.Lines(n, s, rows);
            for (int i = 0; i < text.Count; i++)
                if (!await addLine(n + i, text[i]))
                    return;
            number.Text = Math.Min(n + 10, 65535).ToString();
        };
        var read = new Button { Content = "Reprendre la ligne du curseur", FontSize = 16, MinHeight = 40 };
        read.Click += (_, _) =>
        {
            (string[] programLines, int index) = cursor();
            if (SpriteDesign.Read(programLines, index) is { } design)
            {
                rows = design.Rows;
                sprite.Text = design.Sprite.ToString();
                number.Text = design.Number.ToString();
                width.Text = rows[0].Length.ToString();
                height.Text = rows.Count.ToString();
                rows = design.Rows;
                Refresh();
            }
            else
            {
                note.Text = "La ligne du curseur n'est pas le début d'un dessin « numéro DEFSPR sprite, \"ligne\"... » : rien n'est repris.";
            }
        };
        var buttons = new StackPanel { Orientation = Orientation.Horizontal };
        buttons.Children.Add(add);
        buttons.Children.Add(read);

        var panel = new StackPanel { Margin = new Thickness(16), Spacing = 8 };
        panel.Children.Add(settingsRow);
        panel.Children.Add(palette);
        panel.Children.Add(top);
        panel.Children.Add(lines);
        panel.Children.Add(note);
        panel.Children.Add(buttons);
        Content = new ScrollViewer { Content = panel };
        BuildPalette();
        Refresh();
    }

    int Mode => Math.Max(0, mode.SelectedIndex);

    static int? ParseSize(TextBox box) => int.TryParse(box.Text, out int v) && v is >= 1 and <= SpriteDesign.MaxSize ? v : null;

    static IBrush Brush(char point, int mode)
    {
        if (point == '.')
            return Decor;
        int p = Convert.ToInt32(point.ToString(), 16) % SpriteDesign.Pens(mode);
        (byte r, byte g, byte b) = CpcPalette.Rgb(SpriteDesign.DefaultInks[p]);
        return new SolidColorBrush(Color.FromRgb(r, g, b));
    }

    void BuildPalette()
    {
        palette.Children.Clear();
        palette.Children.Add(Label("Stylo :"));
        string pens = "." + "0123456789ABCDEF"[..SpriteDesign.Pens(Mode)];
        if (!pens.Contains(pen))
            pen = '1';
        foreach (char p in pens)
        {
            char c = p;
            var button = new Button
            {
                Content = p == '.' ? ". décor" : p.ToString(),
                FontSize = 16,
                MinWidth = 40,
                MinHeight = 36,
                Margin = new Thickness(0, 0, 4, 0),
                Background = Brush(p, Mode),
                Foreground = p == '.' ? Brushes.White : Brushes.Black,
                BorderThickness = new Thickness(p == pen ? 3 : 1),
                BorderBrush = p == pen ? Brushes.Red : Brushes.Gray
            };
            Avalonia.Automation.AutomationProperties.SetName(button, p == '.' ? "décor, point transparent" : $"stylo {p}");
            button.Click += (_, _) =>
            {
                pen = c;
                BuildPalette();
            };
            palette.Children.Add(button);
        }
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

    bool TryValues(out int s, out int n)
    {
        bool okSprite = int.TryParse(sprite.Text, out s) && s is >= 1 and <= 16;
        bool okNumber = int.TryParse(number.Text, out n) && n is >= 1 and <= 65534;
        return okSprite && okNumber;
    }

    void Refresh()
    {
        double cellWidth = Mode switch { 0 => Cell * 2, 1 => Cell, _ => Cell / 2.0 };   // forme des points du MODE
        for (int y = 0; y < SpriteDesign.MaxSize; y++)
            for (int x = 0; x < SpriteDesign.MaxSize; x++)
            {
                Button cell = cells[x, y];
                bool inside = y < rows.Count && x < rows[0].Length;
                cell.IsVisible = inside;
                if (!inside)
                    continue;
                cell.Width = cellWidth;
                cell.Background = Brush(rows[y][x], Mode);
            }
        preview.Rows = rows.ToList();
        preview.Mode = Mode;
        preview.Update();

        if (!TryValues(out int s, out int n))
        {
            lines.Text = "";
            note.Text = "Le sprite va de 1 à 16, la largeur et la hauteur de 1 à 16, le numéro de ligne de 1 à 65534.";
            return;
        }
        lines.Text = string.Join("\n", SpriteDesign.Lines(n, s, rows));
        int tooBig = rows.SelectMany(r => r).Count(c => c != '.' && Convert.ToInt32(c.ToString(), 16) >= SpriteDesign.Pens(Mode));
        note.Text = (tooBig > 0 ? $"Attention : {tooBig} point(s) ont un stylo que le MODE {Mode} n'a pas. " : "") +
                    $"Ensuite, SPRITE {s}, x, y montre le sprite (en MODE {Mode}). Un deuxième clic avec le même stylo efface le point.";
    }
}
