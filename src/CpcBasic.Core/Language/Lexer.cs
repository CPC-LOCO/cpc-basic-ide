// Copyright (C) 2026 RetroPoke
// Ce programme est un logiciel libre : vous pouvez le redistribuer et/ou le modifier
// selon les termes de la licence publique générale GNU, version 3.
// Il est distribué sans aucune garantie. Voir le fichier LICENSE.

namespace CpcBasic.Core.Language;

public enum TokenKind
{
    LineNumber,   // numéro au début d'une ligne
    Word,         // mot (commande ou variable), toujours en majuscules
    String,       // texte entre guillemets (sans les guillemets)
    Number,
    HexNumber,    // &C9, &HC9 (hexadécimal) ou &X1010 (binaire), de 0 à &FFFF ; Text garde l'écriture d'origine (lot D, D060)
    Caret,        // ^ : puissance (lot D, D060)
    At,           // @ : adresse d'une variable (D061)
    Hash,         // # : numéro de fenêtre (flux) dans PRINT #1, WINDOW #1... (lot H1, D072)
    Bar,          // | : commande RSX (|DISC, |GPEN,3...) (lot K2, D089)
    DataItem,     // un élément de DATA, tel qu'il est écrit (sans les espaces autour ; guillemets gardés) (D064)
    Colon,
    Semicolon,
    Comma,
    Plus,
    Minus,
    Star,
    Slash,
    Equals,
    NotEqual,
    Less,
    LessEqual,
    Greater,
    GreaterEqual,
    LeftParen,
    RightParen,
    EndOfLine,
    EndOfFile
}

/// <param name="Line">Ligne de l'éditeur, à partir de 1.</param>
/// <param name="Column">Colonne, à partir de 1.</param>
public readonly record struct Token(TokenKind Kind, string Text, int Line, int Column);

/// <summary>Découpe un programme BASIC en jetons. Chaque ligne se termine par un jeton EndOfLine.</summary>
public static class Lexer
{
    public static List<Token> Tokenize(string source, List<Diagnostic> diagnostics)
    {
        var tokens = new List<Token>();
        string[] lines = source.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');

        for (int n = 0; n < lines.Length; n++)
        {
            TokenizeLine(lines[n], n + 1, tokens, diagnostics);
            tokens.Add(new Token(TokenKind.EndOfLine, "", n + 1, lines[n].Length + 1));
        }

        tokens.Add(new Token(TokenKind.EndOfFile, "", lines.Length, 1));
        return tokens;
    }

    static void TokenizeLine(string text, int line, List<Token> tokens, List<Diagnostic> diagnostics)
    {
        int i = 0;
        bool first = true;   // vrai tant qu'aucun jeton n'a été lu sur la ligne

        while (i < text.Length)
        {
            char c = text[i];
            int column = i + 1;

            if (char.IsWhiteSpace(c))
            {
                i++;
                continue;
            }

            // Commentaire avec apostrophe : le reste de la ligne est ignoré
            if (c == '\'')
                return;

            // Texte entre guillemets
            if (c == '"')
            {
                int end = text.IndexOf('"', i + 1);
                if (end < 0)
                {
                    // D237 : sans guillemet de fin, le texte va jusqu'au bout de la ligne, « : » compris, comme le vrai
                    // BASIC (SugarBox, 1er déc. 2026 : 10 PRINT "AB:PRINT 5 affiche AB:PRINT 5)
                    tokens.Add(new Token(TokenKind.String, text[(i + 1)..], line, column));
                    return;
                }
                tokens.Add(new Token(TokenKind.String, text.Substring(i + 1, end - i - 1), line, column));
                i = end + 1;
                first = false;
                continue;
            }

            // Nombre : le premier nombre de la ligne est son numéro
            // Nombre à virgule (lot F1b, D068) : 3.14, .5, 1E5, 2.5E-3 (pas pour le numéro de ligne)
            if (char.IsDigit(c) || (c == '.' && !first && i + 1 < text.Length && char.IsDigit(text[i + 1])))
            {
                int start = i;
                while (i < text.Length && char.IsDigit(text[i]))
                    i++;
                if (!first)
                {
                    if (i < text.Length && text[i] == '.')
                    {
                        i++;
                        while (i < text.Length && char.IsDigit(text[i]))
                            i++;
                    }
                    if (i < text.Length && (text[i] == 'E' || text[i] == 'e'))
                    {
                        int exponent = i + 1;
                        if (exponent < text.Length && (text[exponent] == '+' || text[exponent] == '-'))
                            exponent++;
                        if (exponent < text.Length && char.IsDigit(text[exponent]))
                        {
                            i = exponent;
                            while (i < text.Length && char.IsDigit(text[i]))
                                i++;
                        }
                    }
                }
                tokens.Add(new Token(first ? TokenKind.LineNumber : TokenKind.Number,
                                     text[start..i].ToUpperInvariant(), line, column));
                first = false;
                continue;
            }

            // Nombre hexadécimal (&C9, &HC9) ou binaire (&X1010), comme le Locomotive BASIC (lot D, D060)
            if (c == '&')
            {
                int start = i;
                i++;
                int radix = 16;
                if (i < text.Length && char.ToUpperInvariant(text[i]) == 'H')
                {
                    i++;
                }
                else if (i < text.Length && char.ToUpperInvariant(text[i]) == 'X')
                {
                    radix = 2;
                    i++;
                }

                int digits = i;
                while (i < text.Length && (radix == 2 ? (text[i] is '0' or '1') : Uri.IsHexDigit(text[i])))
                    i++;

                string written = text[start..i].ToUpperInvariant();
                first = false;
                if (i == digits)
                {
                    diagnostics.Add(new Diagnostic(DiagnosticCode.ExpectedHexDigits, line, written));
                    continue;
                }
                if (HexValue(written) is null)
                {
                    diagnostics.Add(new Diagnostic(DiagnosticCode.HexNumberOutOfRange, line, written));
                    continue;
                }
                tokens.Add(new Token(TokenKind.HexNumber, written, line, column));
                continue;
            }

            // Mot : commande ou variable. Suffixes : $ chaîne, % entier, ! réel.
            // D133 : lettres sans accent seulement (A à Z), comme le CPC ; une lettre accentuée hors d'un texte est refusée
            if (char.IsAsciiLetter(c))
            {
                int start = i;
                while (i < text.Length && (char.IsAsciiLetterOrDigit(text[i]) || text[i] == '.'))
                    i++;
                if (i < text.Length && (text[i] == '$' || text[i] == '%' || text[i] == '!'))
                    i++;

                string word = text[start..i].ToUpperInvariant();
                if (word == "REM")
                    return;   // commentaire : le reste de la ligne est ignoré

                if (word.Length > 2 && word.StartsWith("FN", StringComparison.Ordinal))
                {
                    // FNDOUBLE = FN DOUBLE, comme le Locomotive qui lit FN comme un mot à part (lot K7, D095)
                    tokens.Add(new Token(TokenKind.Word, "FN", line, column));
                    tokens.Add(new Token(TokenKind.Word, word[2..], line, column + 2));
                    first = false;
                    continue;
                }
                tokens.Add(new Token(TokenKind.Word, word, line, column));
                first = false;
                if (word == "DATA")
                    i = TokenizeData(text, i, line, tokens);   // la suite de DATA est gardée telle quelle (D064)
                continue;
            }

            // « ? » est un raccourci de PRINT, comme dans le Locomotive BASIC
            if (c == '?')
            {
                tokens.Add(new Token(TokenKind.Word, "PRINT", line, column));
                i++;
                first = false;
                continue;
            }

            // Comparaisons : <  <=  <>  >  >=
            if (c == '<' || c == '>')
            {
                string op = c.ToString();
                if (i + 1 < text.Length && (text[i + 1] == '=' || (c == '<' && text[i + 1] == '>')))
                    op += text[i + 1];

                TokenKind opKind = op switch
                {
                    "<" => TokenKind.Less,
                    "<=" => TokenKind.LessEqual,
                    "<>" => TokenKind.NotEqual,
                    ">" => TokenKind.Greater,
                    _ => TokenKind.GreaterEqual
                };
                tokens.Add(new Token(opKind, op, line, column));
                i += op.Length;
                first = false;
                continue;
            }

            TokenKind? kind = c switch
            {
                ':' => TokenKind.Colon,
                ';' => TokenKind.Semicolon,
                ',' => TokenKind.Comma,
                '+' => TokenKind.Plus,
                '-' => TokenKind.Minus,
                '*' => TokenKind.Star,
                '/' => TokenKind.Slash,
                '\\' => TokenKind.Slash,   // « \ » : division entière du Locomotive BASIC
                '=' => TokenKind.Equals,
                '^' => TokenKind.Caret,
                '@' => TokenKind.At,
                '#' => TokenKind.Hash,
                '|' => TokenKind.Bar,
                '(' => TokenKind.LeftParen,
                ')' => TokenKind.RightParen,
                _ => null
            };

            if (kind is TokenKind k)
                tokens.Add(new Token(k, c.ToString(), line, column));
            else
                diagnostics.Add(new Diagnostic(DiagnosticCode.UnexpectedCharacter, line, c.ToString()));

            i++;
            first = false;
        }
    }

    /// <summary>
    /// Éléments de DATA (D064) : jusqu'à « : » ou la fin de la ligne (hors guillemets), séparés par des virgules. Chaque élément
    /// devient un jeton DataItem (texte d'origine sans les espaces autour ; un élément entre guillemets garde ses guillemets),
    /// avec un jeton Comma entre deux éléments. « DATA » seul donne un élément vide. Renvoie la position après les éléments.
    /// </summary>
    static int TokenizeData(string text, int i, int line, List<Token> tokens)
    {
        while (true)
        {
            int start = i;
            bool quoted = false;
            while (i < text.Length && (quoted || (text[i] != ',' && text[i] != ':')))
            {
                if (text[i] == '"')
                    quoted = !quoted;
                i++;
            }
            tokens.Add(new Token(TokenKind.DataItem, text[start..i].Trim(), line, start + 1));
            if (i < text.Length && text[i] == ',')
            {
                tokens.Add(new Token(TokenKind.Comma, ",", line, i + 1));
                i++;
                continue;
            }
            return i;                                   // sur « : » (traité normalement ensuite) ou à la fin
        }
    }

    /// <summary>
    /// Valeur d'un nombre écrit &amp;C9, &amp;HC9 ou &amp;X1010 : de 0 à 65535, ou null s'il est trop grand (D060).
    /// Comme sur le CPC, de &amp;8000 à &amp;FFFF il vaut le même mot de 16 bits qu'un entier négatif (&amp;FFFF = -1).
    /// </summary>
    public static int? HexValue(string written)
    {
        string digits = written.TrimStart('&');
        int radix = 16;
        if (digits.StartsWith('H'))
        {
            digits = digits[1..];
        }
        else if (digits.StartsWith('X'))
        {
            digits = digits[1..];
            radix = 2;
        }

        long value = 0;
        foreach (char d in digits)
        {
            value = value * radix + Convert.ToInt32(d.ToString(), 16);
            if (value > 0xFFFF)
                return null;
        }
        return (int)value;
    }
}
