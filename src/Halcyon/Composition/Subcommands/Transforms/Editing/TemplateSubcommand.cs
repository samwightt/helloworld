using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Tables;
using Halcyon.Domain.Templating;

namespace Halcyon.Composition.Subcommands.Transforms.Editing;

/// <summary>
/// <c>halcyon template</c>: fills <c>{name}</c> / <c>{name|case}</c> placeholders in a template from <c>--set name=value</c> pairs and,
/// as a mail merge, once for every row of a <c>--data</c> CSV file whose header row names the columns.
/// </summary>
internal sealed class TemplateSubcommand : ISubcommand
{
    private const string Set = "--set";
    private const string Data = "--data";
    private const string Separator = "--separator";

    /// <inheritdoc />
    public string Name => "template";

    /// <inheritdoc />
    public string Summary => "Fill {name} / {name|case} placeholders from --set pairs or, as a mail merge, from each row of a CSV file.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon template <template-file | -> [{Set} <name>=<value>]... [{Data} <csv-file>] [{Separator} <text>]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Data, Separator], [], [Set], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count != 1)
        {
            return SubcommandCatalog.Refuse(this, io, "Give the template file, or - to read it from standard input.");
        }

        if (!parsed.TryGetAssignments(Set, "name=value", out var fixedValues, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        string templateText;
        IReadOnlyList<IReadOnlyList<string>> rows = [];
        try
        {
            templateText = SubcommandInput.Read(io, parsed.Positionals[0]);
            if (parsed.TryGet(Data, out var dataFile))
            {
                rows = DelimitedText.Parse(SubcommandInput.Read(io, dataFile), ',');
            }
        }
        catch (Exception failure) when (SubcommandInput.IsUnreadable(failure))
        {
            io.Error.WriteLine($"halcyon template: {failure.Message}");
            return ExitCode.Failure;
        }
        catch (FormatException failure)
        {
            io.Error.WriteLine($"halcyon template: {Data}: {failure.Message}");
            return ExitCode.Failure;
        }

        MergeTemplate template;
        try
        {
            template = MergeTemplate.Parse(templateText.TrimEnd('\r', '\n'));
        }
        catch (FormatException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure.Message);
        }

        var header = rows.Count > 0 ? rows[0] : [];
        var unknown = template.Variables.FirstOrDefault(name => !fixedValues.ContainsKey(name) && !header.Contains(name));
        if (unknown is not null)
        {
            return SubcommandCatalog.Refuse(this, io, $"No value for '{unknown}': give {Set} {unknown}=<value> or a {Data} column with that name.");
        }

        if (parsed.TryGet(Data, out _) && rows.Count < 2)
        {
            io.Error.WriteLine($"halcyon template: {Data} needs a header row and at least one data row.");
            return ExitCode.Failure;
        }

        var separator = parsed.TryGet(Separator, out var text) ? text + "\n" : "";
        var records = parsed.TryGet(Data, out _) ? rows.Skip(1) : [[]];
        var first = true;
        foreach (var record in records)
        {
            var values = new Dictionary<string, string>(fixedValues, StringComparer.Ordinal);
            for (var column = 0; column < header.Count; column++)
            {
                values[header[column]] = column < record.Count ? record[column] : "";
            }

            io.Out.Write(first ? "" : separator);
            io.Out.WriteLine(template.Render(values));
            first = false;
        }

        return ExitCode.Success;
    }
}
