using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Rewriting;

namespace Halcyon.Composition.Subcommands.Transforms.Editing;

/// <summary>
/// <c>halcyon replace</c>: regular-expression find and replace over a file or standard input. By default it writes the text with every
/// match replaced; <c>--only-matching</c> lists just the matches (rewritten when <c>--with</c> is given) and <c>--count</c> counts them.
/// </summary>
internal sealed class ReplaceSubcommand : ISubcommand
{
    private const string Find = "--find";
    private const string With = "--with";
    private const string IgnoreCase = "--ignore-case";
    private const string OnlyMatching = "--only-matching";
    private const string Count = "--count";

    /// <inheritdoc />
    public string Name => "replace";

    /// <inheritdoc />
    public string Summary => "Regular-expression find and replace over a file or standard input.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon replace [<file> | -] {Find} <regex> [{With} <text>] [{IgnoreCase}] [{OnlyMatching}] [{Count}]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Find, With], [IgnoreCase, OnlyMatching, Count], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count > 1)
        {
            return SubcommandCatalog.Refuse(this, io, $"Unexpected argument '{parsed.Positionals[1]}'.");
        }

        if (!parsed.TryGet(Find, out var pattern))
        {
            return SubcommandCatalog.Refuse(this, io, $"{Find} needs a regular expression.");
        }

        var hasWith = parsed.TryGet(With, out var replacement);
        if (!hasWith && !parsed.Has(OnlyMatching) && !parsed.Has(Count))
        {
            return SubcommandCatalog.Refuse(this, io, $"Give {With} <text> to replace matches, or {OnlyMatching} or {Count}.");
        }

        if (parsed.Has(Count) && (hasWith || parsed.Has(OnlyMatching)))
        {
            return SubcommandCatalog.Refuse(this, io, $"{Count} cannot be combined with {With} or {OnlyMatching}.");
        }

        PatternRewriter rewriter;
        try
        {
            rewriter = new PatternRewriter(pattern, parsed.Has(IgnoreCase));
        }
        catch (ArgumentException failure)
        {
            return SubcommandCatalog.Refuse(this, io, $"{Find}: {failure.Message.Split(" (Parameter")[0]}");
        }

        var source = parsed.Positionals.Count == 0 ? SubcommandInput.Standard : parsed.Positionals[0];
        if (!SubcommandInput.TryRead(Name, io, source, out var text))
        {
            return ExitCode.Failure;
        }

        try
        {
            if (parsed.Has(Count))
            {
                io.Out.WriteLine(rewriter.Matches(text).Count);
            }
            else if (parsed.Has(OnlyMatching))
            {
                foreach (var match in rewriter.Matches(text, hasWith ? replacement : null))
                {
                    io.Out.WriteLine(match);
                }
            }
            else
            {
                io.Out.Write(rewriter.Replace(text, replacement));
            }

            return ExitCode.Success;
        }
        catch (InvalidOperationException failure)
        {
            io.Error.WriteLine($"halcyon replace: {failure.Message}");
            return ExitCode.Failure;
        }
    }
}
