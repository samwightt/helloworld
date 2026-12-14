using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Lines;
using Halcyon.Domain.Text.Rewriting;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary>
/// <c>halcyon grep</c>: keeps the lines of a file or standard input that match a regular expression (or, inverted, those that do not),
/// optionally with surrounding context lines, line numbers, or just a count. Finding nothing is not an error, so it is safe as a pipeline stage.
/// </summary>
internal sealed class GrepSubcommand : ISubcommand
{
    private const string Context = "--context";
    private const string IgnoreCase = "--ignore-case";
    private const string Invert = "--invert";
    private const string Number = "--number";
    private const string Count = "--count";

    /// <inheritdoc />
    public string Name => "grep";

    /// <inheritdoc />
    public string Summary => "Keep the lines that match a regular expression, with optional context.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon grep <regex> [<file> | -] [{IgnoreCase}] [{Invert}] [{Number}] [{Count}] [{Context} <n>]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Context], [IgnoreCase, Invert, Number, Count], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count is 0 or > 2)
        {
            return SubcommandCatalog.Refuse(this, io, "Give a regular expression and at most one file.");
        }

        if (!parsed.TryGetBoundedNumber(Context, 0, 1000, 0, out var context, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        PatternRewriter matcher;
        try
        {
            matcher = new PatternRewriter(parsed.Positionals[0], parsed.Has(IgnoreCase));
        }
        catch (ArgumentException failure)
        {
            return SubcommandCatalog.Refuse(this, io, $"The regular expression: {failure.Message.Split(" (Parameter")[0]}");
        }

        var source = parsed.Positionals.Count == 1 ? SubcommandInput.Standard : parsed.Positionals[1];
        if (!SubcommandInput.TryRead(Name, io, source, out var text))
        {
            return ExitCode.Failure;
        }

        try
        {
            var found = LineSearch.Find(LineSplitter.Split(text), matcher.IsMatch, parsed.Has(Invert), context);
            if (parsed.Has(Count))
            {
                io.Out.WriteLine(found.Count(line => line.IsMatch));
            }
            else
            {
                foreach (var line in LineSearch.Format(found, parsed.Has(Number), context > 0))
                {
                    io.Out.WriteLine(line);
                }
            }

            return ExitCode.Success;
        }
        catch (InvalidOperationException failure)
        {
            io.Error.WriteLine($"halcyon grep: {failure.Message}");
            return ExitCode.Failure;
        }
    }
}
