// Copyright (C) 2026 RetroPoke
// Ce programme est un logiciel libre : vous pouvez le redistribuer et/ou le modifier
// selon les termes de la licence publique générale GNU, version 3.
// Il est distribué sans aucune garantie. Voir le fichier LICENSE.

using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using CpcBasic.Core.Editing;

namespace CpcIde;

/// <summary>Choix fait dans la fenêtre du correcteur (fermer avec la croix = Fermer).</summary>
public enum CorrectorChoice { Close, Accept, Skip }

/// <summary>
/// Correcteur ligne par ligne (D252) : une erreur, la ligne actuelle et, en dessous, la ligne de remplacement, avec
/// ACCEPTER (A ou Entrée), PASSER (P) et FERMER (Échap). Texte de la taille de l'éditeur (18 points au moins), contraste élevé
/// suivi, gros boutons.
/// </summary>
public sealed class CorrectorWindow : Window
{
    public CorrectorWindow(LineCorrection correction, int number, double fontSize, bool highContrast)
    {
        Title = $"Correcteur ligne par ligne : correction {number}";
        Width = 760;
        SizeToContent = SizeToContent.Height;
        CanResize = false;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;

        IBrush back = new SolidColorBrush(Color.Parse(highContrast ? "#000000" : "#FFFFFF"));
        IBrush fore = new SolidColorBrush(Color.Parse(highContrast ? "#FFFFFF" : "#000000"));
        IBrush lineBack = new SolidColorBrush(Color.Parse(highContrast ? "#000000" : "#000080"));
        IBrush lineFore = new SolidColorBrush(Color.Parse(highContrast ? "#FFFFFF" : "#FFFF00"));
        Background = back;

        // Couleurs des boutons données ici, pour tous leurs états (normal, survolé, appuyé) : sinon le thème de Windows
        // peut écrire en noir sur le fond noir du contraste élevé, et les boutons deviennent invisibles.
        IBrush buttonBack = new SolidColorBrush(Color.Parse(highContrast ? "#000000" : "#E8E8E8"));
        IBrush buttonOver = new SolidColorBrush(Color.Parse(highContrast ? "#404040" : "#D0D0D0"));
        IBrush buttonPressed = new SolidColorBrush(Color.Parse(highContrast ? "#606060" : "#B8B8B8"));
        foreach (string state in new[] { "", "PointerOver", "Pressed" })
        {
            Resources["ButtonBackground" + state] = state switch { "PointerOver" => buttonOver, "Pressed" => buttonPressed, _ => buttonBack };
            Resources["ButtonForeground" + state] = fore;
            Resources["ButtonBorderBrush" + state] = fore;
        }

        TextBlock Text(string text, bool bold = false) => new()
        {
            Text = text,
            FontSize = fontSize,
            Foreground = fore,
            FontWeight = bold ? FontWeight.Bold : FontWeight.Normal,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Avalonia.Thickness(0, 0, 0, 6)
        };

        Border Line(string text) => new()
        {
            Background = lineBack,
            BorderBrush = fore,
            BorderThickness = new Avalonia.Thickness(highContrast ? 2 : 0),
            Padding = new Avalonia.Thickness(10, 6),
            Margin = new Avalonia.Thickness(0, 0, 0, 14),
            Child = new SelectableTextBlock
            {
                Text = text,
                FontFamily = new FontFamily("Consolas, Courier New, monospace"),
                FontSize = fontSize,
                Foreground = lineFore,
                TextWrapping = TextWrapping.Wrap
            }
        };

        Button accept = MakeButton("ACCEPTER (A)", CorrectorChoice.Accept, fontSize);
        Button skip = MakeButton("PASSER (P)", CorrectorChoice.Skip, fontSize);
        Button close = MakeButton("FERMER (Échap)", CorrectorChoice.Close, fontSize);
        accept.IsDefault = true;
        close.IsCancel = true;

        var buttons = new WrapPanel { Orientation = Orientation.Horizontal, Margin = new Avalonia.Thickness(0, 6, 0, 0) };
        buttons.Children.Add(accept);
        buttons.Children.Add(skip);
        buttons.Children.Add(close);

        var panel = new StackPanel { Margin = new Avalonia.Thickness(24) };
        panel.Children.Add(Text(correction.Message));
        panel.Children.Add(Text("Ligne actuelle :", true));
        panel.Children.Add(Line(correction.Current));
        panel.Children.Add(Text("Ligne de remplacement :", true));
        panel.Children.Add(Line(correction.Replacement));
        panel.Children.Add(Text(correction.Explanation));
        panel.Children.Add(buttons);
        Content = panel;

        KeyDown += (_, e) =>
        {
            if (e.Key == Key.A)
            {
                e.Handled = true;
                Close(CorrectorChoice.Accept);
            }
            else if (e.Key == Key.P)
            {
                e.Handled = true;
                Close(CorrectorChoice.Skip);
            }
        };

        Opened += (_, _) => accept.Focus();
    }

    Button MakeButton(string text, CorrectorChoice choice, double fontSize)
    {
        var button = new Button
        {
            Content = text,
            FontSize = fontSize,
            MinHeight = 48,
            Padding = new Avalonia.Thickness(16, 8),
            Margin = new Avalonia.Thickness(0, 0, 8, 8),
            BorderThickness = new Avalonia.Thickness(2),
            VerticalContentAlignment = VerticalAlignment.Center
        };
        button.Click += (_, _) => Close(choice);
        return button;
    }
}
