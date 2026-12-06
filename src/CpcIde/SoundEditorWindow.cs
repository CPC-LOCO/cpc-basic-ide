// Copyright (C) 2026 RetroPoke
// Ce programme est un logiciel libre : vous pouvez le redistribuer et/ou le modifier
// selon les termes de la licence publique générale GNU, version 3.
// Il est distribué sans aucune garantie. Voir le fichier LICENSE.

using System;
using System.Collections.Generic;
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
/// La courbe du volume (D263) : un trait par centième de seconde, de 0 (en bas) à 15 (en haut), sur toute la durée du
/// son (10 secondes au plus).
/// </summary>
sealed class VolumeCurve : Control
{
    public int[] Volumes { get; set; } = [];
    static readonly IBrush Back = new SolidColorBrush(Color.FromRgb(20, 20, 20));
    static readonly IPen Trace = new Pen(new SolidColorBrush(Color.FromRgb(80, 230, 80)), 2);
    static readonly IPen GridPen = new Pen(new SolidColorBrush(Color.FromRgb(70, 70, 70)), 1);

    public VolumeCurve()
    {
        Width = 640;
        Height = 64;
    }

    public override void Render(DrawingContext context)
    {
        context.FillRectangle(Back, new Rect(0, 0, Width, Height));
        double top = 4, bottom = Height - 4;
        for (int v = 0; v <= 15; v += 5)
        {
            double y = bottom - (bottom - top) * v / 15;
            context.DrawLine(GridPen, new Point(0, y), new Point(Width, y));
        }
        if (Volumes.Length == 0)
            return;
        double step = Width / Volumes.Length;
        Point? previous = null;
        for (int t = 0; t < Volumes.Length; t++)
        {
            double y = bottom - (bottom - top) * Volumes[t] / 15;
            var start = new Point(t * step, y);
            if (previous is { } p)
                context.DrawLine(Trace, p, start);
            var end = new Point((t + 1) * step, y);
            context.DrawLine(Trace, start, end);
            previous = end;
        }
    }
}

/// <summary>
/// Outils, éditeur de bruitages (D262) : on règle un son (canaux, note ou période, durée, volume, bruit), « Écouter » le
/// joue tout de suite sur le PC (imitation de la puce sonore du CPC), « Ajouter au programme » écrit les lignes à leur
/// place ; « Reprendre la ligne du curseur » relit une ligne SOUND du programme (et son ENV). Étape 2 (D263) : ENV, le
/// volume qui change pendant le son, avec sa courbe et des modèles tout prêts.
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
    readonly TextBox envNumber = new() { Text = "1", Width = 60, FontSize = 18 };
    readonly TextBox[,] sections = new TextBox[SoundDesign.MaxSections, 3];
    readonly StackPanel envPanel = new() { Spacing = 6, Margin = new Thickness(24, 0, 0, 0) };
    readonly VolumeCurve curve = new() { HorizontalAlignment = HorizontalAlignment.Left };
    readonly TextBlock lines = new() { FontSize = 18, FontFamily = new FontFamily("Consolas, Courier New, monospace"), TextWrapping = TextWrapping.Wrap, MaxWidth = 760 };
    readonly TextBlock note2 = new() { FontSize = 15, TextWrapping = TextWrapping.Wrap, MaxWidth = 760 };
    byte[]? playing;                                             // gardé tant que Windows joue le son
    bool loading = true;                                         // pendant que les cases se remplissent
    // Les derniers réglages, retrouvés quand la fenêtre est rouverte (remarque de l'utilisateur, 6 déc. 2026)
    static SoundSettings? last;
    static bool lastUseEnv;
    static string lastEnvNumber = "1";
    static string[,]? lastSections;

    /// <param name="programText">Le texte du programme (pour proposer un numéro de ligne, et retrouver les ENV).</param>
    /// <param name="cursorLine">Le texte de la ligne du curseur.</param>
    /// <param name="addLine">Écrit une ligne (numéro, texte) à sa place ; rend faux si la personne garde l'ancienne.</param>
    public SoundEditorWindow(Func<string> programText, Func<string> cursorLine, Func<int, string, Task<bool>> addLine)
    {
        Title = "Éditeur de bruitages";
        SizeToContent = SizeToContent.WidthAndHeight;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        number.Text = ProgramLinePlacer.Suggest(programText()).ToString();

        var channels = Row(Label("Canaux :"), channelA, channelB, channelC,
                           Label("(un son par canal coché ; A seul suffit le plus souvent)"));
        var tone = Row(Label("Note :"), note, Label("  octave :"), octave, Label("   ou période (0 à 4095) :"), period, periodInfo);
        var length = Row(Label("Durée en centièmes de seconde :"), duration, durationInfo);
        var loudness = Row(volumeLabel, volume, volumeValue);
        var noiseRow = Row(Label("Bruit (0 à 31, 0 = sans bruit) :"), noise,
                           Label("  petit nombre = bruit aigu (souffle), grand = bruit grave (grondement)"));
        var numberRow = Row(Label("Numéro de ligne :"), number);
        Avalonia.Automation.AutomationProperties.SetName(volume, "volume, de 0 à 15");

        BuildEnvPanel();

        foreach (CheckBox box in new[] { channelA, channelB, channelC, useEnv })
            box.IsCheckedChanged += (_, _) => Refresh();
        note.SelectionChanged += (_, _) => ChooseNote();
        octave.SelectionChanged += (_, _) => ChooseNote();
        foreach (TextBox box in new[] { period, duration, noise, number, envNumber })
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
        var add = new Button { Content = "Ajouter au programme", FontSize = 16, MinHeight = 40, Margin = new Thickness(0, 0, 8, 0) };
        add.Click += async (_, _) =>
        {
            if (Values() is not { } s || !int.TryParse(number.Text, out int n) || n is < 1 or > 65534)
                return;
            IReadOnlyList<string> text = SoundDesign.Lines(n, s);
            for (int i = 0; i < text.Count; i++)
                if (!await addLine(n + i, text[i]))
                    return;
            number.Text = Math.Min(n + 10, 65534).ToString();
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
                             "nombres (avec ENV, sa ligne doit être dans le programme ; pas encore d'ENT) : rien n'est repris.";
            }
        };

        var panel = new StackPanel { Margin = new Thickness(16, 10, 16, 10), Spacing = 6 };
        panel.Children.Add(channels);
        panel.Children.Add(tone);
        panel.Children.Add(length);
        panel.Children.Add(loudness);
        panel.Children.Add(noiseRow);
        panel.Children.Add(useEnv);
        panel.Children.Add(envPanel);
        panel.Children.Add(Row(Label("Volume\npendant\nle son :"), curve));
        panel.Children.Add(numberRow);
        panel.Children.Add(lines);
        panel.Children.Add(note2);
        panel.Children.Add(Row(listen, stop, add, read));
        Content = new ScrollViewer { Content = panel };
        KeyDown += (_, e) =>
        {
            if (e.Key == Key.E && e.KeyModifiers.HasFlag(KeyModifiers.Control))
            {
                Listen();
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
            envNumber.Text = lastEnvNumber;
            if (lastSections is not null)
                for (int r = 0; r < SoundDesign.MaxSections; r++)
                    for (int c = 0; c < 3; c++)
                        sections[r, c].Text = lastSections[r, c];
        }
        loading = false;
        Refresh();
    }

    void BuildEnvPanel()
    {
        envPanel.Children.Add(Row(Label("Numéro de l'enveloppe (1 à 15) :"), envNumber));
        var grid = new Grid();
        for (int c = 0; c < 4; c++)
            grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        for (int r = 0; r <= SoundDesign.MaxSections; r++)
            grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        string[] heads = ["", "Pas (0 à 127)", "Écart (-128 à 127)", "Durée d'un pas"];
        for (int c = 0; c < 4; c++)
            Place(grid, Label(heads[c]), 0, c);
        for (int r = 0; r < SoundDesign.MaxSections; r++)
        {
            Place(grid, Label($"Partie {r + 1} :"), r + 1, 0);
            for (int c = 0; c < 3; c++)
            {
                var box = new TextBox { Width = 80, FontSize = 16, MinHeight = 28, Padding = new Thickness(6, 2), Margin = new Thickness(0, 1, 10, 1), HorizontalAlignment = HorizontalAlignment.Left };
                Avalonia.Automation.AutomationProperties.SetName(box, $"partie {r + 1}, {heads[c + 1]}");
                box.TextChanged += (_, _) => Refresh();
                sections[r, c] = box;
                Place(grid, box, r + 1, c + 1);
            }
        }
        // les modèles à droite des parties : la fenêtre reste moins haute (remarque de l'utilisateur, 6 déc. 2026)
        var models = new StackPanel { Spacing = 2, Margin = new Thickness(12, 0, 0, 0) };
        models.Children.Add(Label("Modèles tout prêts :"));
        models.Children.Add(Model("S'éteint", 15, 0, [new(15, -1, 4)]));
        models.Children.Add(Model("Monte", 0, 0, [new(15, 1, 4)]));
        models.Children.Add(Model("Monte puis s'éteint", 0, 0, [new(15, 1, 1), new(15, -1, 4)]));
        models.Children.Add(Model("Coup sec", 15, 0, [new(1, 0, 3), new(15, -1, 1)]));
        models.Children.Add(Model("Tremble", 12, -10, [new(1, -4, 5), new(1, 4, 5)]));
        envPanel.Children.Add(Row(grid, models));
        envPanel.Children.Add(Label("Durée d'un pas en centièmes de seconde ; les parties vides ne comptent pas ; un modèle change aussi le volume et la durée."));
    }

    Button Model(string text, int startVolume, int length, EnvSection[] model)
    {
        var button = new Button { Content = text, FontSize = 15, MinHeight = 28, MinWidth = 170, Padding = new Thickness(8, 2), Margin = new Thickness(0) };
        button.Click += (_, _) =>
        {
            loading = true;
            volume.Value = startVolume;
            duration.Text = length.ToString();
            ShowSections(model);
            loading = false;
            Refresh();
        };
        return button;
    }

    static void Place(Grid grid, Control control, int row, int column)
    {
        Grid.SetRow(control, row);
        Grid.SetColumn(control, column);
        grid.Children.Add(control);
    }

    static TextBlock Label(string text) => new() { Text = text, FontSize = 16, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 6, 0) };

    static WrapPanel Row(params Control[] controls)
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
            envNumber.Text = s.EnvNumber.ToString();
            ShowSections(s.Envelope!);
        }
        loading = wasLoading;
    }

    void ShowSections(IReadOnlyList<EnvSection> model)
    {
        for (int r = 0; r < SoundDesign.MaxSections; r++)
        {
            bool used = r < model.Count;
            sections[r, 0].Text = used ? model[r].Steps.ToString() : "";
            sections[r, 1].Text = used ? model[r].Size.ToString() : "";
            sections[r, 2].Text = used ? model[r].Pause.ToString() : "";
        }
    }

    // Choisir une note écrit sa période
    void ChooseNote()
    {
        period.Text = SoundDesign.PeriodOf(Math.Max(0, note.SelectedIndex), Math.Max(0, octave.SelectedIndex) - 3).ToString();
        Refresh();
    }

    // Les parties remplies de l'enveloppe ; null et un message si une case est fausse ou une partie à moitié remplie
    List<EnvSection>? ReadSections(out string? error)
    {
        error = null;
        var result = new List<EnvSection>();
        for (int r = 0; r < SoundDesign.MaxSections; r++)
        {
            string[] text = [sections[r, 0].Text ?? "", sections[r, 1].Text ?? "", sections[r, 2].Text ?? ""];
            if (Array.TrueForAll(text, string.IsNullOrWhiteSpace))
                continue;
            if (!int.TryParse(text[0], out int steps) || !int.TryParse(text[1], out int size) || !int.TryParse(text[2], out int pause))
            {
                error = $"Partie {r + 1} de l'enveloppe : écrivez un nombre dans chacune des trois cases.";
                return null;
            }
            result.Add(new EnvSection(steps, size, pause));
        }
        return result;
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
        int env = 0;
        List<EnvSection>? parts = null;
        if (useEnv.IsChecked == true)
        {
            if (!int.TryParse(envNumber.Text, out env))
            {
                error = "Écrivez le numéro de l'enveloppe (1 à 15).";
                return null;
            }
            parts = ReadSections(out error);
            if (parts is null)
                return null;
        }
        var s = new SoundSettings(channels, p, d, (int)Math.Round(volume.Value), b, env, parts);
        error = SoundDesign.Check(s);
        return error is null ? s : null;
    }

    SoundSettings? Values() => Settings(out _);

    void Refresh()
    {
        if (loading)
            return;
        volumeValue.Text = ((int)Math.Round(volume.Value)).ToString();
        bool withEnv = useEnv.IsChecked == true;
        envPanel.IsVisible = withEnv;
        volumeLabel.Text = withEnv ? "Volume de départ (0 à 15) :" : "Volume (0 à 15) :";
        int.TryParse(period.Text, out int p);
        int.TryParse(duration.Text, out int d);
        periodInfo.Text = p > 0 && p <= 4095 ? $"{SoundDesign.NoteOf(p)} (tableau du manuel), {SoundDesign.FrequencyOf(p):0} Hz" : p == 0 ? "pas de note (bruit seul)" : "";

        // les cases sont gardées telles quelles pour la prochaine ouverture de la fenêtre
        lastUseEnv = withEnv;
        lastEnvNumber = envNumber.Text ?? "";
        lastSections = new string[SoundDesign.MaxSections, 3];
        for (int r = 0; r < SoundDesign.MaxSections; r++)
            for (int c = 0; c < 3; c++)
                lastSections[r, c] = sections[r, c].Text ?? "";

        SoundSettings? s = Settings(out string? error);
        string envelopeTime = s is not null ? $"{SoundDesign.EnvelopeLength(s) / 100.0:0.##} seconde(s)" : "";
        durationInfo.Text = d > 0 ? $"= {d / 100.0:0.##} seconde(s)"
                          : d == 0 ? (withEnv ? $"0 = la durée de l'enveloppe ({envelopeTime})" : "0 = 2 secondes")
                          : (withEnv ? $"= l'enveloppe ({envelopeTime}), {-d} fois" : $"= 2 secondes, {-d} fois");
        if (error is null && !(int.TryParse(number.Text, out int n) && n is >= 1 and <= 65534))
            error = "Le numéro de ligne va de 1 à 65534.";
        if (error is not null || s is null)
        {
            lines.Text = "";
            curve.Volumes = [];
            curve.InvalidateVisual();
            note2.Text = error ?? "";
            return;
        }
        last = s;
        lines.Text = string.Join("\n", SoundDesign.Lines(int.Parse(number.Text!), s));
        curve.Volumes = SoundDesign.Volumes(s);
        curve.InvalidateVisual();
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
