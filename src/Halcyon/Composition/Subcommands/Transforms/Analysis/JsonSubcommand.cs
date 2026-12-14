using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Json;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary>
/// <c>halcyon json</c>: validates, formats and queries JSON from a file or standard input. <c>--path users[0].name</c> picks a value out,
/// <c>--keys</c> lists what a value holds, <c>--compact</c> writes it on one line and <c>--raw</c> writes strings without quotes.
/// </summary>
internal sealed class JsonSubcommand : ISubcommand
{
    private const string Path = "--path";
    private const string Keys = "--keys";
    private const string Compact = "--compact";
    private const string Raw = "--raw";

    /// <inheritdoc />
    public string Name => "json";

    /// <inheritdoc />
    public string Summary => "Validate, pretty-print and query JSON: --path a.b[0], --keys, --compact, --raw.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon json [<file> | -] [{Path} <path>] [{Keys}] [{Compact}] [{Raw}]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Path], [Keys, Compact, Raw], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count > 1)
        {
            return SubcommandCatalog.Refuse(this, io, $"Unexpected argument '{parsed.Positionals[1]}'.");
        }

        if (parsed.Has(Keys) && (parsed.Has(Compact) || parsed.Has(Raw)))
        {
            return SubcommandCatalog.Refuse(this, io, $"{Keys} cannot be combined with {Compact} or {Raw}.");
        }

        var source = parsed.Positionals.Count == 0 ? SubcommandInput.Standard : parsed.Positionals[0];
        if (!SubcommandInput.TryRead(Name, io, source, out var text))
        {
            return ExitCode.Failure;
        }

        try
        {
            var value = JsonQuery.Select(JsonQuery.Parse(text), parsed.TryGet(Path, out var path) ? path : "");
            if (parsed.Has(Keys))
            {
                foreach (var key in JsonQuery.Keys(value))
                {
                    io.Out.WriteLine(key);
                }
            }
            else
            {
                io.Out.WriteLine(JsonQuery.Write(value, !parsed.Has(Compact), parsed.Has(Raw)));
            }

            return ExitCode.Success;
        }
        catch (ArgumentException failure)
        {
            return SubcommandCatalog.Refuse(this, io, $"{Path}: {failure.Message.Split(" (Parameter")[0]}");
        }
        catch (Exception failure) when (failure is FormatException or KeyNotFoundException)
        {
            io.Error.WriteLine($"halcyon json: {failure.Message}");
            return ExitCode.Failure;
        }
    }
}
