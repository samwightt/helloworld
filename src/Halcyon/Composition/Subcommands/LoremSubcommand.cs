using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Cli.Choices;
using Halcyon.Domain.Generation;

namespace Halcyon.Composition.Subcommands;

/// <summary>
/// <c>halcyon lorem</c>: generates placeholder text. Choose words, sentences or paragraphs, fix a seed to get the same text again,
/// wrap it to a width and rewrite its letter case.
/// </summary>
internal sealed class LoremSubcommand : ISubcommand
{
    private const string Words = "--words";
    private const string Sentences = "--sentences";
    private const string Paragraphs = "--paragraphs";
    private const string Seed = "--seed";
    private const string Wrap = "--wrap";
    private const string Case = "--case";

    private static readonly string[] ValueOptions = [Words, Sentences, Paragraphs, Seed, Wrap, Case];

    /// <inheritdoc />
    public string Name => "lorem";

    /// <inheritdoc />
    public string Summary => "Generate placeholder text (words, sentences or paragraphs), seeded, wrapped and re-cased.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon lorem [{Words} <n> | {Sentences} <n> | {Paragraphs} <n>] [{Seed} <n>] [{Wrap} <width>] [{Case} <case>]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, ValueOptions, [], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count > 0)
        {
            return SubcommandCatalog.Refuse(this, io, $"Unexpected argument '{parsed.Positionals[0]}'.");
        }

        var unitOptions = new[] { Words, Sentences, Paragraphs }.Where(option => parsed.TryGet(option, out _)).ToArray();
        if (unitOptions.Length > 1)
        {
            return SubcommandCatalog.Refuse(this, io, $"Choose one of {Words}, {Sentences} or {Paragraphs}.");
        }

        var unit = unitOptions.Length == 0 ? Paragraphs : unitOptions[0];
        if (!TryNumber(parsed, unit, 1, LoremIpsum.MostUnits, 1, out var count, out problem)
            || !TryNumber(parsed, Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem)
            || !TryNumber(parsed, Wrap, TextWrapper.LeastWidth, TextWrapper.MostWidth, 0, out var width, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        Func<string, string> recase = text => text;
        if (parsed.TryGet(Case, out var caseName) && !GreetingCases.TryFind(caseName, out recase!))
        {
            return SubcommandCatalog.Refuse(this, io, $"Unknown case '{caseName}'. Choose one of: {string.Join(", ", GreetingCases.Names)}.");
        }

        var text = unit switch
        {
            Words => LoremIpsum.Words(count, seed),
            Sentences => LoremIpsum.Sentences(count, seed),
            _ => LoremIpsum.Paragraphs(count, seed),
        };

        if (width > 0)
        {
            text = TextWrapper.Wrap(text, width);
        }

        io.Out.WriteLine(string.Join("\n\n", text.Split("\n\n").Select(recase)));
        return ExitCode.Success;
    }

    private static bool TryNumber(SubcommandArguments parsed, string option, int least, int most, int fallback, out int number, out string? problem)
    {
        number = fallback;
        if (!parsed.TryGetNumber(option, out var given, out problem))
        {
            return false;
        }

        if (given is { } value)
        {
            if (value < least || value > most)
            {
                problem = $"{option} must be between {least} and {most}.";
                return false;
            }

            number = value;
        }

        return true;
    }
}
