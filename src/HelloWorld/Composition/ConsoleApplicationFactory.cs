using HelloWorld.Application;
using HelloWorld.Output;

namespace HelloWorld.Composition;

/// <summary>
/// The real application as run from a terminal: the greeting goes to the standard
/// output and any failure is reported on the standard error. Owns the whole
/// decorator stack, so the entry point is one line and the full wiring is testable
/// by handing it any pair of <see cref="TextWriter"/>s.
/// </summary>
internal sealed class ConsoleApplicationFactory : IApplicationFactory
{
    /// <summary>Creates the application from a builder configured with the production profile.</summary>
    private readonly IApplicationFactory _production;

    /// <summary>Creates a factory over the given terminal.</summary>
    /// <param name="terminal">Receives the greeting on its output and failure reports on its error sink.</param>
    /// <exception cref="ArgumentNullException"><paramref name="terminal"/> is <see langword="null"/>.</exception>
    public ConsoleApplicationFactory(Terminal terminal)
    {
        ArgumentNullException.ThrowIfNull(terminal);
        _production = new BuilderApplicationFactory(ApplicationProfile.Production.BuilderOn(terminal));
    }

    /// <summary>
    /// Creates the factory for the real process: over the standard output and standard error,
    /// so the entry point needs no knowledge of terminals at all.
    /// </summary>
    /// <returns>A factory wired to <see cref="Console.Out"/> and <see cref="Console.Error"/>.</returns>
    public static ConsoleApplicationFactory Standard() => new(Terminal.Standard());

    /// <inheritdoc />
    public IApplication Create() => _production.Create();
}
