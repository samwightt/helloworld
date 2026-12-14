using Halcyon.Composition.Cli;
namespace Halcyon.Composition.Cli.Options;

/// <summary>Reads the comma-separated <c>left=right</c> pairs that options such as <c>--rename</c> and <c>--language-for</c> take.</summary>
internal static class PairList
{
    /// <summary>Splits a typed list of pairs.</summary>
    /// <param name="text">What the user typed, such as <c>Bob=Robert, Liz=Elizabeth</c>.</param>
    /// <param name="option">The option the text belongs to, named in the problem.</param>
    /// <param name="shape">What each pair should look like, such as <c>old=new</c>, named in the problem.</param>
    /// <param name="separator">What separates the pairs; a comma unless the right-hand sides may contain commas.</param>
    /// <param name="pairs">The trimmed pairs in the order typed; empty when there is a problem.</param>
    /// <param name="problem">A sentence saying which pair is wrong, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when every pair has exactly one <c>=</c> with some text on both sides.</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null"/>.</exception>
    public static bool TryRead(string text, string option, string shape, out IReadOnlyList<(string Left, string Right)> pairs, out string? problem, char separator = NameList.Separator)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(option);
        ArgumentNullException.ThrowIfNull(shape);

        var read = new List<(string, string)>();
        foreach (var pair in text.Split(separator))
        {
            var parts = pair.Split('=');
            if (parts.Length != 2 || parts[0].Trim().Length == 0 || parts[1].Trim().Length == 0)
            {
                pairs = [];
                problem = $"{option} needs {(separator == NameList.Separator ? "comma" : separator == ';' ? "semicolon" : separator.ToString())}-separated {shape} pairs, not '{pair.Trim()}'.";
                return false;
            }

            read.Add((parts[0].Trim(), parts[1].Trim()));
        }

        pairs = read;
        problem = null;
        return true;
    }
}
