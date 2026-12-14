using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation;

namespace Halcyon.Composition.Subcommands.Generators.Mathematics;

/// <summary><c>halcyon sequence</c>: lists the terms of a well-known integer sequence, such as the Fibonacci numbers, primes or a Collatz chain.</summary>
internal sealed class SequenceSubcommand : ISubcommand
{
    private const string Count = "--count";
    private const string Start = "--start";
    private const string Separator = "--separator";

    private static readonly NamedChoices<SequenceKind> Kinds = new(
        "sequence",
        ("fibonacci", SequenceKind.Fibonacci), ("lucas", SequenceKind.Lucas), ("primes", SequenceKind.Primes), ("triangular", SequenceKind.Triangular),
        ("squares", SequenceKind.Squares), ("factorial", SequenceKind.Factorial), ("catalan", SequenceKind.Catalan), ("collatz", SequenceKind.Collatz));

    /// <inheritdoc />
    public string Name => "sequence";

    /// <inheritdoc />
    public string Summary => "List the terms of an integer sequence (Fibonacci, primes, Collatz and more).";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon sequence <{Kinds.Usage}> [{Count} <n>] [{Start} <n>] [{Separator} <text>]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Count, Start, Separator], [], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count != 1)
        {
            return SubcommandCatalog.Refuse(this, io, "Name one sequence.");
        }

        if (!Kinds.TryResolveName(parsed.Positionals[0], out var kind, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        var isCollatz = kind == SequenceKind.Collatz;
        if (!parsed.TryGetBoundedNumber(Count, 1, NumberSequence.MaximumCount, 10, out var count, out problem)
            || !parsed.TryGetBoundedNumber(Start, isCollatz ? 1 : 0, isCollatz ? int.MaxValue : NumberSequence.MaximumSkip, isCollatz ? 27 : 0, out var start, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        var separator = parsed.TryGet(Separator, out var given) ? given : "\n";
        io.Out.WriteLine(string.Join(separator, NumberSequence.Terms(kind, isCollatz ? NumberSequence.MaximumCount : count, start).Take(count)));
        return ExitCode.Success;
    }
}
