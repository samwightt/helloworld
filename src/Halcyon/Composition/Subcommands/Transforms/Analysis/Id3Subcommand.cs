using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Analysis.Learning;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon id3</c>: learns a decision tree from a table of examples, draws it, and classifies the <c>?</c> rows.</summary>
internal sealed class Id3Subcommand : TextInputSubcommand<bool>
{
    private const string Quiet = "--answers-only";

    /// <inheritdoc />
    public override string Name => "id3";

    /// <inheritdoc />
    public override string Summary => "Learn a decision tree (ID3) from a table of examples, draw it, and classify new rows.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon id3 [<file> | -] [{Quiet}]   (a header of feature names then the label, training rows, and '? value value' rows to classify)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Quiet];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out bool options, out string? problem)
    {
        options = parsed.Has(Quiet);
        problem = null;
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute(bool options, string text, SubcommandIo io)
    {
        try
        {
            var (tree, questions) = DecisionTree.Parse(text);
            if (!options)
            {
                foreach (var line in tree.Render())
                {
                    io.Out.WriteLine(line);
                }

                io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{tree.Leaves} leaves, depth {tree.Depth}, {tree.Accuracy * 100:0.#}% of the training rows labelled correctly"));
            }

            foreach (var question in questions)
            {
                io.Out.WriteLine($"{string.Join(' ', question)} -> {tree.Predict(question)}");
            }

            return ExitCode.Success;
        }
        catch (FormatException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure.Message);
        }
    }
}
