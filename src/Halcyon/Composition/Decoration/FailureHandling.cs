using Halcyon.Composition.Factories;
using Halcyon.Composition.Decoration.Decorators;
using Halcyon.Composition.Decoration.Stacking;
using Halcyon.Composition.Support;
using Halcyon.Output.Terminals;

namespace Halcyon.Composition.Decoration;

/// <summary>
/// What the application does when it fails, as a named choice rather than a boolean flag: either
/// <see cref="Propagate"/> the exception untouched, or <see cref="Report"/> it on the terminal's
/// error sink and end with a failure code. Each choice knows which stages it adds to a
/// <see cref="DecoratorStack"/> (a Strategy with one concrete class per choice), so settings carry the choice and never branch on it.
/// </summary>
internal abstract class FailureHandling : NamedChoice
{
    /// <summary>Failures are not handled: the exception escapes the application.</summary>
    public static FailureHandling Propagate { get; } = new PropagatingFailures();

    /// <summary>Failures are reported on the terminal's error sink and the application ends with failure.</summary>
    public static FailureHandling Report { get; } = new ReportingFailures();

    /// <summary>Creates a choice with the given name; private so the only choices are the nested ones.</summary>
    /// <param name="name">The choice's name.</param>
    private FailureHandling(string name) : base(name)
    {
    }

    /// <summary>Extends a stack with the stages this choice calls for.</summary>
    /// <param name="stack">The stack to extend.</param>
    /// <param name="terminal">The terminal failure reports go to.</param>
    /// <returns>The extended stack; <paramref name="stack"/> itself is unchanged.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public DecoratorStack Extend(DecoratorStack stack, Terminal terminal)
    {
        if (stack is null)
        {
            throw new ArgumentNullException(nameof(stack), $"{this} has no decorator stack to extend.");
        }

        if (terminal is null)
        {
            throw new ArgumentNullException(nameof(terminal), $"{this} needs a terminal to report failures to.");
        }

        return ExtendCore(stack, terminal);
    }

    /// <summary>Adds this choice's stages to a validated stack.</summary>
    /// <param name="stack">The stack to extend; never <see langword="null"/>.</param>
    /// <param name="terminal">The terminal failure reports go to; never <see langword="null"/>.</param>
    /// <returns>The extended stack.</returns>
    protected abstract DecoratorStack ExtendCore(DecoratorStack stack, Terminal terminal);

    /// <summary>
    /// Builds the decorator stack this choice calls for on its own, starting from nothing: the
    /// common case where failure handling is the only concern being stacked.
    /// </summary>
    /// <param name="terminal">The terminal failure reports go to.</param>
    /// <returns>A new stack holding only the stages this choice adds.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="terminal"/> is <see langword="null"/>.</exception>
    public DecoratorStack StackFor(Terminal terminal) => Extend(DecoratorStack.Empty, terminal);

    /// <summary>
    /// Wraps a factory in the stages this choice calls for, the one-step form of
    /// <see cref="StackFor"/> followed by <see cref="DecoratorStack.Apply"/>.
    /// </summary>
    /// <param name="factory">The factory whose applications should follow this choice.</param>
    /// <param name="terminal">The terminal failure reports go to.</param>
    /// <returns>The decorated factory, or <paramref name="factory"/> itself when this choice adds no stage.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public IApplicationFactory Decorate(IApplicationFactory factory, Terminal terminal)
    {
        if (factory is null)
        {
            throw new ArgumentNullException(nameof(factory), $"{this} has no application factory to decorate.");
        }

        return FactoryDecoratorStack.Safe(StackFor(terminal)).Decorate(factory);
    }

    /// <summary>The choice that adds no stages: failures are left to escape.</summary>
    private sealed class PropagatingFailures : FailureHandling
    {
        /// <summary>Creates the choice.</summary>
        public PropagatingFailures() : base(nameof(Propagate))
        {
        }

        /// <inheritdoc />
        protected override DecoratorStack ExtendCore(DecoratorStack stack, Terminal terminal) => stack;
    }

    /// <summary>The choice that adds a failure-reporting stage on the terminal.</summary>
    private sealed class ReportingFailures : FailureHandling
    {
        /// <summary>Creates the choice.</summary>
        public ReportingFailures() : base(nameof(Report))
        {
        }

        /// <inheritdoc />
        protected override DecoratorStack ExtendCore(DecoratorStack stack, Terminal terminal) =>
            stack.Then(FailureReportingDecorator.On(terminal));
    }
}
