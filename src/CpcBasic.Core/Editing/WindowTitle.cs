// Copyright (C) 2026 RetroPoke
// Ce programme est un logiciel libre : vous pouvez le redistribuer et/ou le modifier
// selon les termes de la licence publique générale GNU, version 3.
// Il est distribué sans aucune garantie. Voir le fichier LICENSE.

namespace CpcBasic.Core.Editing;

/// <summary>
/// Titre de la fenêtre de l'éditeur avec le dossier du fichier ouvert (D239, idée notée à l'essai de la 0.3.0 : on ne voyait
/// pas si l'on avait ouvert l'exemple du projet ou celui du paquet) : « CPC BASIC IDE - formats.bas * (E:\...\examples) ».
/// </summary>
public static class WindowTitle
{
    /// <summary>Longueur au-delà de laquelle le dossier est raccourci.</summary>
    public const int MaxFolderLength = 60;

    /// <summary>Le titre complet ; path null : programme pas encore enregistré.</summary>
    public static string Build(string? path, bool modified)
    {
        string star = modified ? " *" : "";
        if (string.IsNullOrEmpty(path))
            return $"CPC BASIC IDE - sans titre{star}";
        int cut = path.LastIndexOfAny(['\\', '/']);
        string file = cut >= 0 ? path[(cut + 1)..] : path;
        string folder = cut > 0 ? ShortFolder(path[..cut]) : "";
        return folder.Length == 0 ? $"CPC BASIC IDE - {file}{star}" : $"CPC BASIC IDE - {file}{star} ({folder})";
    }

    /// <summary>
    /// Le dossier en entier s'il est court ; sinon le lecteur, « ... », puis les deux derniers dossiers, qui suffisent à
    /// distinguer le projet du paquet : « C:\...\CpcBasic-0.9.0-win-x64\examples ».
    /// </summary>
    public static string ShortFolder(string folder, int max = MaxFolderLength)
    {
        folder = folder.TrimEnd('\\', '/');
        if (folder.Length <= max)
            return folder;
        char separator = folder.Contains('\\') ? '\\' : '/';
        string[] parts = folder.Split(separator);
        if (parts.Length <= 3)
            return folder;
        return $"{parts[0]}{separator}...{separator}{parts[^2]}{separator}{parts[^1]}";
    }
}
