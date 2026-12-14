using Halcyon.Domain;

namespace Halcyon.Composition.Cli.Options;

/// <summary>Reads the value of <c>--salutation-for</c>: <c>name=words</c> pairs giving particular people their own opening words.</summary>
internal static class SalutationOverrides
{
    /// <summary>Reads the pairs and turns each text into a salutation.</summary>
    /// <param name="text">What the user typed, such as <c>Ada=Howdy,Grace=Ahoy</c>.</param>
    /// <param name="recase">The letter-case rule the salutations are written in.</param>
    /// <param name="own">Each person with their salutation, in the order typed.</param>
    /// <param name="problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when every pair is <c>name=words</c> and every salutation can be used.</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null"/>.</exception>
    public static bool TryRead(string text, Func<string, string> recase, out IReadOnlyList<KeyValuePair<string, Salutation>> own, out string? problem)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(recase);

        own = [];
        if (!PairList.TryRead(text, CommandLine.SalutationForOption, "name=words", out var pairs, out problem))
        {
            return false;
        }

        var read = new List<KeyValuePair<string, Salutation>>();
        foreach (var (name, words) in pairs)
        {
            try
            {
                read.Add(KeyValuePair.Create(name, new Salutation(recase(words))));
            }
            catch (ArgumentException failure)
            {
                problem = $"{CommandLine.SalutationForOption} cannot use '{words}' for {name}: {failure.Message.Split('\n')[0].TrimEnd('.')}";
                return false;
            }
        }

        own = read;
        return true;
    }
}
