using Halcyon.Composition.Cli;
namespace Halcyon.Composition.Cli.Choices;

/// <summary>
/// An ordered table of values a user picks by name on the command line (styles, cases, languages).
/// Names compare without regard to case and are listed in the order given, so every table of choices
/// looks things up and lists itself the same way instead of each repeating a dictionary plus a
/// parallel list of names.
/// </summary>
/// <typeparam name="TValue">What a name stands for.</typeparam>
internal sealed class NamedTable<TValue>
{
    /// <summary>The values by name, compared without regard to case.</summary>
    private readonly Dictionary<string, TValue> _values = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Creates the table from its entries.</summary>
    /// <param name="entries">The names and what they stand for, in the order they are listed.</param>
    /// <exception cref="ArgumentNullException"><paramref name="entries"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Two entries share a name (ignoring case), or a name is blank.</exception>
    public NamedTable(params (string Name, TValue Value)[] entries)
    {
        if (entries is null)
        {
            throw new ArgumentNullException(nameof(entries), "A table of named choices needs its entries.");
        }

        foreach (var (name, value) in entries)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("A named choice needs a name that is not blank.", nameof(entries));
            }

            if (!_values.TryAdd(name, value))
            {
                throw new ArgumentException($"The name '{name}' appears more than once.", nameof(entries));
            }
        }

        Names = entries.Select(entry => entry.Name).ToArray();
    }

    /// <summary>The names, in the order the table was given them.</summary>
    public IReadOnlyList<string> Names { get; }

    /// <summary>Finds what a name stands for.</summary>
    /// <param name="name">The name, in any case.</param>
    /// <param name="value">What it stands for, when the name is known.</param>
    /// <returns><see langword="true"/> when <paramref name="name"/> is in the table.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    public bool TryFind(string name, out TValue value)
    {
        if (name is null)
        {
            throw new ArgumentNullException(nameof(name), "There is no name to look up.");
        }

        return _values.TryGetValue(name, out value!);
    }
}
