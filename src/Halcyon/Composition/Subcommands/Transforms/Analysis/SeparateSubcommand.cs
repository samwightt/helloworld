using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Analysis.Learning;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon separate</c>: learns a straight line that splits two labelled groups of points, by logistic regression or the perceptron, and draws it.</summary>
internal sealed class SeparateSubcommand : TextInputSubcommand<(LinearLearner Learner, int Width, int Height)>
{
    private const string Method = "--method";
    private const string Width = "--width";
    private const string Height = "--height";

    private static readonly NamedChoices<LinearLearner> Methods = new("method", ("logistic", LinearLearner.Logistic), ("perceptron", LinearLearner.Perceptron));

    /// <inheritdoc />
    public override string Name => "separate";

    /// <inheritdoc />
    public override string Summary => "Learn a straight line that separates two labelled groups of x,y points, and draw it.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon separate [<file> | -] [{Method} {Methods.Usage}] [{Width} <n>] [{Height} <n>]   (one 'x y label' line per point, two labels)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Method, Width, Height];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (LinearLearner Learner, int Width, int Height) options, out string? problem)
    {
        options = default;
        if (!Methods.TryResolve(parsed, Method, LinearLearner.Logistic, out var learner, out problem)
            || !parsed.TryGetBoundedNumber(Width, 10, 200, 60, out var width, out problem)
            || !parsed.TryGetBoundedNumber(Height, 5, 100, 20, out var height, out problem))
        {
            return false;
        }

        options = (learner, width, height);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((LinearLearner Learner, int Width, int Height) options, string text, SubcommandIo io)
    {
        try
        {
            var classifier = LinearClassifier.Learn(text, options.Learner);
            foreach (var line in classifier.Render(options.Width, options.Height))
            {
                io.Out.WriteLine(line);
            }

            io.Out.WriteLine($"o = {classifier.Labels[0]} (dotted side), x = {classifier.Labels[1]} (blank side)");
            io.Out.WriteLine($"line: {classifier.Equation()}");
            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{classifier.Accuracy * 100:0.#}% of the points are on the right side after {classifier.Rounds} pass(es)"));
            return ExitCode.Success;
        }
        catch (FormatException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure.Message);
        }
    }
}
