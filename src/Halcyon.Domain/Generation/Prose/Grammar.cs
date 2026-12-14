namespace Halcyon.Domain.Generation.Prose;

/// <summary>
/// A context-free text grammar. Each rule is one line, <c>name: first | second | third</c>; an alternative is literal text with
/// <c>{other}</c> references to other rules (<c>{{</c> and <c>}}</c> are literal braces). Blank lines and lines starting with
/// <c>#</c> are ignored. Generating from a rule picks one of its alternatives at random and expands the references in it, so a
/// few lines can describe a great many sentences, names, or stories.
/// </summary>
internal sealed class Grammar
{
    /// <summary>The deepest a chain of rule references may go before generation is abandoned (so a runaway rule cannot hang).</summary>
    public const int MostDepth = 60;

    private readonly Dictionary<string, List<List<Func<State, string>>>> _rules;

    private Grammar(Dictionary<string, List<List<Func<State, string>>>> rules, IReadOnlyList<string> names)
    {
        _rules = rules;
        Rules = names;
    }

    /// <summary>Gets the rule names in the order they were written.</summary>
    public IReadOnlyList<string> Rules { get; }

    /// <summary>
    /// Parses a grammar.
    /// </summary>
    /// <param name="text">The grammar, one rule per line.</param>
    /// <returns>The grammar.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text" /> is <see langword="null" />.</exception>
    /// <exception cref="FormatException">A line is not a rule, a rule is repeated or empty, a brace is stray, or a reference names no rule; the message names the line.</exception>
    public static Grammar Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var rules = new Dictionary<string, List<List<Func<State, string>>>>(StringComparer.Ordinal);
        var names = new List<string>();
        var references = new List<(string Name, int Line)>();
        var lines = text.Split('\n');
        for (var number = 1; number <= lines.Length; number++)
        {
            var line = lines[number - 1].Trim();
            if (line.Length == 0 || line.StartsWith('#'))
            {
                continue;
            }

            var colon = line.IndexOf(':');
            var name = colon < 0 ? "" : line[..colon].Trim();
            if (name.Length == 0 || name.Any(c => char.IsWhiteSpace(c) || c is '{' or '}' or '|'))
            {
                throw new FormatException($"Line {number}: expected 'name: alternative | alternative', with a name that has no spaces or braces.");
            }

            if (rules.ContainsKey(name))
            {
                throw new FormatException($"Line {number}: the rule '{name}' is already defined.");
            }

            var alternatives = new List<List<Func<State, string>>>();
            foreach (var alternative in line[(colon + 1)..].Split('|'))
            {
                try
                {
                    alternatives.Add(BraceTemplate.Parse<State>(alternative.Trim(), (inside, _) =>
                    {
                        var reference = inside.Trim();
                        references.Add((reference, number));
                        return state => state.Expand(reference);
                    }));
                }
                catch (FormatException failure)
                {
                    throw new FormatException($"Line {number}: {failure.Message}");
                }
            }

            rules[name] = alternatives;
            names.Add(name);
        }

        if (names.Count == 0)
        {
            throw new FormatException("The grammar has no rules.");
        }

        var unknown = references.FirstOrDefault(reference => !rules.ContainsKey(reference.Name));
        if (unknown.Name is not null)
        {
            throw new FormatException($"Line {unknown.Line}: there is no rule named '{unknown.Name}'.");
        }

        return new Grammar(rules, names);
    }

    /// <summary>
    /// Generates one piece of text.
    /// </summary>
    /// <param name="start">The rule to start from.</param>
    /// <param name="random">The source of randomness.</param>
    /// <returns>The text.</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null" />.</exception>
    /// <exception cref="ArgumentException"><paramref name="start" /> names no rule.</exception>
    /// <exception cref="InvalidOperationException">References went deeper than <see cref="MostDepth" />, which means a rule keeps expanding itself.</exception>
    public string Generate(string start, Random random)
    {
        ArgumentNullException.ThrowIfNull(start);
        ArgumentNullException.ThrowIfNull(random);
        if (!_rules.ContainsKey(start))
        {
            throw new ArgumentException($"There is no rule named '{start}'. The rules are: {string.Join(", ", Rules)}.", nameof(start));
        }

        return new State(this, random).Expand(start);
    }

    private sealed class State(Grammar grammar, Random random)
    {
        private int _depth;

        public string Expand(string name)
        {
            if (++_depth > MostDepth)
            {
                throw new InvalidOperationException($"The rule '{name}' keeps expanding without end (more than {MostDepth} levels deep).");
            }

            var alternatives = grammar._rules[name];
            var chosen = alternatives[random.Next(alternatives.Count)];
            var text = string.Concat(chosen.Select(part => part(this)));
            _depth--;
            return text;
        }
    }
}
