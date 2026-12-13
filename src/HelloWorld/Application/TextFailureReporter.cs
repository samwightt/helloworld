namespace HelloWorld.Application;

/// <summary>Reports failures as a single <c>error: message</c> line on a <see cref="TextWriter"/>.</summary>
internal sealed class TextFailureReporter : IFailureReporter
{
    /// <summary>Where failure lines are written (e.g. <see cref="Console.Error"/>).</summary>
    private readonly TextWriter _output;

    /// <summary>Creates a reporter that writes to the given text writer.</summary>
    /// <param name="output">The destination for failure lines.</param>
    /// <exception cref="ArgumentNullException"><paramref name="output"/> is <see langword="null"/>.</exception>
    public TextFailureReporter(TextWriter output)
    {
        ArgumentNullException.ThrowIfNull(output);
        _output = output;
    }

    /// <inheritdoc />
    public void Report(Exception failure)
    {
        ArgumentNullException.ThrowIfNull(failure);
        _output.WriteLine($"error: {failure.Message}");
    }
}
