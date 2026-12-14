using Halcyon.Domain.Text;
using Halcyon.Domain.Patterns;
using Halcyon.Output.Formatting;
using Halcyon.Output.Sinks;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Output.Writers.Factories;

/// <summary>
/// Base for decorators of an <see cref="IGreetingWriterFactory"/> that vet the writer it creates
/// (a Template Method, like <see cref="LineSinkFactoryDecorator"/> on the sink side). It owns the
/// shared "reject missing arguments, create, then review the result" so a subclass only says what
/// a created writer must satisfy.
/// </summary>
internal abstract class GreetingWriterFactoryDecorator : Decorator<IGreetingWriterFactory>, IGreetingWriterFactory
{
    /// <summary>Creates the decorator.</summary>
    /// <param name="inner">The factory to decorate.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    protected GreetingWriterFactoryDecorator(IGreetingWriterFactory inner) : base(inner)
    {
    }

    /// <inheritdoc />
    /// <exception cref="Exception">Whatever the wrapped factory or the review throws propagates.</exception>
    public IGreetingWriter Create(ILineSink output, IGreetingFormatter formatter)
    {
        if (output is null)
        {
            throw new ArgumentNullException(nameof(output), $"{TypeNames.Of(this)} cannot create a writer without a sink to write to.");
        }

        if (formatter is null)
        {
            throw new ArgumentNullException(nameof(formatter), $"{TypeNames.Of(this)} cannot create a writer without a formatter.");
        }

        return Review(Inner.Create(output, formatter));
    }

    /// <summary>Vets the writer the wrapped factory created.</summary>
    /// <param name="writer">What the factory returned; <see langword="null"/> if it broke its contract.</param>
    /// <returns>The writer to hand out, normally <paramref name="writer"/>.</returns>
    protected abstract IGreetingWriter Review(IGreetingWriter? writer);
}
