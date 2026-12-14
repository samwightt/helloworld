using Halcyon.Composition.Cli;
using Halcyon.Composition.Cli.Choices;
using Halcyon.Composition.Support;
using Halcyon.Output.Terminals;
using Halcyon.Composition.Profiles;
using Halcyon.Composition.Hosting;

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

    /// <summary>Creates a factory over the given terminal that delivers a chosen greeting in a chosen layout.</summary>
    /// <param name="terminal">Receives the greeting on its output and failure reports on its error sink.</param>
    /// <param name="request">What to deliver, and how.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public ConsoleApplicationFactory(Terminal terminal, GreetingRequest request)
        : base(ApplicationProfile.Production.BuilderOn(Require.NotNull(terminal))
            .Delivering(Require.NotNull(request).Greeting.ToSource())
            .LayingOut(request.Formatter)
            .AsFactory())
    {
    }

    /// <summary>
    /// Creates the factory for the real process: over the standard output and standard error,
    /// so the entry point needs no knowledge of terminals at all.
    /// </summary>
    /// <returns>A factory wired to <see cref="Console.Out"/> and <see cref="Console.Error"/>.</returns>
    public static ConsoleApplicationFactory Standard() => new(Terminal.Standard());

    /// <summary>Creates the factory for the real process, delivering a chosen request instead of the default.</summary>
    /// <param name="request">What to deliver, and how.</param>
    /// <returns>A factory wired to <see cref="Console.Out"/> and <see cref="Console.Error"/> that delivers <paramref name="request"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    public static ConsoleApplicationFactory Standard(GreetingRequest request) => new(Terminal.Standard(), request);
}
