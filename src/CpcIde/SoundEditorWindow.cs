// Copyright (C) 2026 RetroPoke
// Ce programme est un logiciel libre : vous pouvez le redistribuer et/ou le modifier
// selon les termes de la licence publique générale GNU, version 3.
// Il est distribué sans aucune garantie. Voir le fichier LICENSE.

using System;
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
/// Outils, éditeur de bruitages (D262) : on règle un son (canaux, note ou période, durée, volume, bruit), « Écouter » le
/// joue tout de suite sur le PC (imitation de la puce sonore du CPC), « Ajouter au programme » écrit la ligne SOUND à
/// sa place ; « Reprendre la ligne du curseur » relit une ligne SOUND du programme. Étape 1 : sans ENV ni ENT.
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
    readonly TextBlock volumeValue = new() { FontSize = 16, VerticalAlignment = VerticalAlignment.Center, Width = 30 };
    readonly TextBox noise = new() { Text = "0", Width = 60, FontSize = 18 };
    readonly TextBox number = new() { Width = 100, FontSize = 18 };
    readonly TextBlock periodInfo = new() { FontSize = 15, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 0, 0, 0) };
    readonly TextBlock durationInfo = new() { FontSize = 15, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 0, 0, 0) };
    readonly TextBlock line = new() { FontSize = 18, FontFamily = new FontFamily("Consolas, Courier New, monospace"), TextWrapping = TextWrapping.Wrap, MaxWidth = 760 };
    readonly TextBlock note2 = new() { FontSize = 15, TextWrapping = TextWrapping.Wrap, MaxWidth = 760 };
    byte[]? playing;                                             // gardé tant que Windows joue le son
    // Les derniers réglages, retrouvés quand la fenêtre est rouverte (remarque de l'utilisateur, 6 déc. 2026)
    static SoundSettings? last;

    /// <param name="programText">Le texte du programme (pour proposer un numéro de ligne).</param>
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
        var loudness = Row(Label("Volume (0 à 15) :"), volume, volumeValue);
        var noiseRow = Row(Label("Bruit (0 à 31, 0 = sans bruit) :"), noise,
                           Label("  petit nombre = bruit aigu (souffle), grand = bruit grave (grondement)"));
        var numberRow = Row(Label("Numéro de ligne :"), number);
        Avalonia.Automation.AutomationProperties.SetName(volume, "volume, de 0 à 15");

        foreach (CheckBox box in new[] { channelA, channelB, channelC })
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
        var add = new Button { Content = "Ajouter au programme", FontSize = 16, MinHeight = 40, Margin = new Thickness(0, 0, 8, 0) };
        add.Click += async (_, _) =>
        {
            if (Values() is not { } s || !int.TryParse(number.Text, out int n) || n is < 1 or > 65535)
                return;
            if (await addLine(n, SoundDesign.Line(n, s)))
                number.Text = Math.Min(n + 10, 65535).ToString();
        };
        var read = new Button { Content = "Reprendre la ligne du curseur", FontSize = 16, MinHeight = 40 };
        read.Click += (_, _) =>
        {
            if (SoundDesign.Read(cursorLine()) is { } found)
            {
                ShowSound(found.Sound);
                number.Text = found.Number.ToString();
                Refresh();
            }
            else
            {
                note2.Text = "La ligne du curseur n'est pas une ligne « numéro SOUND canaux, période, durée, volume » écrite en " +
                             "nombres (sans ENV ni ENT) : rien n'est repris.";
            }
        };

        var panel = new StackPanel { Margin = new Thickness(16), Spacing = 10 };
        panel.Children.Add(channels);
        panel.Children.Add(tone);
        panel.Children.Add(length);
        panel.Children.Add(loudness);
        panel.Children.Add(noiseRow);
        panel.Children.Add(numberRow);
        panel.Children.Add(line);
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
        if (last is { } previous)
            ShowSound(previous);
        Refresh();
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
        channelA.IsChecked = (s.Channels & 1) != 0;
        channelB.IsChecked = (s.Channels & 2) != 0;
        channelC.IsChecked = (s.Channels & 4) != 0;
        period.Text = s.Period.ToString();
        duration.Text = s.Duration.ToString();
        volume.Value = s.Volume;
        noise.Text = s.Noise.ToString();
    }

    // Choisir une note écrit sa période
    void ChooseNote()
    {
        period.Text = SoundDesign.PeriodOf(Math.Max(0, note.SelectedIndex), Math.Max(0, octave.SelectedIndex) - 3).ToString();
        Refresh();
    }

    SoundSettings? Values()
    {
        int channels = (channelA.IsChecked == true ? 1 : 0) + (channelB.IsChecked == true ? 2 : 0) + (channelC.IsChecked == true ? 4 : 0);
        if (!int.TryParse(period.Text, out int p) || !int.TryParse(duration.Text, out int d) || !int.TryParse(noise.Text, out int b))
            return null;
        var s = new SoundSettings(channels, p, d, (int)Math.Round(volume.Value), b);
        return SoundDesign.Check(s) is null ? s : null;
    }

    void Refresh()
    {
        volumeValue.Text = ((int)Math.Round(volume.Value)).ToString();
        int channels = (channelA.IsChecked == true ? 1 : 0) + (channelB.IsChecked == true ? 2 : 0) + (channelC.IsChecked == true ? 4 : 0);
        int.TryParse(period.Text, out int p);
        int.TryParse(duration.Text, out int d);
        int.TryParse(noise.Text, out int b);
        periodInfo.Text = p > 0 && p <= 4095 ? $"{SoundDesign.FrequencyOf(p):0} Hz, {SoundDesign.NoteOf(p)}" : p == 0 ? "pas de note (bruit seul)" : "";
        var s = new SoundSettings(channels, p, d, (int)Math.Round(volume.Value), b);
        durationInfo.Text = d > 0 ? $"= {d / 100.0:0.##} seconde(s)" : d == 0 ? "0 = 2 secondes" : $"= 2 secondes, {-d} fois";
        string? error = int.TryParse(period.Text, out _) && int.TryParse(duration.Text, out _) && int.TryParse(noise.Text, out _)
            ? SoundDesign.Check(s) : "Écrivez des nombres dans les cases.";
        if (error is null && !(int.TryParse(number.Text, out int n) && n is >= 1 and <= 65535))
            error = "Le numéro de ligne va de 1 à 65535.";
        if (error is not null)
        {
            line.Text = "";
            note2.Text = error;
            return;
        }
        last = s;
        line.Text = SoundDesign.Line(int.Parse(number.Text!), s);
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
