using Halcyon.Application.ExitCodes.Policies.Decorators;
using Halcyon.Domain.Patterns.Diagnostics;
namespace Halcyon.Application.ExitCodes.Policies.Stacking;

/// <summary>The standard layers of the exit code policy stack, one named instance per concern.</summary>
internal static class ExitCodePolicyLayers
{
    /// <summary>Creates the layer that turns a policy answering no exit code into a named failure.</summary>
    /// <typeparam name="TResult">What the command produced.</typeparam>
    /// <summary>Creates the layer that refuses to decide a code from inside a decision.</summary>
    /// <typeparam name="TResult">What the command produced.</typeparam>
    /// <returns>A layer wrapping policies in <see cref="NonReentrantExitCodePolicy{TResult}"/>.</returns>
    public static IExitCodePolicyLayer<TResult> NonReentrant<TResult>() => new NonReentrantLayer<TResult>();

    /// <summary>The layer that guards against re-entrant decisions.</summary>
    /// <typeparam name="TResult">What the command produced.</typeparam>
    private sealed class NonReentrantLayer<TResult>() : Named("NonReentrant"), IExitCodePolicyLayer<TResult>
    {
        /// <inheritdoc />
        public IExitCodePolicy<TResult> Wrap(IExitCodePolicy<TResult> inner) => NonReentrantExitCodePolicy<TResult>.Over(inner);
    }

    /// <returns>A layer wrapping policies in <see cref="CheckedExitCodePolicy{TResult}"/>.</returns>
    public static IExitCodePolicyLayer<TResult> Checked<TResult>() => new CheckedLayer<TResult>();

    /// <summary>The layer that checks the codes policies answer.</summary>
    /// <typeparam name="TResult">What the command produced.</typeparam>
    private sealed class CheckedLayer<TResult>() : Named("Checked"), IExitCodePolicyLayer<TResult>
    {
        /// <inheritdoc />
        public IExitCodePolicy<TResult> Wrap(IExitCodePolicy<TResult> inner) => CheckedExitCodePolicy<TResult>.Over(inner);
    }
}
