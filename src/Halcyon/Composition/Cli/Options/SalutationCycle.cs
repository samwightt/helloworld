using Halcyon.Domain;
using Halcyon.Domain.Addressing;

namespace Halcyon.Composition.Cli.Options;

/// <summary>Reads the value of <c>--salutation-cycle</c>: a comma-separated list of opening words handed out to the people greeted in turn.</summary>
internal static class SalutationCycle
{
    /// <summary>Reads the list and turns each entry into a salutation.</summary>
    /// <param name="text">What the user typed, such as <c>Hi,Yo,Hey</c>.</param>
    /// <param name="recase">The letter-case rule the salutations are written in.</param>
    /// <param name="cycle">The salutations, in the order typed.</param>
    /// <param name="problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when the list has no empty entry and every entry can open a greeting.</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null"/>.</exception>
    public static bool TryRead(string text, Func<string, string> recase, out IReadOnlyList<Salutation> cycle, out string? problem)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(recase);

        return EntryList.TryRead(text, CommandLine.SalutationCycleOption, "entry", (string word, out Salutation salutation, out string? failure) =>
        {
            salutation = default!;
            failure = null;
            try
            {
                salutation = new Salutation(recase(word));
                return true;
            }
            catch (ArgumentException error)
            {
                failure = $"{CommandLine.SalutationCycleOption} cannot use '{word}': {error.Message.Split('\n')[0].TrimEnd('.')}";
                return false;
            }
        }, out cycle, out problem);
    }
}
