using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Cli.Choices;
using Halcyon.Domain.Tables;

namespace Halcyon.Composition.Subcommands;

/// <summary>
/// <c>halcyon table</c>: turns CSV or TSV text (a file, or standard input) into an aligned text table, plain, Markdown or boxed, with the first
/// row as a header unless told otherwise.
/// </summary>
internal sealed class TableSubcommand : ISubcommand
{
    private const string Delimiter = "--delimiter";
    private const string Style = "--style";
    private const string Align = "--align";
    private const string NoHeader = "--no-header";

    private static readonly NamedTable<TableStyle> Styles = new(("plain", TableStyle.Plain), ("markdown", TableStyle.Markdown), ("box", TableStyle.Box));
    private static readonly NamedTable<CellAlignment> Alignments = new(("left", CellAlignment.Left), ("right", CellAlignment.Right), ("center", CellAlignment.Center));

    /// <inheritdoc />
    public string Name => "table";

    /// <inheritdoc />
    public string Summary => "Turn CSV or TSV text (a file or standard input) into an aligned table: plain, markdown or box.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon table [<file> | -] [{Delimiter} <char|tab>] [{Style} <{string.Join("|", Styles.Names)}>] [{Align} <{string.Join("|", Alignments.Names)}>] [{NoHeader}]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Delimiter, Style, Align], [NoHeader], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count > 1)
        {
            return SubcommandCatalog.Refuse(this, io, $"Unexpected argument '{parsed.Positionals[1]}'.");
        }

        var delimiter = ',';
        if (parsed.TryGet(Delimiter, out var delimiterText))
        {
            if (delimiterText.Equals("tab", StringComparison.OrdinalIgnoreCase))
            {
                delimiter = '\t';
            }
            else if (delimiterText.Length == 1 && delimiterText[0] is not ('"' or '\n' or '\r'))
            {
                delimiter = delimiterText[0];
            }
            else
            {
                return SubcommandCatalog.Refuse(this, io, $"{Delimiter} needs one character (not a quote) or 'tab', not '{delimiterText}'.");
            }
        }

        var style = TableStyle.Plain;
        if (parsed.TryGet(Style, out var styleName) && !Styles.TryFind(styleName, out style))
        {
            return SubcommandCatalog.Refuse(this, io, $"Unknown style '{styleName}'. Choose one of: {string.Join(", ", Styles.Names)}.");
        }

        var alignment = CellAlignment.Left;
        if (parsed.TryGet(Align, out var alignName) && !Alignments.TryFind(alignName, out alignment))
        {
            return SubcommandCatalog.Refuse(this, io, $"Unknown alignment '{alignName}'. Choose one of: {string.Join(", ", Alignments.Names)}.");
        }

        var source = parsed.Positionals.Count == 0 ? SubcommandInput.Standard : parsed.Positionals[0];
        string text;
        try
        {
            text = SubcommandInput.Read(io, source);
        }
        catch (Exception failure) when (SubcommandInput.IsUnreadable(failure))
        {
            io.Error.WriteLine($"halcyon table: cannot read '{source}': {failure.Message}");
            return ExitCode.Failure;
        }

        try
        {
            var rows = DelimitedText.Parse(text, delimiter);
            io.Out.WriteLine(TextTable.Render(rows, style, !parsed.Has(NoHeader), alignment));
            return ExitCode.Success;
        }
        catch (FormatException failure)
        {
            io.Error.WriteLine($"halcyon table: {failure.Message}");
            return ExitCode.Failure;
        }
    }
}
