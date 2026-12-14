using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Prose;
using Halcyon.Domain.Text.Wrapping;

namespace Halcyon.Composition.Subcommands.Transforms.Layout;

/// <summary>
/// <c>halcyon columns</c>: sets text from a file or standard input in newspaper columns.
/// </summary>
internal sealed class ColumnsSubcommand : ISubcommand
{
    private const string Columns = "--columns";
    private const string Width = "--width";
    private const string Gap = "--gap";
    private const string Divider = "--divider";

    /// <inheritdoc />
    public string Name => "columns";

    /// <inheritdoc />
    public string Summary => "Set text from a file or standard input in newspaper columns.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon columns [<file> | -] [{Columns} <n>] [{Width} <n>] [{Gap} <n>] [{Divider} <char>]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Columns, Width, Gap, Divider], [], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count > 1)
        {
            return SubcommandCatalog.Refuse(this, io, $"Unexpected argument '{parsed.Positionals[1]}'.");
        }

        if (!parsed.TryGetBoundedNumber(Columns, ColumnLayout.LeastColumns, ColumnLayout.MostColumns, 2, out var columns, out problem)
            || !parsed.TryGetBoundedNumber(Width, TextWrapper.LeastWidth, TextWrapper.MostWidth, 30, out var width, out problem)
            || !parsed.TryGetBoundedNumber(Gap, 1, ColumnLayout.MostGap, 4, out var gap, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        char? divider = null;
        if (parsed.TryGet(Divider, out var dividerText))
        {
            if (dividerText.Length != 1)
            {
                return SubcommandCatalog.Refuse(this, io, $"{Divider} needs one character, not '{dividerText}'.");
            }

            divider = dividerText[0];
        }

        var source = parsed.Positionals.Count == 0 ? SubcommandInput.Standard : parsed.Positionals[0];
        if (!SubcommandInput.TryRead(Name, io, source, out var text))
        {
            return ExitCode.Failure;
        }

        try
        {
            io.Out.WriteLine(ColumnLayout.Render(text, columns, width, gap, divider));
            return ExitCode.Success;
        }
        catch (ArgumentException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
    }
}
