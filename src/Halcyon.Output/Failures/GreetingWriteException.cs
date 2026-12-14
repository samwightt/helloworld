using Halcyon.Domain;
using Halcyon.Domain.Patterns;

namespace Halcyon.Output.Failures;

/// <summary>
/// Writing a greeting failed somewhere beneath the outermost door of the writer stack. Names the greeting
/// that was being written and the kind of failure, so the report of a failed run says what was to be said
/// as well as what went wrong.
/// </summary>
internal sealed class GreetingWriteException : OutputFailure
{
    /// <summary>Creates the exception.</summary>
    /// <param name="greeting">The greeting that was being written.</param>
    /// <param name="cause">What the writer stack threw.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public GreetingWriteException(Greeting greeting, Exception cause)
        : base(Wording(greeting), Argument.NotNull(cause))
    {
        Greeting = greeting;
    }

    /// <summary>The greeting that could not be written.</summary>
    public Greeting Greeting { get; }

    /// <inheritdoc />
    protected override string Doing => "writing a greeting";

    /// <summary>Words the failure.</summary>
    /// <param name="greeting">The greeting that was being written.</param>
    /// <returns>"Could not write the greeting "Hello World"": the cause is reported by whoever formats the failure, so it is not repeated.</returns>
    private static string Wording(Greeting greeting) =>
        $"Could not write the greeting {Argument.NotNull(greeting).Describe()}";
}
