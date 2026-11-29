// Copyright (C) 2026 RetroPoke
// Ce programme est un logiciel libre : vous pouvez le redistribuer et/ou le modifier
// selon les termes de la licence publique générale GNU, version 3.
// Il est distribué sans aucune garantie. Voir le fichier LICENSE.

using CpcBasic.Core.Output;

namespace CpcBasic.Core.Editing;

/// <summary>
/// Planche des caractères de l'Aide (D228) : nos propres dessins, aucune ROM d'Amstrad (choix de l'utilisateur : la
/// lecture d'une ROM du PC a été essayée puis retirée, « certains ne comprendront pas »). Lettres et signes : police de
/// la cartouche ; blocs 128 à 143 calculés ; les autres caractères connus sont montrés par leur équivalent (CharacterSet).
/// Un caractère = 8 octets, du haut vers le bas, bit 7 à gauche.
/// </summary>
public static class CharacterChart
{
    /// <summary>Nos dessins : 32 à 126 (police de la cartouche), 128 à 143 (blocs de 2 x 2) ; les autres restent vides.</summary>
    public static byte[] OwnFont()
    {
        byte[] font = new byte[2048];
        Gx4000Font.Bytes().CopyTo(font, Gx4000Font.First * 8);
        for (int n = 0; n < 16; n++)
        {
            // bit 0 : en haut à gauche, 1 : en haut à droite, 2 : en bas à gauche, 3 : en bas à droite
            byte top = (byte)(((n & 1) != 0 ? 0xF0 : 0) | ((n & 2) != 0 ? 0x0F : 0));
            byte bottom = (byte)(((n & 4) != 0 ? 0xF0 : 0) | ((n & 8) != 0 ? 0x0F : 0));
            for (int row = 0; row < 8; row++)
                font[(128 + n) * 8 + row] = row < 4 ? top : bottom;
        }
        return font;
    }

    /// <summary>Le texte d'un code : « 65 = &amp;41 : CHR$(65) ».</summary>
    public static string Describe(int code) => $"{code} = &{code:X2} : CHR$({code})";
}

/// <summary>Planche des couleurs de l'Aide (D228) : les 27 encres du CPC, numéro = 9 x vert + 3 x rouge + bleu (0, 1 ou 2).</summary>
public static class CpcPalette
{
    static readonly string[] Names =
    [
        "noir", "bleu", "bleu vif", "rouge", "magenta", "mauve", "rouge vif", "violet", "magenta vif",
        "vert", "turquoise", "bleu ciel", "jaune", "blanc", "bleu pastel", "orange", "rose", "magenta pastel",
        "vert vif", "vert marin", "turquoise vif", "vert citron", "vert pastel", "turquoise pastel", "jaune vif",
        "jaune pastel", "blanc brillant"
    ];

    /// <summary>Nombre d'encres.</summary>
    public const int Count = 27;

    /// <summary>Nom de l'encre (comme le manuel du CPC).</summary>
    public static string Name(int ink) => Names[ink];

    /// <summary>Couleur à l'écran : chaque composante vaut 0, 128 ou 255.</summary>
    public static (byte R, byte G, byte B) Rgb(int ink)
    {
        static byte Level(int level) => level switch { 0 => 0, 1 => 128, _ => 255 };
        return (Level(ink / 3 % 3), Level(ink / 9), Level(ink % 3));
    }
}
