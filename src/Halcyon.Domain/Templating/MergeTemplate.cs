using Halcyon.Domain.Generation.Prose;
using Halcyon.Domain.Text.Casing;

namespace Halcyon.Domain.Templating;

/// <summary>
/// A mail-merge template: text with <c>{name}</c> placeholders, or <c>{name|case}</c> to rewrite the value in one of the
/// <see cref="LetterCases" /> (<c>{city|upper}</c>). <c>{{</c> and <c>}}</c> are literal braces.
/// </summary>
internal sealed class MergeTemplate
{
    private readonly List<Func<IReadOnlyDictionary<string, string>, string>> _parts;

    private MergeTemplate(List<Func<IReadOnlyDictionary<string, string>, string>> parts, IReadOnlyList<string> variables)
    {
        _parts = parts;
        Variables = variables;
    }

    /// <summary>Gets the distinct variable names the template uses, in order of first use.</summary>
    public IReadOnlyList<string> Variables { get; }

    /// <summary>
    /// Parses a template.
    /// </summary>
    /// <param name="text">The template text.</param>
    /// <returns>The template.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text" /> is <see langword="null" />.</exception>
    /// <exception cref="FormatException">A brace is stray or unclosed, a placeholder has no name, or its case is unknown.</exception>
    public static MergeTemplate Parse(string text)
    {
        var variables = new List<string>();
        var parts = BraceTemplate.Parse<IReadOnlyDictionary<string, string>>(text, (inside, position) =>
        {
            var pieces = inside.Split('|');
            var name = pieces[0].Trim();
            if (name.Length == 0 || pieces.Length > 2)
            {
                throw new FormatException($"The placeholder at position {position} must look like {{name}} or {{name|case}}.");
            }

            Func<string, string> rewrite = value => value;
            if (pieces.Length == 2)
            {
                var caseName = pieces[1].Trim();
                if (!LetterCases.TryFind(caseName, out rewrite!))
                {
                    throw new FormatException($"Unknown case '{caseName}' in the placeholder at position {position}. Choose one of: {string.Join(", ", LetterCases.Names)}.");
                }
            }

            if (!variables.Contains(name))
            {
                variables.Add(name);
            }

            return values => rewrite(values[name]);
        });
        return new MergeTemplate(parts, variables);
    }

    /// <summary>
    /// Fills in the placeholders.
    /// </summary>
    /// <param name="values">A value for every name in <see cref="Variables" />.</param>
    /// <returns>The filled-in text.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="values" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentException">A variable has no value.</exception>
    public string Render(IReadOnlyDictionary<string, string> values)
    {
        ArgumentNullException.ThrowIfNull(values);
        var missing = Variables.FirstOrDefault(name => !values.ContainsKey(name));
        if (missing is not null)
        {
            throw new ArgumentException($"There is no value for '{missing}'.", nameof(values));
        }

        return string.Concat(_parts.Select(part => part(values)));
    }
}
