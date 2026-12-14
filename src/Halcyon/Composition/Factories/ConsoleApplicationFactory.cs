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

    /// <summary>Creates a factory over the given terminal that greets a chosen recipient.</summary>
    /// <param name="terminal">Receives the greeting on its output and failure reports on its error sink.</param>
    /// <param name="recipient">Whom to greet.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public ConsoleApplicationFactory(Terminal terminal, Recipient recipient)
        : base(ApplicationProfile.Production.BuilderOn(Require.NotNull(terminal))
            .Delivering(Salutation.Hello.Greet(Require.NotNull(recipient)).ToSource())
            .AsFactory())
    {
    }

    /// <summary>
    /// Creates the factory for the real process: over the standard output and standard error,
    /// so the entry point needs no knowledge of terminals at all.
    /// </summary>
    /// <returns>A factory wired to <see cref="Console.Out"/> and <see cref="Console.Error"/>.</returns>
    public static ConsoleApplicationFactory Standard() => new(Terminal.Standard());

    /// <summary>Creates the factory for the real process, greeting a chosen recipient instead of the default.</summary>
    /// <param name="recipient">Whom to greet.</param>
    /// <returns>A factory wired to <see cref="Console.Out"/> and <see cref="Console.Error"/> that greets <paramref name="recipient"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="recipient"/> is <see langword="null"/>.</exception>
    public static ConsoleApplicationFactory Standard(Recipient recipient) => new(Terminal.Standard(), recipient);
}
