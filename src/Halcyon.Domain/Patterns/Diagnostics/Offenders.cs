namespace Halcyon.Domain.Patterns.Diagnostics;

/// <summary>
/// Collects the things that broke a promise while a check is still running, so the check can report
/// all of them at once through <see cref="Breach.UnlessNone"/> instead of stopping at the first
/// (the Notification pattern). A profile that chooses three aspects twice is told about three, in
/// one failure, rather than fixing them one run at a time. Each name is recorded once, in the
/// order it was first seen.
/// </summary>
internal sealed class Offenders
{
    /// <summary>The names recorded so far, in first-seen order.</summary>
    private readonly List<string> _names = [];

    /// <summary>How many distinct offenders have been recorded.</summary>
    public int Count => _names.Count;

    /// <summary>The names recorded so far, each once, in first-seen order.</summary>
    public IReadOnlyList<string> Names => _names;

    /// <summary>Records an offender when a condition says it offended.</summary>
    /// <param name="offended">Whether the thing named broke the promise.</param>
    /// <param name="name">What to call the offender in the report.</param>
    /// <returns><paramref name="offended"/>, so a caller can use the answer as well as record it.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    public bool Add(bool offended, string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        if (offended && !_names.Contains(name, StringComparer.Ordinal))
        {
            _names.Add(name);
        }

        return offended;
    }

    /// <summary>Records every item of a sequence as an offender, for checks that have already found the guilty ones.</summary>
    /// <typeparam name="T">The type of item.</typeparam>
    /// <param name="items">The things that broke the promise.</param>
    /// <param name="name">What to call each item in the report.</param>
    /// <returns>How many items were given, including any that were already recorded.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="items"/> or <paramref name="name"/> is <see langword="null"/>.</exception>
    public int AddEach<T>(IEnumerable<T> items, Func<T, string> name)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(name);
        var given = 0;
        foreach (var item in items)
        {
            Add(true, name(item));
            given++;
        }

        return given;
    }

    /// <summary>Fails with the breach and every recorded offender, or returns quietly when there are none.</summary>
    /// <param name="breach">The promise that was checked.</param>
    /// <param name="label">What the offenders are, such as "Repeated".</param>
    /// <param name="note">Context appended after the offenders; may be empty.</param>
    /// <exception cref="ArgumentNullException"><paramref name="breach"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">At least one offender was recorded.</exception>
    public void Report(Breach breach, string label, string note = "")
    {
        ArgumentNullException.ThrowIfNull(breach);
        breach.UnlessNone(Names, label, note);
    }
}
