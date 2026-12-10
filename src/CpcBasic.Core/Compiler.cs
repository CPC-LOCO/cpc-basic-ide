// Copyright (C) 2026 RetroPoke
// Ce programme est un logiciel libre : vous pouvez le redistribuer et/ou le modifier
// selon les termes de la licence publique générale GNU, version 3.
// Il est distribué sans aucune garantie. Voir le fichier LICENSE.

using CpcBasic.Core.Codegen;
using CpcBasic.Core.Language;
using CpcBasic.Core.Output;

namespace CpcBasic.Core;

/// <summary>Résultat d'une compilation. En cas d'erreur, Disk vaut null.</summary>
/// <param name="BinarySize">Taille du binaire Z80 en octets.</param>
/// <param name="Modules">Modules de la bibliothèque liés au binaire.</param>
public sealed record CompileResult(
    IReadOnlyList<Diagnostic> Diagnostics,
    DiskImage? Disk,
    int BinarySize,
    IReadOnlyList<string> Modules)
{
    public bool Success => Disk is not null;

    /// <summary>Les autres programmes compilés en même temps et mis sur la disquette (RUN "nom", D087).</summary>
    public IReadOnlyList<LinkedProgram> Linked { get; init; } = [];

    /// <summary>Les programmes lancés par RUN "nom" qui n'ont pas été trouvés (D087).</summary>
    public IReadOnlyList<string> Missing { get; init; } = [];

    /// <summary>Les mêmes programmes sur une cassette (.cdt, D178) ; null en cas d'erreur.</summary>
    public TapeImage? Tape { get; init; }

    /// <summary>Les fichiers de données mis sur la disquette pour LOAD "nom" (D209) : nom et taille.</summary>
    public IReadOnlyList<LinkedProgram> Data { get; init; } = [];

    /// <summary>Les fichiers de LOAD "nom" qui ne sont pas dans le dossier (D209).</summary>
    public IReadOnlyList<string> MissingData { get; init; } = [];

    /// <summary>Remarques sur ces fichiers (D209) : fichier sans en-tête lu sans adresse...</summary>
    public IReadOnlyList<string> DataNotes { get; init; } = [];
}

/// <summary>
/// Résultat d'une compilation vers la cartouche GX4000 (D182, D183). Cartridge vaut null en cas d'erreur
/// (Diagnostics : fautes du programme ; Problems : ce qui empêche la cartouche). Notes : messages à montrer.
/// </summary>
public sealed record CartridgeResult(IReadOnlyList<Diagnostic> Diagnostics, CartridgeImage? Cartridge, int BinarySize,
                                     IReadOnlyList<string> Notes, IReadOnlyList<string> Problems)
{
    /// <summary>Les autres programmes compilés et rangés dans la cartouche (RUN "nom", D207).</summary>
    public IReadOnlyList<LinkedProgram> Linked { get; init; } = [];

    /// <summary>Les programmes lancés par RUN "nom" qui n'ont pas été trouvés (D207).</summary>
    public IReadOnlyList<string> Missing { get; init; } = [];

    /// <summary>Les fichiers de données rangés dans la cartouche pour LOAD "nom" (D208) : nom et taille.</summary>
    public IReadOnlyList<LinkedProgram> Data { get; init; } = [];

    /// <summary>Les fichiers de LOAD "nom" qui ne sont pas dans le dossier (D208).</summary>
    public IReadOnlyList<string> MissingData { get; init; } = [];
}

/// <summary>Un programme trouvé pour RUN "nom" : son texte et ses réglages (D087).</summary>
public sealed record ProgramSource(string Source, CompilerOptions Options);

/// <summary>Un fichier de données trouvé pour LOAD "nom" (D208) : son nom dans le dossier (« ECRAN.BIN ») et son contenu.</summary>
public sealed record DataFile(string Name, byte[] Content);

/// <summary>Un programme compilé en même temps que celui de l'éditeur (RUN "nom", D087).</summary>
public sealed record LinkedProgram(string Name, int BinarySize);

/// <summary>Le compilateur : analyse le programme, génère le Z80, construit la disquette.</summary>
public static class Compiler
{
    /// <summary>Adresse de chargement et d'exécution du programme dans la mémoire du CPC.</summary>
    public const int LoadAddress = 0x4000;

    /// <summary>D275 : adresse où se charge le programme : le réglage « Début du programme », sauf sur la cartouche.</summary>
    public static int StartOf(CompilerOptions options) =>
        options.Cartridge || !CompilerOptions.IsValidProgramStart(options.ProgramStart) ? LoadAddress : options.ProgramStart;

    /// <summary>D249 : dernier octet que peut occuper le programme sur le CPC (HIMEM avec la disquette).</summary>
    public const int CpcMemoryEnd = 0xA67B;

    /// <param name="programName">Nom des fichiers sur la disquette, 8 caractères au plus.</param>
    /// <param name="options">Réglages choisis dans l'éditeur : machine, variables sans signe (D066).</param>
    public static CompileResult CompileToDisk(string source, string programName, CompilerOptions? options = null) =>
        CompileWithLinked(source, programName, options, _ => null);

    /// <summary>
    /// Compilation en chaîne (lot J4, idée de l'utilisateur, D087) : chaque RUN "nom" écrit en clair fait compiler aussi le
    /// programme « nom » (findProgram le cherche, en général nom.BAS dans le même dossier), puis ceux qu'il lance à son
    /// tour, chacun une seule fois. Tous vont sur la même disquette, chacun avec son chargeur. Un programme introuvable
    /// est seulement signalé (CompileResult.Missing).
    /// </summary>
    /// <param name="findData">D209 : cherche un fichier de LOAD "nom" écrit en clair (comme pour la cartouche, D208) ; il est
    /// mis aussi sur la disquette, et sur la cassette juste après son programme (D211). Null : aucun fichier cherché.</param>
    public static CompileResult CompileWithLinked(string source, string programName, CompilerOptions? options,
                                                  Func<string, ProgramSource?> findProgram, Func<string, DataFile?>? findData = null)
    {
        string mainName = programName.Trim().ToUpperInvariant();
        var waiting = new Queue<(string Name, string Source, CompilerOptions Options, bool Main)>();
        waiting.Enqueue((mainName, source, options ?? CompilerOptions.Default, true));
        var seen = new HashSet<string>(StringComparer.Ordinal) { mainName };
        var diagnostics = new List<Diagnostic>();
        var compiled = new List<(string Name, byte[] Code, bool WithLoader, int Start)>();
        var programs = new List<(string Name, BasicProgram Program, bool Main)>();
        var missing = new List<string>();
        int mainSize = 0;
        IReadOnlyList<string> mainModules = [];

        while (waiting.Count > 0)
        {
            (string name, string text, CompilerOptions settings, bool main) = waiting.Dequeue();
            (IReadOnlyList<Diagnostic> errors, byte[]? code, IReadOnlyList<string> modules, BasicProgram? program) =
                CompileOne(text, settings);
            if (main)
            {
                mainSize = code?.Length ?? 0;
                mainModules = modules;
            }
            if (errors.Count > 0)
            {
                diagnostics.AddRange(main ? errors : errors.Select(d => d with { File = $"{name}.BAS" }));
                continue;
            }
            compiled.Add((name, code!, settings.WithLoader, StartOf(settings)));
            programs.Add((name, program!, main));

            foreach (string next in LaunchedPrograms(program!))
            {
                if (!seen.Add(next))
                    continue;
                ProgramSource? found = findProgram(next);
                if (found is null)
                    missing.Add(next);
                else
                    waiting.Enqueue((next, found.Source, found.Options, false));
            }
        }

        if (diagnostics.Count > 0)
            return new CompileResult(diagnostics, null, mainSize, mainModules) { Missing = missing };

        // D209 : les fichiers de LOAD "nom" écrits en clair, cherchés pour chaque programme (dans l'ordre de ses LOAD)
        var data = new List<LinkedProgram>();
        var missingData = new List<string>();
        var dataNotes = new List<string>();
        var dataOf = new Dictionary<string, List<(string TapeName, DataFile Found, int Type, int Load, int Exec, byte[] Content, string Place, int Line)>>();
        foreach ((string name, BasicProgram program, bool main) in programs)
        {
            var list = new List<(string, DataFile, int, int, int, byte[], string, int)>();
            dataOf[name] = list;
            if (findData is null)
                continue;
            string place = main ? "Ligne" : $"{name}.BAS, ligne";
            foreach (LoadStatement load in DataLoads(program))
            {
                if (load.Name is not StringLiteralExpression literal)
                    continue;
                string wanted = literal.Text.Trim().ToUpperInvariant().TrimStart('!');   // D224 : « ! » = sans messages
                DataFile? found = wanted.Contains('.') ? findData(wanted) : findData(wanted) ?? findData(wanted + ".BIN");
                if (found is null)
                {
                    if (!missingData.Contains(wanted))
                        missingData.Add(wanted);
                    continue;
                }
                (int type, int loadAt, int exec, byte[] content, bool header) = ReadAmsdos(found.Content);
                if (!header && load.Address is null)
                    dataNotes.Add($"{place} {load.SourceLine} : LOAD \"{literal.Text}\" : {found.Name} n'a pas d'en-tête AMSDOS, " +
                                  $"son adresse n'est donc pas connue. Écrivez-la après le nom, par exemple LOAD \"{literal.Text}\",&C000.");
                list.Add((wanted, found, type, loadAt, exec, content, place, load.SourceLine));
            }
        }

        // D269 : les fichiers lus octet par octet (UNPACK) ont l'en-tête qu'AMSDOS leur donnerait
        var byCharacter = new HashSet<string>(programs.SelectMany(p => p.Program.Statements.OfType<UnpackStatement>())
            .Select(u => u.Name).OfType<StringLiteralExpression>().Select(l => l.Text.Trim().ToUpperInvariant().TrimStart('!')),
            StringComparer.Ordinal);
        var disk = new DiskImage();
        var tape = new TapeImage();
        var onDisk = new HashSet<string>(StringComparer.Ordinal);
        var onTape = new HashSet<string>(StringComparer.Ordinal);
        bool first = true;   // le programme de l'éditeur
        foreach ((string name, byte[] code, bool withLoader, int start) in compiled)
        {
            if (withLoader)   // sans chargeur (D168) : NOM.BIN seul, RUN"NOM" le trouve
            {
                byte[] loader = BasicLoader.Build($"{name}.BIN", start - 1, start);
                disk.AddFile(name, "BAS", AmsdosFileType.Basic, 0x0170, 0x0000, loader);
            }
            disk.AddFile(name, "BIN", AmsdosFileType.Binary, start, start, code);
            onDisk.Add(Gx4000System.NormalName($"{name}.BIN"));
            onDisk.Add(Gx4000System.NormalName($"{name}.BAS"));

            byte[] tapeCode = withLoader ? code : TapeCopy(code);   // D179 : pas de disquette rebranchée
            if (!first)       // D180 : lancé par RUN "nom", qui cherche NOM.BIN : seul, sans chargeur
                tape.AddFile($"{name}.BIN", AmsdosFileType.Binary, start, start, tapeCode);
            else if (withLoader)
            {
                // D226 : LOAD"!NOM.BIN" : le programme se charge sans messages (la cassette continue de tourner)
                byte[] loader = BasicLoader.Build($"!{name}.BIN", start - 1, start);
                tape.AddFile(name, AmsdosFileType.Basic, 0x0170, 0x0000, loader);   // D178 : RUN"" lit d'abord le chargeur
                tape.AddFile($"{name}.BIN", AmsdosFileType.Binary, start, start, code);
            }
            else
                tape.AddFile(name, AmsdosFileType.Binary, start, start, tapeCode);
            first = false;

            // D209 : ses fichiers de données sur la disquette ; D211 : et sur la cassette, juste après lui, dans l'ordre de
            // ses LOAD (la cassette se lit d'un bout à l'autre), sous le nom écrit dans LOAD
            foreach ((string tapeName, DataFile found, int type, int loadAt, int exec, byte[] content, string place, int line)
                     in dataOf.GetValueOrDefault(name) ?? [])
            {
                string normal = Gx4000System.NormalName(found.Name);
                if (onDisk.Add(normal))
                {
                    try
                    {
                        disk.AddFile(normal[..8].TrimEnd(), normal[8..].TrimEnd(), (AmsdosFileType)(type & 0xFF), loadAt, exec, content,
                                     byCharacter.Contains(tapeName));   // D269 : lu par UNPACK
                        data.Add(new LinkedProgram(found.Name, content.Length));
                    }
                    catch (Exception ex) when (ex is InvalidOperationException or ArgumentException)
                    {
                        dataNotes.Add($"{place} {line} : {found.Name} n'a pas pu être mis sur la disquette : {ex.Message}");
                    }
                }
                if (onTape.Add(tapeName))
                {
                    try
                    {
                        tape.AddFile(tapeName, (AmsdosFileType)(type & 0xFF), loadAt, exec, content);
                    }
                    catch (ArgumentException ex)
                    {
                        dataNotes.Add($"{place} {line} : {found.Name} n'a pas pu être mis sur la cassette : {ex.Message}");
                    }
                }
            }
        }

        return new CompileResult([], disk, mainSize, mainModules)
        {
            Linked = compiled.Skip(1).Select(c => new LinkedProgram(c.Name, c.Code.Length)).ToList(),
            Missing = missing,
            Tape = tape,
            Data = data,
            MissingData = missingData,
            DataNotes = dataNotes
        };
    }

    /// <summary>
    /// Cartouche GX4000 (D182) : le programme compilé (avec chargeur : pas de disquette rebranchée au départ), précédé
    /// de notre petit système (Gx4000System). Manettes (D183) : chaque touche d'INKEY(n) écrite en clair qui n'est pas
    /// dans la correspondance de base reçoit un bouton libre (Notes le dit) ; plus de bouton libre : Problems, pas de
    /// cartouche. INKEY avec un numéro calculé : un avertissement dans Notes. INPUT, LINE INPUT : saisie à la manette (D184).
    /// RUN "nom" (D207) : comme F5 (D087), chaque programme lancé par RUN "nom" écrit en clair est compilé aussi (findProgram
    /// le cherche) et rangé dans la cartouche, après le premier ; RUN "nom" l'y retrouve, le recopie en mémoire et le lance.
    /// Les touches placées sur la manette et la saisie à la manette valent pour tous les programmes de la cartouche.
    /// LOAD "nom" (D208) : chaque fichier de LOAD écrit en clair est cherché dans le dossier (findData : « NOM », puis
    /// « NOM.BIN », comme AMSDOS) et rangé dans la cartouche ; avec un en-tête AMSDOS, son adresse y est lue, sinon LOAD
    /// doit donner l'adresse.
    /// </summary>
    /// <param name="programName">Nom du programme de l'éditeur (pour un RUN "nom" qui revient à lui).</param>
    /// <param name="findData">Cherche un fichier de données par son nom (avec ou sans extension) ; null : absent.</param>
    public static CartridgeResult CompileToCartridge(string source, CompilerOptions? options = null, string? programName = null,
                                                     Func<string, ProgramSource?>? findProgram = null,
                                                     Func<string, DataFile?>? findData = null)
    {
        static CompilerOptions ForCartridge(CompilerOptions settings)
        {
            settings = settings with { WithLoader = true, Cartridge = true };
            if (settings.Target == TargetMachine.Cpc464)            // D196 : nos calculs à virgule sont aux adresses du 664 / 6128
                settings = settings with { Target = TargetMachine.AllCpc };
            return settings;
        }

        string mainName = (programName ?? "").Trim().ToUpperInvariant();
        var waiting = new Queue<(string Name, string Source, CompilerOptions Options, bool Main)>();
        waiting.Enqueue((mainName, source, ForCartridge(options ?? CompilerOptions.Default), true));
        var seen = new HashSet<string>(StringComparer.Ordinal) { mainName };
        var diagnostics = new List<Diagnostic>();
        var compiled = new List<(string Name, byte[] Code, BasicProgram Program, bool Main)>();
        var missing = new List<string>();
        var launched = new HashSet<string>(StringComparer.Ordinal);
        int mainSize = 0;

        while (waiting.Count > 0)
        {
            (string name, string text, CompilerOptions settings, bool main) = waiting.Dequeue();
            (IReadOnlyList<Diagnostic> errors, byte[]? code, _, BasicProgram? program) = CompileOne(text, ForCartridge(settings));
            if (main)
                mainSize = code?.Length ?? 0;
            if (errors.Count > 0)
            {
                diagnostics.AddRange(main ? errors : errors.Select(d => d with { File = $"{name}.BAS" }));
                continue;
            }
            compiled.Add((name, code!, program!, main));
            foreach (string next in LaunchedPrograms(program!))
            {
                launched.Add(next);
                if (!seen.Add(next) || findProgram is null)
                {
                    if (findProgram is null && next != mainName && !missing.Contains(next))
                        missing.Add(next);
                    continue;
                }
                ProgramSource? found = findProgram(next);
                if (found is null)
                    missing.Add(next);
                else
                    waiting.Enqueue((next, found.Source, found.Options, false));
            }
        }
        if (diagnostics.Count > 0)
            return new CartridgeResult(diagnostics, null, mainSize, [], []) { Missing = missing };

        var notes = new List<string>();
        var problems = new List<string>();
        var links = new List<Gx4000System.KeyLink>();
        var placed = new HashSet<int>(Gx4000System.BaseKeys.Select(k => k.Key));
        bool withInput = false;
        foreach ((string name, byte[] code, BasicProgram program, bool main) in compiled)
        {
            string place = main ? "Ligne" : $"{name}.BAS, ligne";
            if (code.Length > Gx4000System.MaxProgram)
                problems.Add($"{(main ? "Le programme" : $"{name}.BAS")} fait {code.Length} octets : sur la cartouche, la mémoire en " +
                             $"accepte {Gx4000System.MaxProgram} au plus.");
            foreach (Statement statement in program.Statements)
            {
                if (statement is InputStatement or LineInputStatement && !withInput)
                {
                    withInput = true;                       // D184 : une seule fois, la saisie à la manette est ajoutée
                    notes.Add($"{place} {statement.SourceLine} : {(statement is InputStatement { Allowed: not null } ? "ACCEPT" : statement is InputStatement ? "INPUT" : "LINE INPUT")} : sur la console, " +
                              "saisie à la manette : haut et bas changent de lettre, le tir 2 change de groupe (majuscules, minuscules, " +
                              "chiffres, signes), droite écrit la lettre, gauche efface, le tir 1 valide.");
                }
                foreach (Expression expression in AstWalker.All(statement))
                {
                    if (expression is not CallExpression { Function: "INKEY" } inkey || inkey.Arguments.Count == 0)
                        continue;
                    if (inkey.Arguments[0] is not NumberExpression { Value: int key })
                    {
                        notes.Add($"{place} {statement.SourceLine} : INKEY avec un numéro de touche calculé : seules les touches de la " +
                                  "manette répondent (tir 1 = espace 47, tir 2 = ENTRÉE 18, flèches 0, 1, 2, 8, manettes 72 à 77 et 48 à 53).");
                        continue;
                    }
                    if (!placed.Add(key))
                        continue;
                    if (links.Count >= Gx4000System.FreeButtons.Count)
                    {
                        problems.Add($"{place} {statement.SourceLine} : INKEY({key}) : plus aucun bouton libre sur les manettes pour cette touche " +
                                     $"({Gx4000System.FreeButtons.Count} touches en plus au plus). Utilisez JOY(0) ou les touches de la manette.");
                        continue;
                    }
                    (int joystick, int buttons, string buttonName) = Gx4000System.FreeButtons[links.Count];
                    links.Add(new Gx4000System.KeyLink(key, joystick, buttons));
                    notes.Add($"{place} {statement.SourceLine} : INKEY({key}) : sur la console, la touche {key} correspondra {buttonName}." +
                              (joystick == 0 && buttons == 0x20 ? " Le tir 2 sert aussi de touche ENTRÉE : il « appuie » sur les deux." : ""));
                }
            }
        }
        // D207 : les programmes lancés par RUN "nom" sont rangés dans la cartouche (le premier aussi, si l'un d'eux y revient)
        var files = compiled.Where(c => !c.Main || (c.Name.Length > 0 && launched.Contains(c.Name)))
                            .Select(c => new Gx4000System.CartFile($"{c.Name}.BIN", 2, LoadAddress, LoadAddress, c.Code))
                            .ToList();

        // D208 : les fichiers de LOAD "nom" écrits en clair, cherchés dans le dossier
        var stored = new HashSet<string>(files.Select(f => Gx4000System.NormalName(f.Name)), StringComparer.Ordinal);
        var dataFiles = new List<Gx4000System.CartFile>();
        var missingData = new List<string>();
        foreach ((string name, _, BasicProgram program, bool main) in compiled)
        {
            string place = main ? "Ligne" : $"{name}.BAS, ligne";
            foreach (LoadStatement load in DataLoads(program))
            {
                if (load.Name is not StringLiteralExpression literal)
                {
                    notes.Add($"{place} {load.SourceLine} : LOAD avec un nom calculé : le fichier n'est pas cherché ; " +
                              "seuls les fichiers déjà dans la cartouche pourront être lus.");
                    continue;
                }
                string wanted = literal.Text.Trim().ToUpperInvariant().TrimStart('!');   // D224 : « ! » = sans messages
                DataFile? found = null;
                if (findData is not null)
                    found = wanted.Contains('.') ? findData(wanted) : findData(wanted) ?? findData(wanted + ".BIN");
                if (found is null)
                {
                    if (!missingData.Contains(wanted))
                        missingData.Add(wanted);
                    continue;
                }
                (int type, int loadAt, int exec, byte[] content, bool header) = ReadAmsdos(found.Content);
                if (!header && load.Address is null)
                    problems.Add($"{place} {load.SourceLine} : LOAD \"{literal.Text}\" : {found.Name} n'a pas d'en-tête AMSDOS, " +
                                 $"son adresse n'est donc pas connue. Écrivez-la après le nom, par exemple LOAD \"{literal.Text}\",&C000.");
                if (content.Length > 0xFFFF)
                    problems.Add($"{place} {load.SourceLine} : {found.Name} fait {content.Length} octets : 65 535 au plus.");
                if (stored.Add(Gx4000System.NormalName(found.Name)))
                    dataFiles.Add(new Gx4000System.CartFile(found.Name, type, loadAt, exec, content));
            }
        }
        files.AddRange(dataFiles);
        if (problems.Count > 0)
            return new CartridgeResult([], null, mainSize, notes, problems) { Missing = missing, MissingData = missingData };
        try
        {
            CartridgeImage cartridge = Gx4000System.Build(compiled[0].Code, links, withInput, files);
            return new CartridgeResult([], cartridge, mainSize, notes, problems)
            {
                Linked = compiled.Where(c => !c.Main).Select(c => new LinkedProgram(c.Name, c.Code.Length)).ToList(),
                Missing = missing,
                Data = dataFiles.Select(f => new LinkedProgram(f.Name, f.Data.Length)).ToList(),
                MissingData = missingData
            };
        }
        catch (InvalidOperationException ex)
        {
            return new CartridgeResult([], null, mainSize, notes, [ex.Message]) { Missing = missing, MissingData = missingData };
        }
    }

    /// <summary>
    /// D208 : un fichier avec ou sans en-tête AMSDOS (128 octets ; somme des octets 0 à 66 rangée en 67 et 68). Avec : type,
    /// adresses de chargement et de lancement, et longueur lus dans l'en-tête. Sans : fichier binaire, adresses à 0.
    /// </summary>
    // Les fichiers à mettre avec le programme : ceux de LOAD (D209), et ceux d'UNPACK (D267), qui savent leur adresse
    static IEnumerable<LoadStatement> DataLoads(BasicProgram program) =>
        program.Statements.Select(st => st switch
        {
            LoadStatement load => load,
            UnpackStatement unpack => new LoadStatement(unpack.SourceLine, unpack.Name, unpack.Address ?? new NumberExpression(0)),
            _ => null
        }).OfType<LoadStatement>();

    public static (int Type, int Load, int Exec, byte[] Content, bool Header) ReadAmsdos(byte[] file)
    {
        if (file.Length >= 128)
        {
            int sum = 0;
            for (int i = 0; i <= 66; i++)
                sum += file[i];
            if (sum != 0 && (sum & 0xFFFF) == (file[67] | file[68] << 8))
            {
                int length = file[64] | file[65] << 8 | file[66] << 16;
                length = Math.Min(length, file.Length - 128);
                return (file[18], file[21] | file[22] << 8, file[26] | file[27] << 8, file[128..(128 + length)], true);
            }
        }
        return (2, 0, 0, file, false);
    }

    /// <summary>
    /// Copie pour la cassette d'un programme sans chargeur (D179). Au départ, ce programme rebranche la disquette si le
    /// firmware vient d'être remis à zéro (D168) : LD A,(&amp;BC77) / CP &amp;CF / JR NZ,+9 / … / CALL &amp;BCCB. Venu d'une
    /// cassette, il ne doit pas le faire (ses fichiers resteraient sinon sur la disquette) : JR NZ devient JR, toujours
    /// pris. Le programme de la disquette ne change pas.
    /// </summary>
    public static byte[] TapeCopy(byte[] code)
    {
        byte[] copy = (byte[])code.Clone();
        if (copy.Length > 6 && copy[0] == 0x3A && copy[1] == 0x77 && copy[2] == 0xBC && copy[3] == 0xFE && copy[4] == 0xCF
            && copy[5] == 0x20)
            copy[5] = 0x18;
        return copy;
    }

    /// <summary>Les programmes lancés par RUN "nom" écrit en clair (sans point, ou en .BIN), en majuscules.</summary>
    public static IEnumerable<string> LaunchedPrograms(BasicProgram program)
    {
        foreach (Statement statement in program.Statements)
        {
            if (statement is not RunFileStatement { Name: StringLiteralExpression literal })
                continue;
            string name = literal.Text.Trim().ToUpperInvariant().TrimStart('!');   // D224 : RUN"!NOM" lance NOM
            int dot = name.IndexOf('.');
            if (dot >= 0)
            {
                if (name[(dot + 1)..] != "BIN")
                    continue;
                name = name[..dot];
            }
            if (name.Length is > 0 and <= 8)
                yield return name;
        }
    }

    static (IReadOnlyList<Diagnostic> Errors, byte[]? Code, IReadOnlyList<string> Modules, BasicProgram? Program)
        CompileOne(string source, CompilerOptions options)
    {
        AnalysisResult analysis = BasicAnalyzer.Analyze(source, options);
        if (analysis.HasErrors)
            return (analysis.Diagnostics, null, [], null);

        int start = StartOf(options);   // D275 : réglage « Début du programme »
        GeneratedProgram generated = CodeGenerator.Generate(analysis.Program, start, options);

        // MEMORY adresse : le programme (code, textes et variables) doit finir au plus tard à cette adresse
        int lastAddress = start + generated.Code.Length - 1;
        if (generated.MemoryLimit >= 0 && lastAddress > generated.MemoryLimit)
        {
            var tooLarge = new Diagnostic(DiagnosticCode.ProgramTooLarge, generated.MemoryLine,
                                          $"{lastAddress:X4}|{generated.MemoryLimit:X4}|{start:X4}");
            return (Diagnostic.WithBasicLines([tooLarge], source), generated.Code, generated.Modules, null);   // D234
        }

        // D249 : sans MEMORY, le programme doit finir au plus tard à &A67B (au-dessus : la mémoire du système). Avant, il se
        // compilait, puis le CPC répondait « Memory full » au lancement (carte de Noël, 4 déc. 2026). La cartouche a sa
        // propre limite (Gx4000System.MaxProgram).
        if (generated.MemoryLimit < 0 && !options.Cartridge && lastAddress > CpcMemoryEnd)
        {
            var tooLarge = new Diagnostic(DiagnosticCode.ProgramTooLarge, 0, $"{lastAddress:X4}|{CpcMemoryEnd:X4}|{start:X4}", "CPC");
            return ([tooLarge], generated.Code, generated.Modules, null);
        }
        return ([], generated.Code, generated.Modules, analysis.Program);
    }
}
