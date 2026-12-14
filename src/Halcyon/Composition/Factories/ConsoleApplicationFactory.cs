using Halcyon.Composition.Support;
using Halcyon.Output.Terminals;
using Halcyon.Composition.Profiles;
using Halcyon.Domain;

namespace Halcyon.Composition.Factories;

/// <summary>
/// The real application as run from a terminal: the greeting goes to the standard
/// output and any failure is reported on the standard error. Owns the whole
/// decorator stack, so the entry point is one line and the full wiring is testable
/// by handing it any pair of <see cref="TextWriter"/>s.
/// </summary>
internal sealed class ConsoleApplicationFactory : DelegatingApplicationFactory
{
    /// <summary>Creates a factory over the given terminal.</summary>
    /// <param name="terminal">Receives the greeting on its output and failure reports on its error sink.</param>
    /// <exception cref="ArgumentNullException"><paramref name="terminal"/> is <see langword="null"/>.</exception>
    public ConsoleApplicationFactory(Terminal terminal)
        : base(ApplicationProfile.Production.FactoryOn(Require.NotNull(terminal)))
    {
    }

    /// <summary>Creates a factory over the given terminal that delivers a chosen greeting.</summary>
    /// <param name="terminal">Receives the greeting on its output and failure reports on its error sink.</param>
    /// <param name="greeting">The greeting to deliver.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public ConsoleApplicationFactory(Terminal terminal, Greeting greeting)
        : base(ApplicationProfile.Production.BuilderOn(Require.NotNull(terminal))
            .Delivering(Require.NotNull(greeting).ToSource())
            .AsFactory())
    {
    }

    /// <summary>
    /// Creates the factory for the real process: over the standard output and standard error,
    /// so the entry point needs no knowledge of terminals at all.
    /// </summary>
    /// <returns>A factory wired to <see cref="Console.Out"/> and <see cref="Console.Error"/>.</returns>
    public static ConsoleApplicationFactory Standard() => new(Terminal.Standard());

    /// <summary>Creates the factory for the real process, delivering a chosen greeting instead of the default.</summary>
    /// <param name="greeting">The greeting to deliver.</param>
    /// <returns>A factory wired to <see cref="Console.Out"/> and <see cref="Console.Error"/> that delivers <paramref name="greeting"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="greeting"/> is <see langword="null"/>.</exception>
    public static ConsoleApplicationFactory Standard(Greeting greeting) => new(Terminal.Standard(), greeting);
}
