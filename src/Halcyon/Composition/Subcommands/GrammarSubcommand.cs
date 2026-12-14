using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation;

namespace Halcyon.Composition.Subcommands;

/// <summary>
/// <c>halcyon grammar</c>: generates text from a grammar file of <c>name: option | option</c> rules that refer to each other as <c>{rule}</c>.
/// </summary>
internal sealed class GrammarSubcommand : ISubcommand
{
    private const string Start = "--start";
    private const string Count = "--count";
    private const string Seed = "--seed";
    private const int MostCount = 10_000;

    /// <inheritdoc />
    public string Name => "grammar";

    /// <inheritdoc />
    public string Summary => "Generate text from a grammar file of rules like 'greeting: hello | {hi} there'.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon grammar <grammar-file | -> [{Start} <rule>] [{Count} <n>] [{Seed} <n>]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Start, Count, Seed], [], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count != 1)
        {
            return SubcommandCatalog.Refuse(this, io, "Give the grammar file, or - to read it from standard input.");
        }

        if (!parsed.TryGetBoundedNumber(Count, 1, MostCount, 1, out var count, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        var source = parsed.Positionals[0];
        string text;
        try
        {
            text = SubcommandInput.Read(io, source);
        }
        catch (Exception failure) when (SubcommandInput.IsUnreadable(failure))
        {
            io.Error.WriteLine($"halcyon grammar: cannot read '{source}': {failure.Message}");
            return ExitCode.Failure;
        }

        try
        {
            var grammar = Grammar.Parse(text);
            var start = parsed.TryGet(Start, out var chosen) ? chosen : grammar.Rules[0];
            var random = new Random(seed);
            for (var line = 0; line < count; line++)
            {
                io.Out.WriteLine(grammar.Generate(start, random));
            }

            return ExitCode.Success;
        }
        catch (Exception failure) when (failure is FormatException or ArgumentException)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
        catch (InvalidOperationException failure)
        {
            io.Error.WriteLine($"halcyon grammar: {failure.Message}");
            return ExitCode.Failure;
        }
    }
}
