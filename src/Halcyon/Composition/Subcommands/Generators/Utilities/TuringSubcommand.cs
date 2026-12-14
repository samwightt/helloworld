using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Composition.Subcommands.Generators.Utilities;

/// <summary><c>halcyon turing</c>: runs a Turing machine whose rule table is read from a file or standard input.</summary>
internal sealed class TuringSubcommand : TextInputSubcommand<(string Tape, int MaxSteps, string? Start, bool Trace)>
{
    private const string Tape = "--tape";
    private const string MaxSteps = "--max-steps";
    private const string Start = "--start";
    private const string Trace = "--trace";

    /// <inheritdoc />
    public override string Name => "turing";

    /// <inheritdoc />
    public override string Summary => "Run a Turing machine from a rule table such as 'q0 1 -> 0 R q0'.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon turing [<rules-file> | -] [{Tape} <symbols>] [{Start} <state>] [{MaxSteps} <n>] [{Trace}]   (rules: 'state symbol -> write move next', move L/R/S, '_' blank, stop in state '{TuringMachine.HaltState}')";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Tape, MaxSteps, Start];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Trace];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (string Tape, int MaxSteps, string? Start, bool Trace) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(MaxSteps, 0, 10_000_000, 100_000, out var steps, out problem))
        {
            return false;
        }

        parsed.TryGet(Tape, out var tape);
        parsed.TryGet(Start, out var start);
        options = (tape ?? string.Empty, steps, start, parsed.Has(Trace));
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((string Tape, int MaxSteps, string? Start, bool Trace) options, string text, SubcommandIo io)
    {
        TuringMachine machine;
        try
        {
            machine = TuringMachine.Parse(text, options.Start);
        }
        catch (FormatException failure)
        {
            io.Error.WriteLine($"halcyon turing: {failure.Message}");
            return ExitCode.Failure;
        }

        var run = machine.Run(options.Tape, options.MaxSteps, options.Trace);
        foreach (var snapshot in run.Trace)
        {
            io.Out.WriteLine($"{snapshot.Step,4}  {snapshot.State,-8} {snapshot.Tape}");
        }

        io.Out.WriteLine(run.Tape);
        var verdict = run.Outcome switch
        {
            TuringMachine.Outcome.Halted => $"halted after {run.Steps} steps",
            TuringMachine.Outcome.Stuck => $"stuck in state '{run.State}' after {run.Steps} steps (no matching rule)",
            _ => $"stopped at the limit of {run.Steps} steps in state '{run.State}'",
        };
        io.Error.WriteLine(verdict);
        return run.Outcome == TuringMachine.Outcome.Halted ? ExitCode.Success : ExitCode.Failure;
    }
}
