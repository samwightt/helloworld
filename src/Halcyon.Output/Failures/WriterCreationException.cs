using Halcyon.Domain.Patterns;
using Halcyon.Domain.Text;

namespace Halcyon.Output.Failures;

/// <summary>
/// A greeting writer factory failed to create a writer. Names the factory the caller chose and the formatter
/// it was given, so a failed set-up says which pairing broke and not only what went wrong inside.
/// </summary>
internal sealed class WriterCreationException : OutputFailure
{
    /// <summary>Creates the exception.</summary>
    /// <param name="factory">The factory the caller chose, before any layers.</param>
    /// <param name="formatter">The formatter the writer was to use.</param>
    /// <param name="cause">What the factory threw.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public WriterCreationException(object factory, object formatter, Exception cause)
        : base(Wording(factory, formatter, cause), cause)
    {
        FactoryName = TypeNames.Of(factory);
    }

    /// <summary>The readable type name of the factory that failed.</summary>
    public string FactoryName { get; }

    /// <inheritdoc />
    protected override string Doing => "creating a greeting writer";

    /// <summary>Words the failure.</summary>
    /// <param name="factory">The factory that failed.</param>
    /// <param name="formatter">The formatter it was given.</param>
    /// <param name="cause">What it threw.</param>
    /// <returns>"Could not create a greeting writer with StandardGreetingWriterFactory and ClassicFormatter (IOException): reason".</returns>
    private static string Wording(object factory, object formatter, Exception cause) =>
        $"Could not create a greeting writer with {TypeNames.Of(Argument.NotNull(factory))} and {TypeNames.Of(Argument.NotNull(formatter))} ({TypeNames.Of(Argument.NotNull(cause))}): {cause.Message}";
}
