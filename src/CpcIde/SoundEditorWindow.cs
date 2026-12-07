// Copyright (C) 2026 RetroPoke
// Ce programme est un logiciel libre : vous pouvez le redistribuer et/ou le modifier
// selon les termes de la licence publique générale GNU, version 3.
// Il est distribué sans aucune garantie. Voir le fichier LICENSE.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using CpcBasic.Core.Editing;

namespace CpcIde;

/// <summary>
/// Une courbe (D263, D264) : une valeur par centième de seconde, de 0 (en bas) à 1 (en haut), sur toute la durée du son
/// (10 secondes au plus). Sert pour le volume et pour la hauteur.
/// </summary>
sealed class SoundCurve : Control
{
    public double[] Values { get; set; } = [];
    static readonly IBrush Back = new SolidColorBrush(Color.FromRgb(20, 20, 20));
    static readonly IPen GridPen = new Pen(new SolidColorBrush(Color.FromRgb(70, 70, 70)), 1);
    readonly IPen trace;

    public SoundCurve(Color color)
    {
        Width = 640;
        Height = 56;
        trace = new Pen(new SolidColorBrush(color), 2);
    }

    public override void Render(DrawingContext context)
    {
        context.FillRectangle(Back, new Rect(0, 0, Width, Height));
        double top = 4, bottom = Height - 4;
        for (int i = 0; i <= 3; i++)
        {
            double y = bottom - (bottom - top) * i / 3;
            context.DrawLine(GridPen, new Point(0, y), new Point(Width, y));
        }
        if (Values.Length == 0)
            return;
        double step = Width / Values.Length;
        Point? previous = null;
        for (int t = 0; t < Values.Length; t++)
        {
            double y = bottom - (bottom - top) * Math.Clamp(Values[t], 0, 1);
            var start = new Point(t * step, y);
            if (previous is { } p)
                context.DrawLine(trace, p, start);
            var end = new Point((t + 1) * step, y);
            context.DrawLine(trace, start, end);
            previous = end;
        }
    }
}

/// <summary>
/// Les parties d'une enveloppe (ENV ou ENT, D263, D264) : numéro, jusqu'à 5 parties de trois cases, et des modèles tout
/// prêts rangés à droite (la fenêtre reste moins haute).
/// </summary>
sealed class SectionsPanel : StackPanel
{
    public readonly TextBox Number = new() { Text = "1", Width = 60, FontSize = 16, MinHeight = 28, Padding = new Thickness(6, 2) };
    public readonly TextBox[,] Cells = new TextBox[SoundDesign.MaxSections, 3];
    public readonly StackPanel Models = new() { Spacing = 2, Margin = new Thickness(12, 0, 0, 0) };

    public SectionsPanel(string name, string stepsHead, Action changed, Control? extra = null)
    {
        Spacing = 4;
        Margin = new Thickness(24, 0, 0, 0);
        var numberRow = SoundEditorWindow.Row(SoundEditorWindow.Label($"Numéro de l'{name} (1 à 15) :"), Number);
        if (extra is not null)
            numberRow.Children.Add(extra);
        Children.Add(numberRow);
        Number.TextChanged += (_, _) => changed();
        var grid = new Grid();
        for (int c = 0; c < 4; c++)
            grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        for (int r = 0; r <= SoundDesign.MaxSections; r++)
            grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        string[] heads = ["", stepsHead, "Écart (-128 à 127)", "Durée d'un pas"];
        for (int c = 0; c < 4; c++)
            Place(grid, SoundEditorWindow.Label(heads[c]), 0, c);
        for (int r = 0; r < SoundDesign.MaxSections; r++)
        {
            Place(grid, SoundEditorWindow.Label($"Partie {r + 1} :"), r + 1, 0);
            for (int c = 0; c < 3; c++)
            {
                var box = new TextBox { Width = 80, FontSize = 16, MinHeight = 28, Padding = new Thickness(6, 2), Margin = new Thickness(0, 1, 10, 1), HorizontalAlignment = HorizontalAlignment.Left };
                Avalonia.Automation.AutomationProperties.SetName(box, $"{name}, partie {r + 1}, {heads[c + 1]}");
                box.TextChanged += (_, _) => changed();
                Cells[r, c] = box;
                Place(grid, box, r + 1, c + 1);
            }
        }
        Models.Children.Add(SoundEditorWindow.Label("Modèles tout prêts :"));
        Children.Add(SoundEditorWindow.Row(grid, Models));
    }

    static void Place(Grid grid, Control control, int row, int column)
    {
        Grid.SetRow(control, row);
        Grid.SetColumn(control, column);
        grid.Children.Add(control);
    }

    public void AddModel(string text, Action action)
    {
        var button = new Button { Content = text, FontSize = 15, MinHeight = 28, MinWidth = 170, Padding = new Thickness(8, 2), Margin = new Thickness(0) };
        button.Click += (_, _) => action();
        Models.Children.Add(button);
    }

    /// <summary>Met des parties (pas, écart, durée) dans les cases ; les autres sont vidées.</summary>
    public void Show(IReadOnlyList<(int Steps, int Size, int Pause)> parts)
    {
        for (int r = 0; r < SoundDesign.MaxSections; r++)
        {
            bool used = r < parts.Count;
            Cells[r, 0].Text = used ? parts[r].Steps.ToString() : "";
            Cells[r, 1].Text = used ? parts[r].Size.ToString() : "";
            Cells[r, 2].Text = used ? parts[r].Pause.ToString() : "";
        }
    }

    /// <summary>Les parties remplies ; null et un message si une case est fausse ou une partie à moitié remplie.</summary>
    public List<(int Steps, int Size, int Pause)>? Read(string name, out string? error)
    {
        error = null;
        var result = new List<(int, int, int)>();
        for (int r = 0; r < SoundDesign.MaxSections; r++)
        {
            string[] text = [Cells[r, 0].Text ?? "", Cells[r, 1].Text ?? "", Cells[r, 2].Text ?? ""];
            if (Array.TrueForAll(text, string.IsNullOrWhiteSpace))
                continue;
            if (!int.TryParse(text[0], out int steps) || !int.TryParse(text[1], out int size) || !int.TryParse(text[2], out int pause))
            {
                error = $"Partie {r + 1} de l'{name} : écrivez un nombre dans chacune des trois cases.";
                return null;
            }
            result.Add((steps, size, pause));
        }
        return result;
    }

    /// <summary>Le texte de toutes les cases (numéro compris), pour la prochaine ouverture de la fenêtre.</summary>
    public string[] Save()
    {
        var all = new List<string> { Number.Text ?? "" };
        foreach (TextBox box in Cells)
            all.Add(box.Text ?? "");
        return all.ToArray();
    }

    public void Restore(string[] saved)
    {
        Number.Text = saved[0];
        int i = 1;
        for (int r = 0; r < SoundDesign.MaxSections; r++)
            for (int c = 0; c < 3; c++)
                Cells[r, c].Text = saved[i++];
    }
}

/// <summary>
/// Outils, éditeur de bruitages (D262) : on règle un son (canaux, note ou période, durée, volume, bruit), « Écouter » le
/// joue tout de suite sur le PC (imitation de la puce sonore du CPC), « Ajouter au programme » écrit les lignes à leur
/// place ; « Reprendre la ligne du curseur » relit une ligne SOUND du programme (et ses ENV et ENT). Étape 2 (D263) :
/// ENV, le volume qui change ; étape 3 (D264) : ENT, la hauteur qui change ; chacune avec sa courbe et ses modèles.
/// </summary>
public sealed class SoundEditorWindow : Window
{
    readonly CheckBox channelA = new() { Content = "A", FontSize = 16, IsChecked = true, Margin = new Thickness(0, 0, 8, 0) };
    readonly CheckBox channelB = new() { Content = "B", FontSize = 16, Margin = new Thickness(0, 0, 8, 0) };
    readonly CheckBox channelC = new() { Content = "C", FontSize = 16, Margin = new Thickness(0, 0, 8, 0) };
    readonly ComboBox note = new() { FontSize = 16, ItemsSource = SoundDesign.NoteNames, SelectedIndex = 0 };
    readonly ComboBox octave = new() { FontSize = 16, ItemsSource = new[] { "-3", "-2", "-1", "0", "1", "2", "3", "4" }, SelectedIndex = 3 };
    readonly TextBox period = new() { Text = "478", Width = 80, FontSize = 18 };
    readonly TextBox duration = new() { Text = "50", Width = 90, FontSize = 18 };
    readonly Slider volume = new() { Minimum = 0, Maximum = 15, Value = 12, Width = 240, TickFrequency = 1, IsSnapToTickEnabled = true, SmallChange = 1, LargeChange = 1 };
    readonly TextBlock volumeLabel = Label("Volume (0 à 15) :");
    readonly TextBlock volumeValue = new() { FontSize = 16, VerticalAlignment = VerticalAlignment.Center, Width = 30 };
    readonly TextBox noise = new() { Text = "0", Width = 60, FontSize = 18 };
    readonly TextBox number = new() { Width = 100, FontSize = 18 };
    readonly TextBlock periodInfo = new() { FontSize = 15, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 0, 0, 0) };
    readonly TextBlock durationInfo = new() { FontSize = 15, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 0, 0, 0) };
    readonly CheckBox useEnv = new() { Content = "Le volume change pendant le son (ENV)", FontSize = 16 };
    readonly CheckBox useEnt = new() { Content = "La hauteur change pendant le son (ENT)", FontSize = 16 };
    readonly CheckBox entRepeat = new() { Content = "recommence tant que le son dure (ENT -numéro)", FontSize = 16, Margin = new Thickness(16, 0, 0, 0) };
    readonly SectionsPanel envPanel;
    readonly SectionsPanel entPanel;
    readonly SoundCurve volumeCurve = new(Color.FromRgb(80, 230, 80)) { HorizontalAlignment = HorizontalAlignment.Left };
    readonly SoundCurve toneCurve = new(Color.FromRgb(90, 180, 255)) { HorizontalAlignment = HorizontalAlignment.Left };
    readonly WrapPanel toneCurveRow;
    readonly TextBlock help;
    readonly TextBlock lines = new() { FontSize = 18, FontFamily = new FontFamily("Consolas, Courier New, monospace"), TextWrapping = TextWrapping.Wrap, MaxWidth = 760 };
    readonly TextBlock note2 = new() { FontSize = 15, TextWrapping = TextWrapping.Wrap, MaxWidth = 760 };
    byte[]? playing;                                             // gardé tant que Windows joue le son
    bool loading = true;                                         // pendant que les cases se remplissent
    // Les derniers réglages, retrouvés quand la fenêtre est rouverte (remarque de l'utilisateur, 6 déc. 2026)
    static SoundSettings? last;
    static bool lastUseEnv, lastUseEnt, lastRepeat;
    static string[]? lastEnv, lastEnt;
    // Le bruitage (D265) : les sons ajoutés, gardés aussi jusqu'à la fermeture de l'éditeur
    static readonly List<SoundSettings> effect = [];
    readonly ListBox effectList = new() { FontSize = 16, FontFamily = new FontFamily("Consolas, Courier New, monospace"), MaxHeight = 150, MinWidth = 420 };
    readonly TextBlock effectInfo = new() { FontSize = 15, TextWrapping = TextWrapping.Wrap, MaxWidth = 760 };

    /// <param name="programText">Le texte du programme (pour proposer un numéro de ligne, et retrouver ENV et ENT).</param>
    /// <param name="cursorLine">Le texte de la ligne du curseur.</param>
    /// <param name="addLine">Écrit une ligne (numéro, texte) à sa place ; rend faux si la personne garde l'ancienne.</param>
    public SoundEditorWindow(Func<string> programText, Func<string> cursorLine, Func<int, string, Task<bool>> addLine)
    {
        Title = "Éditeur de bruitages";
        SizeToContent = SizeToContent.WidthAndHeight;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        number.Text = ProgramLinePlacer.Suggest(programText()).ToString();

        envPanel = new SectionsPanel("enveloppe de volume", "Pas (0 à 127)", Refresh);
        envPanel.AddModel("S'éteint", () => EnvModel(15, 0, (15, -1, 4)));
        envPanel.AddModel("Monte", () => EnvModel(0, 0, (15, 1, 4)));
        envPanel.AddModel("Monte puis s'éteint", () => EnvModel(0, 0, (15, 1, 1), (15, -1, 4)));
        envPanel.AddModel("Coup sec", () => EnvModel(15, 0, (1, 0, 3), (15, -1, 1)));
        envPanel.AddModel("Tremble", () => EnvModel(12, -10, (1, -4, 5), (1, 4, 5)));

        entPanel = new SectionsPanel("enveloppe de ton", "Pas (0 à 239)", Refresh, entRepeat);
        entPanel.AddModel("Monte (plus aigu)", () => EntModel(false, (50, -4, 1)));
        entPanel.AddModel("Descend (plus grave)", () => EntModel(false, (50, 4, 1)));
        entPanel.AddModel("Sirène", () => EntModel(true, (20, -5, 2), (20, 5, 2)));
        entPanel.AddModel("Vibrato", () => EntModel(true, (2, -2, 2), (4, 2, 2), (2, -2, 2)));
        entPanel.AddModel("Chute", () => EntModel(false, (40, 20, 1)));

        var channels = Row(Label("Canaux :"), channelA, channelB, channelC,
                           Label("(un son par canal coché ; A seul suffit le plus souvent)"));
        var tone = Row(Label("Note :"), note, Label("  octave :"), octave, Label("   ou période (0 à 4095) :"), period, periodInfo);
        var length = Row(Label("Durée en centièmes de seconde :"), duration, durationInfo);
        var loudness = Row(volumeLabel, volume, volumeValue);
        var noiseRow = Row(Label("Bruit (0 à 31, 0 = sans bruit) :"), noise,
                           Label("  petit nombre = bruit aigu (souffle), grand = bruit grave (grondement)"));
        var numberRow = Row(Label("Numéro de ligne :"), number);
        toneCurveRow = Row(Label("Hauteur\npendant\nle son :"), toneCurve);
        Avalonia.Automation.AutomationProperties.SetName(volume, "volume, de 0 à 15");

        foreach (CheckBox box in new[] { channelA, channelB, channelC, useEnv, useEnt, entRepeat })
            box.IsCheckedChanged += (_, _) => Refresh();
        note.SelectionChanged += (_, _) => ChooseNote();
        octave.SelectionChanged += (_, _) => ChooseNote();
        foreach (TextBox box in new[] { period, duration, noise, number })
            box.TextChanged += (_, _) => Refresh();
        volume.PropertyChanged += (_, e) =>
        {
            if (e.Property == RangeBase.ValueProperty)
                Refresh();
        };

        var listen = new Button { Content = "Écouter (Ctrl+E)", FontSize = 16, MinHeight = 40, Margin = new Thickness(0, 0, 8, 0) };
        listen.Click += (_, _) => Listen();
        var stop = new Button { Content = "Arrêter", FontSize = 16, MinHeight = 40, Margin = new Thickness(0, 0, 8, 0) };
        stop.Click += (_, _) => Stop();
        var add = new Button { Content = "Ajouter ce son au programme", FontSize = 16, MinHeight = 40, Margin = new Thickness(0, 0, 8, 0) };
        add.Click += async (_, _) =>
        {
            if (Values() is not { } s || !int.TryParse(number.Text, out int n) || n is < 1 or > 65533)
                return;
            IReadOnlyList<string> text = SoundDesign.Lines(n, s);
            for (int i = 0; i < text.Count; i++)
                if (!await addLine(n + i, text[i]))
                    return;
            number.Text = Math.Min(n + 10, 65533).ToString();
        };
        var read = new Button { Content = "Reprendre la ligne du curseur", FontSize = 16, MinHeight = 40 };
        read.Click += (_, _) =>
        {
            if (SoundDesign.Read(cursorLine(), programText()) is { } found)
            {
                ShowSound(found.Sound);
                number.Text = found.Number.ToString();
                Refresh();
            }
            else
            {
                note2.Text = "La ligne du curseur n'est pas une ligne « numéro SOUND canaux, période, durée, volume » écrite en " +
                             "nombres (avec ENV ou ENT, leurs lignes doivent être dans le programme) : rien n'est repris.";
            }
        };

        // le bruitage : plusieurs sons (D265)
        var toEffect = Small("Ajouter ce son au bruitage");
        toEffect.Click += (_, _) =>
        {
            if (Values() is not { } s)
                return;
            if (effect.Count >= SoundDesign.MaxSounds)
            {
                effectInfo.Text = $"Un bruitage a {SoundDesign.MaxSounds} sons au plus.";
                return;
            }
            effect.Add(s);
            RefreshEffect(effect.Count - 1);
        };
        var replace = Small("Remplacer le son choisi");
        replace.Click += (_, _) =>
        {
            if (Values() is { } s && effectList.SelectedIndex is int i and >= 0)
            {
                effect[i] = s;
                RefreshEffect(i);
            }
        };
        var remove = Small("Retirer le son choisi");
        remove.Click += (_, _) =>
        {
            if (effectList.SelectedIndex is int i and >= 0)
            {
                effect.RemoveAt(i);
                RefreshEffect(Math.Min(i, effect.Count - 1));
            }
        };
        var clear = Small("Tout retirer");
        clear.Click += (_, _) =>
        {
            effect.Clear();
            RefreshEffect(-1);
        };
        var listenAll = Small("Écouter le bruitage (Ctrl+B)");
        listenAll.Click += (_, _) => ListenEffect();
        var addAll = Small("Ajouter le bruitage au programme");
        addAll.Click += async (_, _) =>
        {
            if (effect.Count == 0 || SoundDesign.CheckMany(effect) is not null || !int.TryParse(number.Text, out int n) || n is < 1)
                return;
            IReadOnlyList<string> text = SoundDesign.LinesMany(n, effect);
            if (n + text.Count - 1 > 65535)
                return;
            for (int i = 0; i < text.Count; i++)
                if (!await addLine(n + i, text[i]))
                    return;
            number.Text = Math.Min(n + text.Count + 9, 65533).ToString();
        };
        // choisir un son de la liste le remet dans les réglages, pour l'écouter seul ou le changer
        effectList.SelectionChanged += (_, _) =>
        {
            if (effectList.SelectedIndex is int i and >= 0 && i < effect.Count && !loading)
            {
                ShowSound(effect[i]);
                Refresh();
            }
        };
        Avalonia.Automation.AutomationProperties.SetName(effectList, "les sons du bruitage");

        var panel = new StackPanel { Margin = new Thickness(16, 10, 16, 10), Spacing = 6 };
        panel.Children.Add(channels);
        panel.Children.Add(tone);
        panel.Children.Add(length);
        panel.Children.Add(loudness);
        panel.Children.Add(noiseRow);
        panel.Children.Add(useEnv);
        panel.Children.Add(envPanel);
        panel.Children.Add(useEnt);
        panel.Children.Add(entPanel);
        help = Label("Durée d'un pas en centièmes de seconde ; les parties vides ne comptent pas. Un modèle de volume change " +
                               "aussi le volume et la durée ; pour la hauteur, un écart négatif rend le son plus aigu.");
        help.TextWrapping = TextWrapping.Wrap;
        help.MaxWidth = 900;
        panel.Children.Add(help);
        panel.Children.Add(Row(Label("Volume\npendant\nle son :"), volumeCurve));
        panel.Children.Add(toneCurveRow);
        panel.Children.Add(numberRow);
        panel.Children.Add(lines);
        panel.Children.Add(note2);
        panel.Children.Add(Row(listen, stop, add, read));
        panel.Children.Add(Label("Bruitage : plusieurs sons. Sur un même canal, ils se suivent ; sur des canaux différents, ils jouent ensemble."));
        var effectButtons = new StackPanel { Spacing = 2, Margin = new Thickness(12, 0, 0, 0) };
        foreach (Button b in new[] { toEffect, replace, remove, clear, listenAll, addAll })
            effectButtons.Children.Add(b);
        panel.Children.Add(Row(effectList, effectButtons));
        panel.Children.Add(effectInfo);
        Content = new ScrollViewer { Content = panel };
        KeyDown += (_, e) =>
        {
            if (e.Key == Key.E && e.KeyModifiers.HasFlag(KeyModifiers.Control))
            {
                Listen();
                e.Handled = true;
            }
            else if (e.Key == Key.B && e.KeyModifiers.HasFlag(KeyModifiers.Control))
            {
                ListenEffect();
                e.Handled = true;
            }
        };
        Closed += (_, _) => Stop();
        // jamais plus grande que l'écran (petits écrans, Windows réglé à 125 % ou 150 %) : les lignes passent à la
        // ligne, et au-delà de la hauteur, la barre de défilement prend le relais
        Opened += (_, _) =>
        {
            if (Screens.ScreenFromVisual(this) is { } screen)
            {
                MaxHeight = screen.WorkingArea.Height / screen.Scaling - 40;
                MaxWidth = screen.WorkingArea.Width / screen.Scaling - 20;   // petit écran : les lignes passent à la ligne
            }
        };
        if (last is { } previous)
        {
            ShowSound(previous);
            useEnv.IsChecked = lastUseEnv;
            useEnt.IsChecked = lastUseEnt;
            entRepeat.IsChecked = lastRepeat;
            if (lastEnv is not null)
                envPanel.Restore(lastEnv);
            if (lastEnt is not null)
                entPanel.Restore(lastEnt);
        }
        loading = false;
        Refresh();
        RefreshEffect(-1);
    }

    static Button Small(string text) =>
        new() { Content = text, FontSize = 15, MinHeight = 30, MinWidth = 260, Padding = new Thickness(8, 2), Margin = new Thickness(0) };

    // La liste du bruitage, ses lignes et sa durée
    void RefreshEffect(int select)
    {
        loading = true;
        effectList.ItemsSource = effect.Select((s, i) => $"{i + 1}. {SoundDesign.Line(0, s)[2..]}").ToList();
        effectList.SelectedIndex = select;
        loading = false;
        if (effect.Count == 0)
        {
            effectInfo.Text = "Le bruitage est vide : réglez un son, puis « Ajouter ce son au bruitage ».";
            return;
        }
        if (SoundDesign.CheckMany(effect) is { } error)
        {
            effectInfo.Text = error;
            return;
        }
        int n = int.TryParse(number.Text, out int v) ? v : 1000;
        effectInfo.Text = $"Durée : {SoundDesign.TotalLength(effect) / 100.0:0.##} seconde(s). Lignes écrites :\n" +
                          string.Join("\n", SoundDesign.LinesMany(n, effect));
    }

    void ListenEffect()
    {
        if (effect.Count == 0 || SoundDesign.CheckMany(effect) is not null)
            return;
        Stop();
        if (!OperatingSystem.IsWindows())
            return;
        playing = SoundDesign.Wav(SoundDesign.RenderMany(effect));
        PlaySound(playing, IntPtr.Zero, SndMemory | SndAsync | SndNoDefault);
    }

    void EnvModel(int startVolume, int length, params (int, int, int)[] parts)
    {
        loading = true;
        volume.Value = startVolume;
        duration.Text = length.ToString();
        envPanel.Show(parts);
        loading = false;
        Refresh();
    }

    void EntModel(bool repeat, params (int, int, int)[] parts)
    {
        loading = true;
        entRepeat.IsChecked = repeat;
        entPanel.Show(parts);
        loading = false;
        Refresh();
    }

    internal static TextBlock Label(string text) => new() { Text = text, FontSize = 16, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 6, 0) };

    internal static WrapPanel Row(params Control[] controls)
    {
        var row = new WrapPanel();
        foreach (Control c in controls)
            row.Children.Add(c);
        return row;
    }

    // Met les valeurs d'un son dans les cases
    void ShowSound(SoundSettings s)
    {
        bool wasLoading = loading;
        loading = true;
        channelA.IsChecked = (s.Channels & 1) != 0;
        channelB.IsChecked = (s.Channels & 2) != 0;
        channelC.IsChecked = (s.Channels & 4) != 0;
        period.Text = s.Period.ToString();
        duration.Text = s.Duration.ToString();
        volume.Value = s.Volume;
        noise.Text = s.Noise.ToString();
        useEnv.IsChecked = s.HasEnvelope;
        if (s.HasEnvelope)
        {
            envPanel.Number.Text = s.EnvNumber.ToString();
            envPanel.Show(s.Envelope!.Select(e => (e.Steps, e.Size, e.Pause)).ToList());
        }
        useEnt.IsChecked = s.HasTone;
        if (s.HasTone)
        {
            entPanel.Number.Text = s.EntNumber.ToString();
            entRepeat.IsChecked = s.EntRepeat;
            entPanel.Show(s.Tone!.Select(e => (e.Steps, e.Size, e.Pause)).ToList());
        }
        loading = wasLoading;
    }

    // Choisir une note écrit sa période
    void ChooseNote()
    {
        period.Text = SoundDesign.PeriodOf(Math.Max(0, note.SelectedIndex), Math.Max(0, octave.SelectedIndex) - 3).ToString();
        Refresh();
    }

    // Les réglages, et le message qui dit ce qui ne va pas
    SoundSettings? Settings(out string? error)
    {
        int channels = (channelA.IsChecked == true ? 1 : 0) + (channelB.IsChecked == true ? 2 : 0) + (channelC.IsChecked == true ? 4 : 0);
        if (!int.TryParse(period.Text, out int p) || !int.TryParse(duration.Text, out int d) || !int.TryParse(noise.Text, out int b))
        {
            error = "Écrivez des nombres dans les cases.";
            return null;
        }
        int env = 0, ent = 0;
        List<EnvSection>? envParts = null;
        List<EntSection>? entParts = null;
        if (useEnv.IsChecked == true)
        {
            if (!int.TryParse(envPanel.Number.Text, out env))
            {
                error = "Écrivez le numéro de l'enveloppe de volume (1 à 15).";
                return null;
            }
            if (envPanel.Read("enveloppe de volume", out error) is not { } parts)
                return null;
            envParts = parts.Select(x => new EnvSection(x.Steps, x.Size, x.Pause)).ToList();
        }
        if (useEnt.IsChecked == true)
        {
            if (!int.TryParse(entPanel.Number.Text, out ent))
            {
                error = "Écrivez le numéro de l'enveloppe de ton (1 à 15).";
                return null;
            }
            if (entPanel.Read("enveloppe de ton", out error) is not { } parts)
                return null;
            entParts = parts.Select(x => new EntSection(x.Steps, x.Size, x.Pause)).ToList();
        }
        var s = new SoundSettings(channels, p, d, (int)Math.Round(volume.Value), b, env, envParts, ent, entParts, entRepeat.IsChecked == true);
        error = SoundDesign.Check(s);
        return error is null ? s : null;
    }

    SoundSettings? Values() => Settings(out _);

    void Refresh()
    {
        if (loading)
            return;
        volumeValue.Text = ((int)Math.Round(volume.Value)).ToString();
        bool withEnv = useEnv.IsChecked == true, withEnt = useEnt.IsChecked == true;
        envPanel.IsVisible = withEnv;
        entPanel.IsVisible = withEnt;
        toneCurveRow.IsVisible = withEnt;
        help.IsVisible = withEnv || withEnt;
        volumeLabel.Text = withEnv ? "Volume de départ (0 à 15) :" : "Volume (0 à 15) :";
        int.TryParse(period.Text, out int p);
        int.TryParse(duration.Text, out int d);
        periodInfo.Text = p > 0 && p <= 4095 ? $"{SoundDesign.NoteOf(p)} (tableau du manuel), {SoundDesign.FrequencyOf(p):0} Hz"
                        : p == 0 ? "pas de note (bruit seul)" : "";

        // les cases sont gardées telles quelles pour la prochaine ouverture de la fenêtre
        lastUseEnv = withEnv;
        lastUseEnt = withEnt;
        lastRepeat = entRepeat.IsChecked == true;
        lastEnv = envPanel.Save();
        lastEnt = entPanel.Save();

        SoundSettings? s = Settings(out string? error);
        string envelopeTime = s is not null ? $"{SoundDesign.EnvelopeLength(s) / 100.0:0.##} seconde(s)" : "";
        durationInfo.Text = d > 0 ? $"= {d / 100.0:0.##} seconde(s)"
                          : d == 0 ? (withEnv ? $"0 = la durée de l'enveloppe de volume ({envelopeTime})" : "0 = 2 secondes")
                          : (withEnv ? $"= l'enveloppe de volume ({envelopeTime}), {-d} fois" : $"= 2 secondes, {-d} fois");
        if (error is null && !(int.TryParse(number.Text, out int n) && n is >= 1 and <= 65533))
            error = "Le numéro de ligne va de 1 à 65533.";
        if (error is not null || s is null)
        {
            lines.Text = "";
            volumeCurve.Values = [];
            toneCurve.Values = [];
            volumeCurve.InvalidateVisual();
            toneCurve.InvalidateVisual();
            note2.Text = error ?? "";
            return;
        }
        last = s;
        lines.Text = string.Join("\n", SoundDesign.Lines(int.Parse(number.Text!), s));
        volumeCurve.Values = SoundDesign.Volumes(s).Select(v => v / 15.0).ToArray();
        // la hauteur : de 15 Hz (période 4095, en bas) à 62500 Hz (période 1, en haut), sur une échelle d'octaves
        toneCurve.Values = SoundDesign.Periods(s).Select(x => Math.Log2(4096.0 / Math.Max(x, 1)) / 12).ToArray();
        volumeCurve.InvalidateVisual();
        toneCurve.InvalidateVisual();
        note2.Text = SoundDesign.LengthOf(s) > SoundDesign.MaxListen
            ? "Écouter ne joue que les 10 premières secondes."
            : "Écouter joue le son sur le PC, à peu près comme le CPC ; F5 puis l'émulateur donnent le vrai son.";
    }

    void Listen()
    {
        if (Values() is not { } s)
            return;
        Stop();
        if (!OperatingSystem.IsWindows())
        {
            note2.Text = "Écouter ne marche que sous Windows.";
            return;
        }
        playing = SoundDesign.Wav(SoundDesign.Render(s));
        PlaySound(playing, IntPtr.Zero, SndMemory | SndAsync | SndNoDefault);
    }

    void Stop()
    {
        if (playing is not null && OperatingSystem.IsWindows())
            PlaySound(null, IntPtr.Zero, 0);
        playing = null;
    }

    const uint SndAsync = 0x0001, SndNoDefault = 0x0002, SndMemory = 0x0004;

    [DllImport("winmm.dll")]
    static extern bool PlaySound(byte[]? sound, IntPtr module, uint flags);
}
