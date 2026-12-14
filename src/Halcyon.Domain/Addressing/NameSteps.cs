using Halcyon.Domain.Patterns.Rules;
using Halcyon.Domain.Text.Measuring;

namespace Halcyon.Domain.Addressing;

/// <summary>The catalogue of things that can be done to a list of names: the rules behind the name-shaping options. Each method makes one <see cref="INameStep"/>; the command line only chooses which to run, and with what.</summary>
internal static class NameSteps
{
    /// <summary>What marks a name that <see cref="Truncating"/> cut short.</summary>
    public const string Ellipsis = "...";

    /// <summary>Keeps each name once, the first spelling, ignoring case.</summary>
    /// <param name="label">What the step is called in a problem message.</param>
    /// <returns>The step.</returns>
    public static INameStep Unique(string label) =>
        NameStep.Reshaping(label, names => names.DistinctBy(name => name, StringComparer.OrdinalIgnoreCase).ToArray());

    /// <summary>Keeps only the listed people, ignoring case; an entry may be a <see cref="NamePattern"/> such as <c>A*</c>.</summary>
    /// <param name="label">What the step is called in a problem message.</param>
    /// <param name="wanted">The people to keep.</param>
    /// <returns>The step.</returns>
    public static INameStep Only(string label, IReadOnlyList<string> wanted) =>
        NameStep.Filtering(label, Specification<string>.Where("listed", Matching(wanted)));

    /// <summary>Leaves out the listed people, ignoring case; an entry may be a <see cref="NamePattern"/> such as <c>*son</c>.</summary>
    /// <param name="label">What the step is called in a problem message.</param>
    /// <param name="left">The people to leave out.</param>
    /// <returns>The step.</returns>
    public static INameStep Exclude(string label, IReadOnlyList<string> left) =>
        NameStep.Filtering(label, Specification<string>.Where("not listed", name => !Matching(left)(name)));

    /// <summary>Swaps people for other names, matching ignoring case; an old name may be a <see cref="NamePattern"/> such as <c>Rob*</c>.</summary>
    /// <param name="label">What the step is called in a problem message.</param>
    /// <param name="swaps">Each old name (or pattern) with its new one; when several pairs match a name the later one wins.</param>
    /// <returns>The step.</returns>
    public static INameStep Rename(string label, IEnumerable<(string Old, string New)> swaps)
    {
        var rules = new PersonalRules<string>(Argument.NotNull(swaps, typeof(NameSteps)).Select(swap => KeyValuePair.Create(swap.Old, swap.New)));
        return NameStep.Rewriting(label, name => rules.TryFind(name, out var replacement) ? replacement : name);
    }

    /// <summary>Tests whether a name is picked out by any of a list of names or patterns.</summary>
    private static Func<string, bool> Matching(IReadOnlyList<string> listed)
    {
        var patterns = listed.Select(entry => new NamePattern(entry)).ToArray();
        return name => patterns.Any(pattern => pattern.IsMatch(name));
    }

    /// <summary>Leaves out names with fewer visible characters than a minimum.</summary>
    /// <param name="label">What the step is called in a problem message.</param>
    /// <param name="shortest">The fewest visible characters a name may have.</param>
    /// <returns>The step.</returns>
    public static INameStep MinLength(string label, int shortest) =>
        NameStep.Filtering(label, Specification<string>.Where("long enough", name => TextExtent.Measure(name) >= shortest));

    /// <summary>Leaves out names with more visible characters than a maximum.</summary>
    /// <param name="label">What the step is called in a problem message.</param>
    /// <param name="longest">The most visible characters a name may have.</param>
    /// <returns>The step.</returns>
    public static INameStep MaxLength(string label, int longest) =>
        NameStep.Filtering(label, Specification<string>.Where("short enough", name => TextExtent.Measure(name) <= longest));

    /// <summary>Leaves out names with fewer words (runs of non-space characters) than a minimum.</summary>
    /// <param name="label">What the step is called in a problem message.</param>
    /// <param name="fewest">The fewest words a name may have.</param>
    /// <returns>The step.</returns>
    public static INameStep MinWords(string label, int fewest) =>
        NameStep.Filtering(label, Specification<string>.Where("enough words", name => WordCount(name) >= fewest));

    /// <summary>Leaves out names with more words (runs of non-space characters) than a maximum.</summary>
    /// <param name="label">What the step is called in a problem message.</param>
    /// <param name="most">The most words a name may have.</param>
    /// <returns>The step.</returns>
    public static INameStep MaxWords(string label, int most) =>
        NameStep.Filtering(label, Specification<string>.Where("few enough words", name => WordCount(name) <= most));

    private static int WordCount(string name) => name.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;

    /// <summary>Keeps names containing some text, ignoring case.</summary>
    /// <param name="label">What the step is called in a problem message.</param>
    /// <param name="part">The text a name must contain.</param>
    /// <returns>The step.</returns>
    public static INameStep Containing(string label, string part) =>
        NameStep.Filtering(label, Specification<string>.Where("containing", name => name.Contains(part, StringComparison.OrdinalIgnoreCase)));

    /// <summary>Leaves out names containing some text, ignoring case.</summary>
    /// <param name="label">What the step is called in a problem message.</param>
    /// <param name="part">The text a name must not contain.</param>
    /// <returns>The step.</returns>
    public static INameStep NotContaining(string label, string part) =>
        NameStep.Filtering(label, Specification<string>.Where("not containing", name => !name.Contains(part, StringComparison.OrdinalIgnoreCase)));

    /// <summary>Keeps names that begin with some text, ignoring case.</summary>
    /// <param name="label">What the step is called in a problem message.</param>
    /// <param name="prefix">The text a name must begin with.</param>
    /// <returns>The step.</returns>
    public static INameStep StartingWith(string label, string prefix) =>
        NameStep.Filtering(label, Specification<string>.Where("starting with", name => name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)));

    /// <summary>Leaves out names that begin with some text, ignoring case.</summary>
    /// <param name="label">What the step is called in a problem message.</param>
    /// <param name="prefix">The text a name must not begin with.</param>
    /// <returns>The step.</returns>
    public static INameStep NotStartingWith(string label, string prefix) =>
        NameStep.Filtering(label, Specification<string>.Where("not starting with", name => !name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)));

    /// <summary>Leaves out names that end with some text, ignoring case.</summary>
    /// <param name="label">What the step is called in a problem message.</param>
    /// <param name="suffix">The text a name must not end with.</param>
    /// <returns>The step.</returns>
    public static INameStep NotEndingWith(string label, string suffix) =>
        NameStep.Filtering(label, Specification<string>.Where("not ending with", name => !name.EndsWith(suffix, StringComparison.OrdinalIgnoreCase)));

    /// <summary>Keeps names whose first letter is one of some letters, ignoring case.</summary>
    /// <param name="label">What the step is called in a problem message.</param>
    /// <param name="letters">The letters a name may begin with, such as <c>AEI</c>.</param>
    /// <returns>The step.</returns>
    public static INameStep InitialIn(string label, string letters) =>
        NameStep.Filtering(label, Specification<string>.Where("beginning with one of the letters", name => name.Length > 0 && letters.Contains(name[0], StringComparison.OrdinalIgnoreCase)));

    /// <summary>Keeps names that end with some text, ignoring case.</summary>
    /// <param name="label">What the step is called in a problem message.</param>
    /// <param name="suffix">The text a name must end with.</param>
    /// <returns>The step.</returns>
    public static INameStep EndingWith(string label, string suffix) =>
        NameStep.Filtering(label, Specification<string>.Where("ending with", name => name.EndsWith(suffix, StringComparison.OrdinalIgnoreCase)));

    /// <summary>Puts the names in an order.</summary>
    /// <param name="label">What the step is called in a problem message.</param>
    /// <param name="order">The ordering, such as <see cref="NameOrders.Ascending"/>.</param>
    /// <returns>The step.</returns>
    public static INameStep Ordered(string label, Func<IReadOnlyList<string>, IReadOnlyList<string>> order) => NameStep.Reshaping(label, order);

    /// <summary>Puts the listed people (or patterns) first, in the list's order.</summary>
    /// <param name="label">What the step is called in a problem message.</param>
    /// <param name="priority">The names or patterns, most wanted first.</param>
    /// <returns>The step.</returns>
    public static INameStep Prioritised(string label, IReadOnlyList<string> priority) =>
        NameStep.Reshaping(label, names => NameOrders.Prioritised(names, priority));

    /// <summary>Mixes the names up, repeatably.</summary>
    /// <param name="label">What the step is called in a problem message.</param>
    /// <param name="seed">What fixes the mix.</param>
    /// <returns>The step.</returns>
    public static INameStep Shuffle(string label, int seed) => NameStep.Reshaping(label, names => NameOrders.Shuffled(names, seed));

    /// <summary>Drops the first few names.</summary>
    /// <param name="label">What the step is called in a problem message.</param>
    /// <param name="count">How many to drop.</param>
    /// <returns>The step, which fails when it drops everyone.</returns>
    public static INameStep Skip(string label, int count) => NameStep.Selecting(label, names => names.Skip(count).ToArray());

    /// <summary>Drops the last few names.</summary>
    /// <param name="label">What the step is called in a problem message.</param>
    /// <param name="count">How many to drop.</param>
    /// <returns>The step, which fails when it drops everyone.</returns>
    public static INameStep SkipLast(string label, int count) => NameStep.Selecting(label, names => names.SkipLast(count).ToArray());

    /// <summary>Keeps every nth name, starting with the first.</summary>
    /// <param name="label">What the step is called in a problem message.</param>
    /// <param name="step">The spacing between the names kept; 1 keeps all.</param>
    /// <returns>The step.</returns>
    public static INameStep Every(string label, int step) => NameStep.Reshaping(label, names => names.Where((_, index) => index % step == 0).ToArray());

    /// <summary>Keeps only the first few names.</summary>
    /// <param name="label">What the step is called in a problem message.</param>
    /// <param name="count">How many to keep.</param>
    /// <returns>The step.</returns>
    public static INameStep First(string label, int count) => NameStep.Reshaping(label, names => names.Take(count).ToArray());

    /// <summary>Keeps only the last few names.</summary>
    /// <param name="label">What the step is called in a problem message.</param>
    /// <param name="count">How many to keep.</param>
    /// <returns>The step.</returns>
    public static INameStep Last(string label, int count) => NameStep.Reshaping(label, names => names.TakeLast(count).ToArray());

    /// <summary>Reduces each name to its first word.</summary>
    /// <param name="label">What the step is called in a problem message.</param>
    /// <returns>The step.</returns>
    public static INameStep FirstWords(string label) => NameStep.Rewriting(label, NameParts.First);

    /// <summary>Reduces each name to its last word.</summary>
    /// <param name="label">What the step is called in a problem message.</param>
    /// <returns>The step.</returns>
    public static INameStep LastWords(string label) => NameStep.Rewriting(label, NameParts.Last);

    /// <summary>Reduces each name to its initials.</summary>
    /// <param name="label">What the step is called in a problem message.</param>
    /// <returns>The step.</returns>
    public static INameStep Initials(string label) => NameStep.Rewriting(label, NameParts.Initials);

    /// <summary>Tidies the spacing inside each name.</summary>
    /// <param name="label">What the step is called in a problem message.</param>
    /// <returns>The step.</returns>
    public static INameStep Tidied(string label) => NameStep.Rewriting(label, NameParts.Tidied);

    /// <summary>Writes each name surname first (<c>Lovelace, Ada</c>).</summary>
    /// <param name="label">What the step is called in a problem message.</param>
    /// <returns>The step.</returns>
    public static INameStep SurnameFirst(string label) => NameStep.Rewriting(label, NameParts.SurnameFirst);

    /// <summary>Writes the words of every name in the opposite order (<c>Ada Lovelace</c> becomes <c>Lovelace Ada</c>).</summary>
    /// <param name="label">What the step is called in a problem message.</param>
    /// <returns>The step.</returns>
    public static INameStep ReversedWords(string label) => NameStep.Rewriting(label, NameParts.ReverseWords);

    /// <summary>Writes each name without accents.</summary>
    /// <param name="label">What the step is called in a problem message.</param>
    /// <returns>The step.</returns>
    public static INameStep Unaccented(string label) => NameStep.Rewriting(label, NameParts.Unaccented);

    /// <summary>Leaves out names that use any character outside plain ASCII (accents, other scripts, emoji).</summary>
    /// <param name="label">What the step is called in a problem message.</param>
    /// <returns>The step.</returns>
    public static INameStep AsciiOnly(string label) =>
        NameStep.Filtering(label, Specification<string>.Where("plain ASCII", name => name.All(character => character < 128)));

    /// <summary>Cuts long names short, counting visible characters.</summary>
    /// <param name="label">What the step is called in a problem message.</param>
    /// <param name="longest">The most visible characters kept before the <see cref="Ellipsis"/>.</param>
    /// <returns>The step.</returns>
    public static INameStep Truncating(string label, int longest) =>
        NameStep.Rewriting(label, name => TextExtent.Measure(name) > longest ? TextExtent.Take(name, longest) + Ellipsis : name);

    /// <summary>Puts a title in front of each name.</summary>
    /// <param name="label">What the step is called in a problem message.</param>
    /// <param name="title">The title, such as <c>Dr</c>.</param>
    /// <returns>The step.</returns>
    public static INameStep Titled(string label, string title) => NameStep.Rewriting(label, name => title + " " + name);
}
