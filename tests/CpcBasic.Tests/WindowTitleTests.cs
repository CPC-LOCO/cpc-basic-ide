// Copyright (C) 2026 RetroPoke
// Ce programme est un logiciel libre : vous pouvez le redistribuer et/ou le modifier
// selon les termes de la licence publique générale GNU, version 3.
// Il est distribué sans aucune garantie. Voir le fichier LICENSE.

using CpcBasic.Core.Editing;
using Xunit;

namespace CpcBasic.Tests;

/// <summary>D239 : le dossier du fichier ouvert dans le titre de la fenêtre.</summary>
public class WindowTitleTests
{
    [Fact]
    public void Programme_pas_encore_enregistre()
    {
        Assert.Equal("CPC BASIC IDE - sans titre", WindowTitle.Build(null, false));
        Assert.Equal("CPC BASIC IDE - sans titre *", WindowTitle.Build(null, true));
    }

    [Fact]
    public void Le_dossier_court_est_montre_en_entier()
    {
        Assert.Equal(@"CPC BASIC IDE - formats.bas (E:\projets amstrad ide\cpc-basic-ide\examples)",
                     WindowTitle.Build(@"E:\projets amstrad ide\cpc-basic-ide\examples\formats.bas", false));
        Assert.Equal(@"CPC BASIC IDE - formats.bas * (E:\projets amstrad ide\cpc-basic-ide\examples)",
                     WindowTitle.Build(@"E:\projets amstrad ide\cpc-basic-ide\examples\formats.bas", true));
    }

    [Fact]
    public void Le_dossier_long_garde_le_lecteur_et_les_deux_derniers_dossiers()
    {
        Assert.Equal(@"CPC BASIC IDE - formats.bas (C:\...\CpcBasic-0.9.0-win-x64\examples)",
                     WindowTitle.Build(@"C:\Users\RetroPoke\Documents\Telechargements\essais\CpcBasic-0.9.0-win-x64\examples\formats.bas", false));
    }

    [Fact]
    public void Un_fichier_a_la_racine_d_un_lecteur()
    {
        Assert.Equal(@"CPC BASIC IDE - jeu.bas (E:)", WindowTitle.Build(@"E:\jeu.bas", false));
    }
}
