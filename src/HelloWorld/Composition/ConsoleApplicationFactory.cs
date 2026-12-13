using HelloWorld.Application;
using HelloWorld.Domain;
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
    /// <summary>The factory that does the work, already wrapped in failure handling.</summary>
    private readonly IApplicationFactory _wired;

    /// <summary>Creates a factory over the given terminal.</summary>
    /// <param name="terminal">Receives the greeting on its output and failure reports on its error sink.</param>
    /// <exception cref="ArgumentNullException"><paramref name="terminal"/> is <see langword="null"/>.</exception>
    public ConsoleApplicationFactory(Terminal terminal)
    {
        ArgumentNullException.ThrowIfNull(terminal);
        _wired = new FailureHandlingApplicationFactory(
            new GreetingApplicationFactory(Greeting.HelloWorld, terminal.GreetingWriter()),
            ReportingFailurePolicy.To(terminal.Error));
    }

    /// <inheritdoc />
    public IApplication Create() => _wired.Create();
}
