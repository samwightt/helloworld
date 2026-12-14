using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Readability;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon readability</c>: counts words, sentences and syllables in English text and scores how hard it is to read.</summary>
internal sealed class ReadabilitySubcommand : PlainTextSubcommand
{
    /// <inheritdoc />
    public override string Name => "readability";

    /// <inheritdoc />
    public override string Summary => "Score how hard English text is to read (Flesch, Flesch-Kincaid, ARI, Coleman-Liau).";

    /// <inheritdoc />
    public override string Usage => "Usage: halcyon readability [<file> | -]";

    /// <inheritdoc />
    protected override ExitCode Execute(string text, SubcommandIo io)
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

        foreach (var line in report.Describe())
        {
            io.Out.WriteLine(line);
        }

        return ExitCode.Success;
    }
}
