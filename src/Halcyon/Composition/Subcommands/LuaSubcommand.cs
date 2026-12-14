using Halcyon.Application.ExitCodes;
using Halcyon.Scripting.Lua;

namespace Halcyon.Composition.Subcommands;

/// <summary>
/// <c>halcyon lua</c>: runs a Lua script that generates text. The script prints with <c>print</c> and calls the generators through the
/// <c>halcyon</c> table (see <see cref="LuaApi"/>); it runs in a sandbox with no file or operating-system access.
/// </summary>
internal sealed class LuaSubcommand : ISubcommand
{
    private const string Eval = "-e";

    /// <inheritdoc />
    public string Name => "lua";

    /// <inheritdoc />
    public string Summary => "Run a Lua script that generates text, with halcyon.lorem_*, halcyon.markov, halcyon.pattern, halcyon.banner, halcyon.cipher, halcyon.madlib, halcyon.wrap, halcyon.case and halcyon.greeting.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon lua ({Eval} <code> | <file> | -)";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Eval], [], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        string source;
        string chunk;
        var hasCode = parsed.TryGet(Eval, out var code);
        if (hasCode && parsed.Positionals.Count == 0)
        {
            (source, chunk) = (code, Eval);
        }
        else if (!hasCode && parsed.Positionals.Count == 1)
        {
            chunk = parsed.Positionals[0];
            try
            {
                using var reader = chunk == "-" ? null : io.Context.OpenInputFile(chunk);
                source = (reader ?? io.Context.Input).ReadToEnd();
            }
            catch (Exception failure) when (failure is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
            {
                io.Error.WriteLine($"halcyon lua: cannot read '{chunk}': {failure.Message}");
                return ExitCode.Failure;
            }
        }
        else
        {
            return SubcommandCatalog.Refuse(this, io, $"Give either {Eval} <code> or one script file (or - for standard input).");
        }

        try
        {
            LuaEngine.Run(source, chunk, LuaApi.Functions, io.Out);
            return ExitCode.Success;
        }
        catch (LuaException failure)
        {
            io.Error.WriteLine($"halcyon lua: {failure.Message}");
            return ExitCode.Failure;
        }
    }
}
