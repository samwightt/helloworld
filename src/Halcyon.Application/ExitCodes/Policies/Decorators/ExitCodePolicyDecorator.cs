using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Patterns;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Application.ExitCodes.Policies.Decorators;

/// <summary>
/// Base for exit code policies that wrap another <see cref="IExitCodePolicy{TResult}"/> (the
/// Decorator pattern joined to a Template Method). It holds and validates the wrapped policy once,
/// as the decorator bases for applications, writers and deliverers do, and fixes the order: a
/// result is first passed through <see cref="Vet"/>, then put to the wrapped policy, and the code it
/// answers is passed through <see cref="Review"/>. A concrete decorator overrides <see cref="Vet"/>
/// to refuse results the wrapped policy should never see, <see cref="Review"/> to vet the code it
/// returns, or leaves both alone to simply stand in for the policy it wraps.
/// </summary>
/// <typeparam name="TResult">What the command produced.</typeparam>
internal abstract class ExitCodePolicyDecorator<TResult> : Decorator<IExitCodePolicy<TResult>>, IExitCodePolicy<TResult>
{
    /// <summary>Stores the wrapped policy.</summary>
    /// <param name="inner">The policy being decorated.</param>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    protected ExitCodePolicyDecorator(IExitCodePolicy<TResult> inner) : base(inner)
    {
    }

    /// <inheritdoc />
    /// <exception cref="Exception">Whatever <see cref="Vet"/>, the wrapped policy or <see cref="Review"/> throws propagates.</exception>
    public ExitCode CodeFor(TResult result) => Review(Inner.CodeFor(Vet(result)));

    /// <summary>Checks a result before the wrapped policy is asked about it.</summary>
    /// <param name="result">What the command produced.</param>
    /// <returns>The result to put to the wrapped policy; by default <paramref name="result"/> unchanged.</returns>
    protected virtual TResult Vet(TResult result) => result;

    /// <summary>Checks the code the wrapped policy answered.</summary>
    /// <param name="code">What the wrapped policy returned; <see langword="null"/> if it broke its contract.</param>
    /// <returns>The code to hand back; by default <paramref name="code"/> unchanged.</returns>
    protected virtual ExitCode Review(ExitCode? code) => code!;
}
