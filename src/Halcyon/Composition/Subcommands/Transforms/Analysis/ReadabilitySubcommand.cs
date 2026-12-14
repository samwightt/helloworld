using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Readability;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon readability</c>: counts words, sentences and syllables in English text and scores how hard it is to read.</summary>
internal sealed class ReadabilitySubcommand : TextInputSubcommand<bool>
{
    /// <inheritdoc />
    public override string Name => "readability";

    /// <inheritdoc />
    public override string Summary => "Score how hard English text is to read (Flesch, Flesch-Kincaid, ARI, Coleman-Liau).";

    /// <inheritdoc />
    public override string Usage => "Usage: halcyon readability [<file> | -]";

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out bool options, out string? problem)
    {
        (options, problem) = (false, null);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute(bool options, string text, SubcommandIo io)
    {
        ReadabilityReport report;
        try
        {
            report = ReadabilityReport.Measure(text);
        }
        catch (ArgumentException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }

        io.Out.WriteLine($"words {report.Words}, sentences {report.Sentences}, syllables {report.Syllables}");
        io.Out.WriteLine($"reading ease {Format(report.ReadingEase)} ({report.Verdict})");
        io.Out.WriteLine($"Flesch-Kincaid grade {Format(report.GradeLevel)}");
        io.Out.WriteLine($"automated readability index {Format(report.AutomatedReadability)}");
        io.Out.WriteLine($"Coleman-Liau index {Format(report.ColemanLiau)}");
        return ExitCode.Success;
    }

    private static string Format(double value) => value.ToString("0.0", CultureInfo.InvariantCulture);
}
