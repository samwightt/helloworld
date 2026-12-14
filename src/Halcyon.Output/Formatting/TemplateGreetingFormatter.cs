using System.Text;
using Halcyon.Domain;

namespace Halcyon.Output.Formatting;

/// <summary>
/// Writes a greeting from a template the user supplied, such as <c>{salutation}, dear {name}!</c>.
/// <c>{salutation}</c> and <c>{name}</c> stand for the two parts of the greeting; <c>{{</c> and
/// <c>}}</c> write a brace. A placeholder may carry a modifier after a colon, <c>{name:upper}</c>, which
/// rewrites that part (the caller decides which modifiers exist). A template must mention <c>{name}</c>
/// so the line says who is greeted.
/// </summary>
internal sealed class TemplateGreetingFormatter : IGreetingFormatter
{
    /// <summary>The placeholder for the greeting's salutation.</summary>
    public const string SalutationPlaceholder = "{salutation}";

    /// <summary>The placeholder for the greeting's recipient.</summary>
    public const string NamePlaceholder = "{name}";

    /// <summary>The template as the user wrote it, kept for display and equality.</summary>
    public string Template { get; }

    private readonly IReadOnlyList<Func<Greeting, string>> parts;

    /// <summary>Creates a formatter from parts that have already been checked.</summary>
    private TemplateGreetingFormatter(string template, IReadOnlyList<Func<Greeting, string>> parts)
    {
        Template = template;
        this.parts = parts;
    }

    /// <summary>Reads a template.</summary>
    /// <param name="template">The template text.</param>
    /// <param name="formatter">The formatter, when the template is valid.</param>
    /// <param name="problem">A sentence saying what is wrong with the template, or <see langword="null"/>.</param>
    /// <param name="modifiers">Finds the rewrite a modifier name stands for, or <see langword="null"/> when there is none; <see langword="null"/> when no modifiers are allowed.</param>
    /// <returns><see langword="true"/> when every placeholder and modifier is known, every brace is matched or doubled, and <c>{name}</c> appears.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="template"/> is <see langword="null"/>.</exception>
    public static bool TryParse(string template, out TemplateGreetingFormatter? formatter, out string? problem, Func<string, Func<string, string>?>? modifiers = null)
    {
        ArgumentNullException.ThrowIfNull(template);

        formatter = null;
        var parts = new List<Func<Greeting, string>>();
        var literal = new StringBuilder();
        var mentionsName = false;
        for (var i = 0; i < template.Length; i++)
        {
            var c = template[i];
            if ((c == '{' || c == '}') && i + 1 < template.Length && template[i + 1] == c)
            {
                literal.Append(c);
                i++;
            }
            else if (c == '{')
            {
                var close = template.IndexOf('}', i);
                var placeholder = close < 0 ? template[i..] : template[i..(close + 1)];
                var inner = close < 0 ? "" : placeholder[1..^1];
                var colon = inner.IndexOf(':');
                var basePlaceholder = colon < 0 ? placeholder : "{" + inner[..colon] + "}";
                Func<Greeting, string>? part = basePlaceholder switch
                {
                    SalutationPlaceholder => greeting => greeting.Salutation.ToString(),
                    NamePlaceholder => greeting => greeting.Recipient.ToString(),
                    _ => null,
                };
                if (part is null)
                {
                    problem = close < 0
                        ? $"The template has a '{{' that is never closed; write '{{{{' for a brace."
                        : $"The template has an unknown placeholder {placeholder}; use {SalutationPlaceholder} or {NamePlaceholder}.";
                    return false;
                }

                if (colon >= 0)
                {
                    var modifierName = inner[(colon + 1)..];
                    var rewrite = modifiers?.Invoke(modifierName);
                    if (rewrite is null)
                    {
                        problem = $"The template has an unknown modifier '{modifierName}' in {placeholder}.";
                        return false;
                    }

                    var unmodified = part;
                    part = greeting => rewrite(unmodified(greeting));
                }

                mentionsName |= basePlaceholder == NamePlaceholder;
                Flush(literal, parts);
                parts.Add(part);
                i = close;
            }
            else if (c == '}')
            {
                problem = "The template has a '}' with no '{'; write '}}' for a brace.";
                return false;
            }
            else
            {
                literal.Append(c);
            }
        }

        if (!mentionsName)
        {
            problem = $"The template must contain {NamePlaceholder}, to say who is greeted.";
            return false;
        }

        Flush(literal, parts);
        formatter = new TemplateGreetingFormatter(template, parts);
        problem = null;
        return true;
    }

    /// <summary>Writes the greeting by filling the template.</summary>
    /// <param name="value">The greeting to write.</param>
    /// <returns>The template with its placeholders replaced.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    public string Format(Greeting value)
    {
        if (value is null)
        {
            throw new ArgumentNullException(nameof(value), "The template formatter has no greeting to write.");
        }

        return string.Concat(parts.Select(part => part(value)));
    }

    /// <summary>Tells whether another formatter was made from the same template text.</summary>
    /// <param name="obj">The object to compare with.</param>
    /// <returns><see langword="true"/> for a template formatter with the same <see cref="Template"/>.</returns>
    public override bool Equals(object? obj) => obj is TemplateGreetingFormatter other && other.Template == Template;

    /// <summary>Gets a hash code that agrees with <see cref="Equals(object?)"/>.</summary>
    /// <returns>The template text's hash code.</returns>
    public override int GetHashCode() => Template.GetHashCode(StringComparison.Ordinal);

    /// <summary>Turns the text gathered so far into a fixed part.</summary>
    private static void Flush(StringBuilder literal, List<Func<Greeting, string>> parts)
    {
        if (literal.Length == 0)
        {
            return;
        }

        var text = literal.ToString();
        parts.Add(_ => text);
        literal.Clear();
    }
}
