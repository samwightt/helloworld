using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Analysis;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon entropy</c>: measures the Shannon entropy of a file or standard input, with and without knowing the preceding symbols.</summary>
internal sealed class EntropySubcommand : TextInputSubcommand<(EntropyUnit Unit, int Order)>
{
    private const string By = "--by";
    private const string Order = "--order";

    private static readonly NamedChoices<EntropyUnit> Units = new("unit", ("characters", EntropyUnit.Characters), ("letters", EntropyUnit.Letters), ("words", EntropyUnit.Words));

    /// <inheritdoc />
    public override string Name => "entropy";

    /// <inheritdoc />
    public override string Summary => "Measure a text's Shannon entropy in bits per symbol, given 0 to 4 preceding symbols.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon entropy [<file> | -] [{By} {Units.Usage}] [{Order} <0-{TextEntropy.MostOrder}>]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [By, Order];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (EntropyUnit Unit, int Order) options, out string? problem)
    {
        options = default;
        if (!Units.TryResolve(parsed, By, EntropyUnit.Characters, out var unit, out problem)
            || !parsed.TryGetBoundedNumber(Order, 0, TextEntropy.MostOrder, 2, out var order, out problem))
        {
            return false;
        }

        options = (unit, order);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((EntropyUnit Unit, int Order) options, string text, SubcommandIo io)
    {
        try
        {
            foreach (var line in TextEntropy.Of(text, options.Unit).Report(options.Order))
            {
                io.Out.WriteLine(line);
            }

            return ExitCode.Success;
        }
        catch (ArgumentException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure.Message.Split(" (Parameter")[0]);
        }
    }
}
