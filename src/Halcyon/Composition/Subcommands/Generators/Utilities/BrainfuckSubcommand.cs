using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Brainfuck;

namespace Halcyon.Composition.Subcommands.Generators.Utilities;

/// <summary>
/// <c>halcyon brainfuck</c>: runs a Brainfuck program read from a file or standard input, or with <c>--emit</c> writes a Brainfuck
/// program that prints the text it reads.
/// </summary>
internal sealed class BrainfuckSubcommand : TextInputSubcommand<(string Input, long MaxSteps, bool Emit)>
{
    private const string Input = "--input";
    private const string MaxSteps = "--max-steps";
    private const string Emit = "--emit";

    /// <inheritdoc />
    public override string Name => "brainfuck";

    /// <inheritdoc />
    public override string Summary => "Run a Brainfuck program, or write one that prints a text.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon brainfuck [<file> | -] [{Input} <text>] [{MaxSteps} <n>] [{Emit}]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Input, MaxSteps];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Emit];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (string Input, long MaxSteps, bool Emit) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(MaxSteps, 1, 100_000_000, 10_000_000, out var steps, out problem))
        {
            return false;
        }

        options = (parsed.TryGet(Input, out var input) ? input : string.Empty, steps, parsed.Has(Emit));
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((string Input, long MaxSteps, bool Emit) options, string text, SubcommandIo io)
    {
        if (options.Emit)
        {
            io.Out.WriteLine(BrainfuckEmitter.Emit(text.TrimEnd('\r', '\n')));
            return ExitCode.Success;
        }

        try
        {
            io.Out.Write(BrainfuckInterpreter.Run(text, options.Input, options.MaxSteps));
            return ExitCode.Success;
        }
        catch (Exception failure) when (failure is FormatException or InvalidOperationException)
        {
            io.Error.WriteLine($"halcyon brainfuck: {failure.Message}");
            return ExitCode.Failure;
        }
    }
}
