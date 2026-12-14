namespace Halcyon.Domain.Logic;

/// <summary>A propositional expression such as <c>a and (b or not c) -&gt; d</c>, parsed once and evaluated over any assignment of its variables.</summary>
internal sealed class BooleanExpression
{
    /// <summary>The most variables an expression may have (a truth table has 2^n rows).</summary>
    public const int MostVariables = 12;

    private readonly Func<bool[], bool> evaluate;

    private BooleanExpression(IReadOnlyList<string> variables, Func<bool[], bool> evaluate)
    {
        Variables = variables;
        this.evaluate = evaluate;
    }

    /// <summary>Gets the variable names in order of first appearance.</summary>
    public IReadOnlyList<string> Variables { get; }

    /// <summary>Parses an expression. From loosest to tightest: <c>iff</c> (<c>&lt;-&gt;</c>), <c>implies</c> (<c>-&gt;</c>, right-associative), <c>or</c> (<c>|</c>), <c>xor</c> (<c>^</c>), <c>and</c> (<c>&amp;</c>), <c>not</c> (<c>!</c>, <c>~</c>); constants are <c>true</c> and <c>false</c>.</summary>
    /// <param name="text">The expression.</param>
    /// <returns>The expression.</returns>
    /// <exception cref="FormatException">The text is not a well-formed expression or has too many variables.</exception>
    public static BooleanExpression Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var parser = new Parser(Tokenize(text));
        var node = parser.ParseAll();
        if (parser.Variables.Count > MostVariables)
        {
            throw new FormatException($"An expression may have at most {MostVariables} variables.");
        }

        return new BooleanExpression(parser.Variables, node);
    }

    /// <summary>Evaluates the expression.</summary>
    /// <param name="values">One value per variable, in <see cref="Variables" /> order.</param>
    /// <returns>The truth value.</returns>
    /// <exception cref="ArgumentException">There is not one value per variable.</exception>
    public bool Evaluate(bool[] values)
    {
        ArgumentNullException.ThrowIfNull(values);
        return values.Length == Variables.Count ? evaluate(values) : throw new ArgumentException("Give one value per variable.", nameof(values));
    }

    /// <summary>Evaluates every assignment, the first variable changing slowest (so rows count up in binary with false first).</summary>
    /// <returns>Each assignment with its result.</returns>
    public IEnumerable<(bool[] Values, bool Result)> Table()
    {
        var count = Variables.Count;
        for (var row = 0; row < 1 << count; row++)
        {
            var values = new bool[count];
            for (var variable = 0; variable < count; variable++)
            {
                values[variable] = (row >> (count - 1 - variable) & 1) == 1;
            }

            yield return (values, evaluate(values));
        }
    }

    /// <summary>Draws the truth table.</summary>
    /// <returns>A header line, one line per row (<c>a b | 1</c>) and a closing verdict: <c>tautology</c>, <c>contradiction</c> or <c>contingent (k of n rows true)</c>.</returns>
    public IReadOnlyList<string> RenderTable()
    {
        var rows = Table().ToList();
        var lines = new List<string> { Variables.Count == 0 ? "result" : $"{string.Join(' ', Variables)} | result" };
        foreach (var (values, result) in rows)
        {
            var cells = values.Select((value, column) => (value ? "1" : "0").PadRight(Variables[column].Length));
            lines.Add(values.Length == 0 ? (result ? "1" : "0") : $"{string.Join(' ', cells)} | {(result ? 1 : 0)}");
        }

        var ones = rows.Count(row => row.Result);
        lines.Add(ones == rows.Count ? "tautology" : ones == 0 ? "contradiction" : $"contingent ({ones} of {rows.Count} rows true)");
        return lines;
    }

    /// <summary>Says how two expressions differ, or that they do not.</summary>
    /// <param name="other">The other expression.</param>
    /// <returns><c>equivalent</c>, or <c>not equivalent: they differ when a=0, b=1</c>.</returns>
    public string DescribeComparison(BooleanExpression other) =>
        FindDifference(other) is { } difference
            ? $"not equivalent: they differ when {string.Join(", ", difference.Select(pair => $"{pair.Key}={(pair.Value ? 1 : 0)}"))}"
            : "equivalent";

    /// <summary>Compares two expressions over the union of their variables.</summary>
    /// <param name="other">The other expression.</param>
    /// <returns>An assignment (variable names with values) on which they differ, or <see langword="null" /> when they are equivalent.</returns>
    public IReadOnlyDictionary<string, bool>? FindDifference(BooleanExpression other)
    {
        ArgumentNullException.ThrowIfNull(other);
        var names = Variables.Union(other.Variables).ToList();
        if (names.Count > MostVariables)
        {
            throw new ArgumentException($"The two expressions together have more than {MostVariables} variables.", nameof(other));
        }

        for (var row = 0; row < 1 << names.Count; row++)
        {
            var assignment = names.Select((name, index) => (name, value: (row >> (names.Count - 1 - index) & 1) == 1)).ToDictionary(pair => pair.name, pair => pair.value);
            if (evaluate([.. Variables.Select(name => assignment[name])]) != other.evaluate([.. other.Variables.Select(name => assignment[name])]))
            {
                return assignment;
            }
        }

        return null;
    }

    private static List<string> Tokenize(string text)
    {
        var tokens = new List<string>();
        var index = 0;
        while (index < text.Length)
        {
            var c = text[index];
            if (char.IsWhiteSpace(c))
            {
                index++;
            }
            else if (char.IsLetter(c) || c == '_')
            {
                var start = index;
                while (index < text.Length && (char.IsLetterOrDigit(text[index]) || text[index] == '_'))
                {
                    index++;
                }

                tokens.Add(text[start..index]);
            }
            else if (char.IsDigit(c))
            {
                tokens.Add(c == '1' ? "true" : c == '0' ? "false" : throw new FormatException($"Unexpected '{c}'."));
                index++;
            }
            else
            {
                var symbol = new[] { "<->", "<=>", "->", "=>", "&&", "||" }.FirstOrDefault(candidate => string.CompareOrdinal(text, index, candidate, 0, candidate.Length) == 0)
                    ?? (("&|^!~()".Contains(c)) ? c.ToString() : throw new FormatException($"Unexpected '{c}'."));
                tokens.Add(symbol);
                index += symbol.Length;
            }
        }

        return tokens;
    }

    private sealed class Parser(List<string> tokens)
    {
        private int position;

        public List<string> Variables { get; } = [];

        public Func<bool[], bool> ParseAll()
        {
            if (tokens.Count == 0)
            {
                throw new FormatException("There is no expression.");
            }

            var node = Iff();
            return position == tokens.Count ? node : throw new FormatException($"Unexpected '{tokens[position]}'.");
        }

        private static bool Is(string token, params string[] names) => names.Contains(token, StringComparer.OrdinalIgnoreCase);

        private bool Take(params string[] names)
        {
            if (position < tokens.Count && Is(tokens[position], names))
            {
                position++;
                return true;
            }

            return false;
        }

        private Func<bool[], bool> Iff()
        {
            var left = Implies();
            while (Take("iff", "<->", "<=>", "xnor"))
            {
                var (a, b) = (left, Implies());
                left = values => a(values) == b(values);
            }

            return left;
        }

        private Func<bool[], bool> Implies()
        {
            var left = Or();
            if (Take("implies", "->", "=>"))
            {
                var (a, b) = (left, Implies());
                return values => !a(values) || b(values);
            }

            return left;
        }

        private Func<bool[], bool> Or()
        {
            var left = Xor();
            while (Take("or", "|", "||"))
            {
                var (a, b) = (left, Xor());
                left = values => a(values) || b(values);
            }

            return left;
        }

        private Func<bool[], bool> Xor()
        {
            var left = And();
            while (Take("xor", "^"))
            {
                var (a, b) = (left, And());
                left = values => a(values) != b(values);
            }

            return left;
        }

        private Func<bool[], bool> And()
        {
            var left = Not();
            while (Take("and", "&", "&&"))
            {
                var (a, b) = (left, Not());
                left = values => a(values) && b(values);
            }

            return left;
        }

        private Func<bool[], bool> Not()
        {
            if (Take("not", "!", "~"))
            {
                var inner = Not();
                return values => !inner(values);
            }

            return Atom();
        }

        private Func<bool[], bool> Atom()
        {
            if (position >= tokens.Count)
            {
                throw new FormatException("The expression ends too soon.");
            }

            var token = tokens[position++];
            if (token == "(")
            {
                var inner = Iff();
                return Take(")") ? inner : throw new FormatException("A '(' has no matching ')'.");
            }

            if (Is(token, "true"))
            {
                return _ => true;
            }

            if (Is(token, "false"))
            {
                return _ => false;
            }

            if (!(char.IsLetter(token[0]) || token[0] == '_') || Is(token, "and", "or", "xor", "not", "implies", "iff", "xnor"))
            {
                throw new FormatException($"Unexpected '{token}'.");
            }

            var index = Variables.IndexOf(token);
            if (index < 0)
            {
                Variables.Add(token);
                index = Variables.Count - 1;
            }

            return values => values[index];
        }
    }
}
