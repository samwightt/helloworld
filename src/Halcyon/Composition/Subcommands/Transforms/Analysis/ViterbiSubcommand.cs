using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Analysis.Learning;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon viterbi</c>: reads a hidden Markov model and finds the most likely hidden states behind each observation sequence.</summary>
internal sealed class ViterbiSubcommand : TextInputSubcommand<bool>
{
    private const string Likelihood = "--likelihood";

    /// <inheritdoc />
    public override string Name => "viterbi";

    /// <inheritdoc />
    public override string Summary => "Decode a hidden Markov model: the most likely hidden states behind a sequence of observations.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon viterbi [<file> | -] [{Likelihood}]   (lines 'start S : p', 'S -> T : p', 'S emits word : p' and '? word word ...')";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Likelihood];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out bool options, out string? problem)
    {
        options = parsed.Has(Likelihood);
        problem = null;
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute(bool options, string text, SubcommandIo io)
    {
        try
        {
            var (model, sequences) = HiddenMarkovModel.Parse(text);
            if (sequences.Count == 0)
            {
                io.Out.WriteLine($"{model.States.Count} states ({string.Join(", ", model.States)}); add '? word word ...' lines to decode");
                return ExitCode.Success;
            }

            foreach (var sequence in sequences)
            {
                var decoding = model.Decode(sequence);
                io.Out.WriteLine(double.IsNegativeInfinity(decoding.LogProbability)
                    ? $"{string.Join(' ', sequence)}: impossible under this model"
                    : string.Create(CultureInfo.InvariantCulture, $"{string.Join(' ', sequence)}: {string.Join(' ', decoding.States)} (probability {Math.Exp(decoding.LogProbability):0.######}{(options ? $", likelihood {Math.Exp(decoding.LogLikelihood):0.######}" : string.Empty)})"));
            }

            return ExitCode.Success;
        }
        catch (FormatException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure.Message);
        }
    }
}
