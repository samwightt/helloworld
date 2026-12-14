using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Requests;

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
    /// <param name="sequence">Which greeting offered to the writer this was, counting from 1.</param>
    /// <param name="earlierFailures">How many earlier greetings had failed to write.</param>
    /// <exception cref="ArgumentNullException"><paramref name="greeting"/> or <paramref name="cause"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="sequence"/> is below 1 or <paramref name="earlierFailures"/> is negative.</exception>
    public GreetingWriteException(Greeting greeting, Exception cause, long sequence = 1, long earlierFailures = 0)
        : base(Wording(greeting) + RequestHistory.Say(sequence, earlierFailures), Argument.NotNull(cause, typeof(GreetingWriteException)))
    {
        Greeting = greeting;
        Sequence = sequence;
        EarlierFailures = earlierFailures;
    }

    /// <summary>Which request to the writer failed, counting from 1.</summary>
    public long Sequence { get; }

    /// <summary>How many requests to the writer had already failed.</summary>
    public long EarlierFailures { get; }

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
