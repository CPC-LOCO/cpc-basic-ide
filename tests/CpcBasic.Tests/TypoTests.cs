// Copyright (C) 2026 RetroPoke
// Ce programme est un logiciel libre : vous pouvez le redistribuer et/ou le modifier
// selon les termes de la licence publique générale GNU, version 3.
// Il est distribué sans aucune garantie. Voir le fichier LICENSE.

using System;
using System.IO;
using System.Linq;
using CpcBasic.Core;
using CpcBasic.Core.Codegen;
using CpcBasic.Core.Language;
using CpcBasic.Core.Output;
using CpcBasic.Core.Libraries;
using Xunit;

namespace CpcBasic.Tests;

/// <summary>
/// TYPO (écriture directe dans l'écran, d'après la RSX TYPO de l'utilisateur, 2020) et DEFTYPO : bibliothèque TEXTE
/// (D170 à D173), commandes du langage depuis D254, avec BLOC.
/// </summary>
public class TypoTests
{
    const int Origin = 0x4000;
    const int Matrix255 = 0x3800 + 255 * 8;                 // où MiniZ80 range le dessin de 255

    static MiniZ80 Run(string source, Action<MiniZ80>? setUp = null)
    {
        var options = new CompilerOptions();
        AnalysisResult analysis = BasicAnalyzer.Analyze(source, options);
        Assert.False(analysis.HasErrors, string.Join(" / ", analysis.Diagnostics.Select(d => d.Message)));
        GeneratedProgram program = CodeGenerator.Generate(analysis.Program, Origin, options);
        var cpu = new MiniZ80();
        cpu.Load(program.Code, Origin);
        cpu.Memory[0xBB18] = 0xC9;
        setUp?.Invoke(cpu);
        cpu.Call(Origin);
        return cpu;
    }

    static (int, int) Position(MiniZ80 cpu) => (cpu.GraphicsX, cpu.GraphicsY);

    // « AB » : A = EE EA EA, B = CE AC AE ; chaque ligne prend la moitié gauche de A et la moitié droite de B
    static readonly byte[] AB = [0x00, 0xEC, 0xEE, 0xEA, 0xAC, 0xEA, 0xAE, 0x00];

    // les points d'un caractère, coin en haut à gauche au point x, y de l'écran
    // (points du firmware : x de 0 à 159 / 319 / 639 selon le MODE, y de 0 à 199 depuis le bas)
    static void AssertChar(MiniZ80 cpu, int x, int y, byte[] rows, byte pen = 1, byte paper = 0)
    {
        int unit = cpu.ScreenMode switch { 0 => 4, 1 => 2, _ => 1 };   // GetPixel prend les coordonnées du BASIC
        for (int r = 0; r < 8; r++)
            for (int c = 0; c < 8; c++)
                Assert.True(cpu.GetPixel((x + c) * unit, (y - r) * 2) == ((rows[r] & (0x80 >> c)) != 0 ? pen : paper),
                            $"MODE {cpu.ScreenMode}, ligne {r}, point {c}");
    }

    static DiagnosticCode[] Errors(string source) =>
        BasicAnalyzer.Analyze(source).Diagnostics.Select(d => d.Code).ToArray();

    [Theory]
    [InlineData("10 TYPO \"A\"")]
    [InlineData("10 TYPO A$, 10")]
    [InlineData("10 TYPO A$, , 300")]
    [InlineData("10 TYPO A$, 10, 300;")]
    [InlineData("10 TYPO \"A\";")]
    [InlineData("10 DEFTYPO \"#\", &AE, &E4, &00")]
    [InlineData("10 BLOC 0, 0, 80, 40")]
    [InlineData("10 BLOC 0, 0, 80, 40, 3")]
    public void Les_commandes_TYPO_sont_du_langage(string source) => Assert.Empty(Errors(source));   // D254 : sans bibliothèque

    [Theory]
    [InlineData("10 TYPO 5", DiagnosticCode.TypeMismatch)]
    [InlineData("10 TYPO \"A\", 700", DiagnosticCode.ValueOutOfRange)]
    [InlineData("10 DEFTYPO \"A\", 1, 2", DiagnosticCode.WrongArgumentCount)]
    [InlineData("10 DEFTYPO \"A\", 1, 2, 300", DiagnosticCode.ValueOutOfRange)]
    [InlineData("10 BLOC 0, 0, 80", DiagnosticCode.WrongArgumentCount)]
    [InlineData("10 BLOC 0, 0, 80, 40, 16", DiagnosticCode.ValueOutOfRange)]
    public void Les_erreurs_sont_signalees(string source, DiagnosticCode code) => Assert.Contains(code, Errors(source));

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void Deux_petits_caracteres_font_un_caractere_dans_les_3_MODE(byte mode)
    {
        MiniZ80 cpu = Run("10 TYPO \"AB\", 0, 399", c => c.ScreenMode = mode);

        AssertChar(cpu, 0, 199, AB);
    }

    [Fact]
    public void Un_nombre_impair_finit_par_un_espace()
    {
        MiniZ80 cpu = Run("10 A$ = \"ABA\" : TYPO A$, 0, 399");

        AssertChar(cpu, 0, 199, AB);
        AssertChar(cpu, 8, 199, [0x00, 0xE0, 0xE0, 0xE0, 0xA0, 0xE0, 0xA0, 0x00]);
    }

    [Fact]
    public void Un_caractere_inconnu_devient_un_espace()
    {
        MiniZ80 cpu = Run("10 GRAPHICS PEN 1 : GRAPHICS PAPER 2 : TYPO CHR$(126) + CHR$(10), 0, 399");

        AssertChar(cpu, 0, 199, new byte[8], pen: 1, paper: 2);
    }

    [Fact]
    public void TYPO_prend_le_stylo_et_le_fond_du_trace()
    {
        MiniZ80 cpu = Run("10 GRAPHICS PEN 3 : GRAPHICS PAPER 2 : TYPO \"AB\", 0, 399");

        AssertChar(cpu, 0, 199, AB, pen: 3, paper: 2);
    }

    [Fact]
    public void TYPO_arrondit_x_au_debut_d_un_octet_et_avance_le_curseur()
    {
        MiniZ80 cpu = Run("10 TYPO \"ABAB\", 100, 201");          // MODE 1 : x 100 -> point 50 -> octet du point 48

        AssertChar(cpu, 48, 100, AB);                            // le caractère passe d'un rang de l'écran au suivant
        AssertChar(cpu, 56, 100, AB);
        Assert.Equal((132, 201), Position(cpu));                 // deux caractères de 16 : 100 + 32
    }

    [Fact]
    public void Sans_position_au_curseur_et_avec_en_x_y()
    {
        Assert.Equal((16, 0), Position(Run("10 TYPO \"AB\"")));          // trop bas pour être écrit : le curseur avance
        Assert.Equal((116, 200), Position(Run("10 TYPO \"AB\", 100, 200")));
        Assert.Equal((116, 0), Position(Run("10 TYPO \"AB\", 100")));
        Assert.Equal((16, 300), Position(Run("10 TYPO \"AB\", , 300")));
    }

    [Fact]
    public void TYPO_n_ecrit_pas_hors_de_l_ecran()
    {
        MiniZ80 cpu = Run("10 TYPO \"ABAB\", 600, 10");           // trop bas, et le 2e trop à droite

        Assert.All(cpu.Memory[0xC000..0x10000], b => Assert.Equal(0, b));
    }

    [Fact]
    public void Un_texte_vide_n_ecrit_rien()
    {
        MiniZ80 cpu = Run("10 TYPO \"\", 100, 200");

        Assert.All(cpu.Memory[0xC000..0x10000], b => Assert.Equal(0, b));
        Assert.Equal((100, 200), Position(cpu));
    }

    [Fact]
    public void TYPO_ne_touche_pas_au_caractere_255()
    {
        MiniZ80 cpu = Run("10 TYPO \"BONJOUR\", 0, 399", c =>
        {
            for (int i = 0; i < 8; i++)
                c.Memory[Matrix255 + i] = (byte)(0x11 * (i + 1));
        });

        Assert.Equal("11 22 33 44 55 66 77 88", string.Join(" ", cpu.Memory[Matrix255..(Matrix255 + 8)].Select(b => b.ToString("X2"))));
        Assert.Empty(cpu.GraphicChars);                         // sans GRA WR CHAR
        Assert.Equal(0, cpu.MatrixReads);
    }


    // ---------- DEFTYPO (D171) ----------


    [Fact]
    public void DEFTYPO_redessine_un_petit_caractere()
    {
        MiniZ80 cpu = Run("10 DEFTYPO \"A\", &12, &34, &56\n20 TYPO \"AA\", 0, 399");

        AssertChar(cpu, 0, 199, [0x00, 0x11, 0x22, 0x33, 0x44, 0x55, 0x66, 0x00]);
    }

    [Theory]
    [InlineData("10 DEFTYPO \"~\", &FF, &FF, &FF")]               // pas dans la fonte : l'espace ne change pas
    [InlineData("10 DEFTYPO \"\", &FF, &FF, &FF")]                // texte vide : rien
    public void DEFTYPO_ignore_ce_qui_n_est_pas_dans_la_fonte(string first)
    {
        MiniZ80 cpu = Run(first + "\n20 GRAPHICS PEN 1 : GRAPHICS PAPER 2 : TYPO \"  \", 0, 399");

        AssertChar(cpu, 0, 199, new byte[8], pen: 1, paper: 2);
    }

    // ---------- BLOC (D254) : MODE 1, bloc au point 8 de la ligne du haut, 4 caractères sur 2 rangées ----------

    const string Bloc = "10 BLOC 8, 0, 32, 16, 2\n";
    static readonly byte[] Blank = new byte[8];

    [Fact]
    public void BLOC_efface_sa_zone_au_papier_donne()
    {
        MiniZ80 cpu = Run(Bloc, c => c.ScreenMode = 1);

        Assert.Equal(2, cpu.GetPixel(8 * 2, 199 * 2));                 // coin en haut à gauche
        Assert.Equal(2, cpu.GetPixel(39 * 2, 184 * 2));                // coin en bas à droite
        Assert.Equal(0, cpu.GetPixel(40 * 2, 199 * 2));                // à droite du bloc
        Assert.Equal(0, cpu.GetPixel(8 * 2, 183 * 2));                 // sous le bloc
        Assert.Equal(0, cpu.GetPixel(7 * 2, 199 * 2));                 // à gauche du bloc
    }

    [Fact]
    public void BLOC_sans_papier_prend_GRAPHICS_PAPER()
    {
        MiniZ80 cpu = Run("10 GRAPHICS PAPER 3 : BLOC 8, 0, 32, 16", c => c.ScreenMode = 1);

        Assert.Equal(3, cpu.GetPixel(8 * 2, 199 * 2));
    }

    [Fact]
    public void TYPO_ecrit_dans_le_bloc_sur_son_papier()
    {
        MiniZ80 cpu = Run(Bloc + "20 TYPO \"AB\"", c => c.ScreenMode = 1);

        AssertChar(cpu, 8, 199, AB, paper: 2);
    }

    [Fact]
    public void Comme_PRINT_chaque_TYPO_passe_a_la_ligne()
    {
        MiniZ80 cpu = Run(Bloc + "20 TYPO \"AB\"\n30 TYPO \"AB\"", c => c.ScreenMode = 1);

        AssertChar(cpu, 8, 199, AB, paper: 2);
        AssertChar(cpu, 8, 191, AB, paper: 2);
    }

    [Fact]
    public void Avec_un_point_virgule_TYPO_reste_sur_la_ligne()
    {
        MiniZ80 cpu = Run(Bloc + "20 TYPO \"AB\";\n30 TYPO \"AB\"", c => c.ScreenMode = 1);

        AssertChar(cpu, 8, 199, AB, paper: 2);
        AssertChar(cpu, 16, 199, AB, paper: 2);
        AssertChar(cpu, 8, 191, Blank, paper: 2);
    }

    [Fact]
    public void Avec_un_point_virgule_un_nombre_impair_n_ajoute_pas_d_espace()
    {
        MiniZ80 cpu = Run(Bloc + "20 TYPO \"ABA\";\n30 TYPO \"B\"", c => c.ScreenMode = 1);

        AssertChar(cpu, 8, 199, AB, paper: 2);
        AssertChar(cpu, 16, 199, AB, paper: 2);                      // « A » + « B » du TYPO suivant
        AssertChar(cpu, 24, 199, Blank, paper: 2);
    }

    [Fact]
    public void Une_lettre_seule_avec_point_virgule_se_voit_tout_de_suite()
    {
        MiniZ80 cpu = Run(Bloc + "20 TYPO \"ABA\";", c => c.ScreenMode = 1);

        AssertChar(cpu, 16, 199, [0x00, 0xE0, 0xE0, 0xE0, 0xA0, 0xE0, 0xA0, 0x00], paper: 2);   // « A » + espace
    }

    [Fact]
    public void Une_ligne_pleine_continue_sur_la_suivante()
    {
        MiniZ80 cpu = Run(Bloc + "20 TYPO \"ABABABABAB\"", c => c.ScreenMode = 1);   // 5 caractères, 4 par ligne

        AssertChar(cpu, 32, 199, AB, paper: 2);
        AssertChar(cpu, 8, 191, AB, paper: 2);
        Assert.Equal(0, cpu.GetPixel(40 * 2, 199 * 2));                // rien hors du bloc
    }

    [Fact]
    public void Un_bloc_plein_remonte_d_un_rang()
    {
        MiniZ80 cpu = Run(Bloc + "20 TYPO \"AB\"\n30 TYPO \"  \"\n40 TYPO \"AB\"", c => c.ScreenMode = 1);

        AssertChar(cpu, 8, 199, Blank, paper: 2);                    // la 2e ligne est montée
        AssertChar(cpu, 8, 191, AB, paper: 2);                       // la 3e est en bas
        Assert.Equal(0, cpu.GetPixel(8 * 2, 183 * 2));                 // rien sous le bloc
    }

    [Fact]
    public void x_et_y_comptent_depuis_le_coin_du_bloc()
    {
        MiniZ80 cpu = Run(Bloc + "20 TYPO \"AB\", 8, 8", c => c.ScreenMode = 1);

        AssertChar(cpu, 16, 191, AB, paper: 2);
    }

    [Theory]
    [InlineData(0, 2)]
    [InlineData(2, 0)]                                              // MODE 2 : deux encres seulement (0 et 1)
    public void BLOC_marche_dans_les_autres_MODE(byte mode, byte paper)
    {
        MiniZ80 cpu = Run($"10 BLOC 8, 0, 32, 16, {paper}\n20 TYPO \"AB\";\n30 TYPO \"AB\"", c => c.ScreenMode = mode);

        AssertChar(cpu, 8, 199, AB, paper: paper);
        AssertChar(cpu, 16, 199, AB, paper: paper);
    }

    [Fact]
    public void BLOC_est_coupe_au_bord_droit()
    {
        MiniZ80 cpu = Run("10 BLOC 304, 0, 100, 8, 2\n20 TYPO \"ABABAB\"", c => c.ScreenMode = 1);   // 2 caractères seulement

        AssertChar(cpu, 304, 199, AB, paper: 2);                     // le 3e, après le défilement de la seule rangée
        AssertChar(cpu, 312, 199, Blank, paper: 2);
    }

    // ---------- INPUT TYPO, ACCEPT TYPO (D255) ----------

    static MiniZ80 Typed(string source, string keys, byte mode = 1) => Run(source, c =>
    {
        c.ScreenMode = mode;
        foreach (char key in keys)
            c.KeyQueue.Enqueue((byte)key);
    });

    [Fact]
    public void INPUT_TYPO_et_ACCEPT_TYPO_se_lisent()
    {
        var input = Assert.IsType<InputStatement>(BasicAnalyzer.Analyze("10 INPUT TYPO \"NOM\";N$").Program.Statements[0]);
        Assert.True(input.Typo);
        Assert.Equal("NOM", input.Prompt);
        var accept = Assert.IsType<InputStatement>(BasicAnalyzer.Analyze("10 ACCEPT TYPO \"0123\",2,\"AGE\";A").Program.Statements[0]);
        Assert.True(accept.Typo);
        Assert.NotNull(accept.Allowed);
        Assert.False(Assert.IsType<InputStatement>(BasicAnalyzer.Analyze("10 INPUT A").Program.Statements[0]).Typo);
    }

    [Fact]
    public void INPUT_TYPO_lit_un_texte_dans_le_bloc()
    {
        MiniZ80 cpu = Typed(Bloc + "20 INPUT TYPO \"NOM\";N$\n30 TYPO N$\n40 PRINT N$", "AB\r");

        Assert.Equal("AB\r\n", cpu.Output.ToString());                // rien d'écrit par le firmware avant
        AssertChar(cpu, 8, 191, AB, paper: 2);                         // TYPO N$ : à la ligne après la saisie
    }

    [Fact]
    public void DEL_efface_la_derniere_lettre()
    {
        MiniZ80 cpu = Typed(Bloc + "20 INPUT TYPO N$\n30 PRINT N$", "AX\u007FB\r");

        Assert.Equal("AB\r\n", cpu.Output.ToString());
    }

    [Fact]
    public void INPUT_TYPO_lit_un_nombre_et_recommence_si_c_est_faux()
    {
        MiniZ80 cpu = Typed(Bloc + "20 INPUT TYPO \"NOMBRE\";A\n30 PRINT A", "X\r12\r");

        Assert.Equal(" 12 \r\n", cpu.Output.ToString());             // « ?Redo from start » en petits caractères
    }

    [Fact]
    public void ACCEPT_TYPO_ne_prend_que_les_caracteres_permis()
    {
        MiniZ80 cpu = Typed(Bloc + "20 ACCEPT TYPO \"0123456789\",2,\"AGE\";A\n30 PRINT A", "1a234\r");

        Assert.Equal(" 12 \r\n", cpu.Output.ToString());
    }

    [Fact]
    public void INPUT_TYPO_sans_bloc_au_curseur_graphique()
    {
        MiniZ80 cpu = Typed("10 MOVE 0, 399\n20 INPUT TYPO N$\n30 PRINT N$", "AB\r");

        Assert.Equal("AB\r\n", cpu.Output.ToString());
        Assert.Equal((32, 399), Position(cpu));                        // « ? » puis « AB » : deux caractères de 16
    }

    // ---------- Cartouche GX4000 (D256) : la saisie à la manette, la lettre proposée dessinée par TYPO ----------

    [Fact]
    public void Sur_la_cartouche_INPUT_TYPO_passe_par_la_molette()
    {
        AnalysisResult analysis = BasicAnalyzer.Analyze("10 BLOC 0, 0, 80, 16 : INPUT TYPO N$ : ACCEPT TYPO \"ON\", R$");
        GeneratedProgram cart = CodeGenerator.Generate(analysis.Program, 0x4000, CompilerOptions.Default with { Cartridge = true });
        GeneratedProgram cpc = CodeGenerator.Generate(analysis.Program, 0x4000);

        Assert.Contains(RuntimeLibrary.TypoInputCartName, cart.Modules);
        Assert.DoesNotContain(RuntimeLibrary.TypoInputName, cart.Modules);
        Assert.Contains(RuntimeLibrary.TypoInputName, cpc.Modules);
        Assert.Contains(RuntimeLibrary.AcceptWheelName, cart.Modules);   // ACCEPT TYPO : seulement les caractères permis
    }

    [Fact]
    public void INPUT_TYPO_va_sur_la_cartouche()
    {
        CartridgeResult result = Compiler.CompileToCartridge("10 BLOC 0, 0, 80, 16, 1 : INPUT TYPO \"NOM\"; N$ : TYPO N$");

        Assert.Empty(result.Diagnostics);
        Assert.NotNull(result.Cartridge);
    }
}
