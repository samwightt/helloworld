using HelloWorld.Output;

namespace HelloWorld.Composition;

/// <summary>
/// What the application does when it fails, as a named choice rather than a boolean flag: either
/// <see cref="Propagate"/> the exception untouched, or <see cref="Report"/> it on the terminal's
/// error sink and end with a failure code. Each choice knows which stages it adds to a
/// <see cref="DecoratorStack"/> (a Strategy), so settings carry the choice and never branch on it.
/// </summary>
internal sealed class FailureHandling : NamedChoice
{
    /// <summary>Failures are not handled: the exception escapes the application.</summary>
    public static FailureHandling Propagate { get; } = new(stack => stack, nameof(Propagate));

    /// <summary>Failures are reported on the terminal's error sink and the application ends with failure.</summary>
    public static FailureHandling Report { get; } = new(
        (stack, terminal) => stack.Then(new FailureReportingDecorator(terminal)), nameof(Report));

    /// <summary>Adds this choice's stages to a stack.</summary>
    private readonly Func<DecoratorStack, Terminal, DecoratorStack> _extend;

    /// <summary>Creates a choice from the way it extends a stack.</summary>
    /// <param name="extend">Adds this choice's stages to a stack for a terminal.</param>
    /// <param name="name">The choice's name.</param>
    private FailureHandling(Func<DecoratorStack, Terminal, DecoratorStack> extend, string name) : base(name)
    {
        _extend = extend;
    }

    /// <summary>Creates a choice that ignores the terminal.</summary>
    /// <param name="extend">Adds this choice's stages to a stack.</param>
    /// <param name="name">The choice's name.</param>
    private FailureHandling(Func<DecoratorStack, DecoratorStack> extend, string name)
        : this((stack, _) => extend(stack), name)
    {
    }

    /// <summary>Extends a stack with the stages this choice calls for.</summary>
    /// <param name="stack">The stack to extend.</param>
    /// <param name="terminal">The terminal failure reports go to.</param>
    /// <returns>The extended stack; <paramref name="stack"/> itself is unchanged.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public DecoratorStack Extend(DecoratorStack stack, Terminal terminal)
    {
        ArgumentNullException.ThrowIfNull(stack);
        ArgumentNullException.ThrowIfNull(terminal);
        return _extend(stack, terminal);
    }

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
        ArgumentNullException.ThrowIfNull(factory);
        return StackFor(terminal).Apply(factory);
    }
}
