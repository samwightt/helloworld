namespace Halcyon.Application.ExitCodes.Policies;

/// <summary>The standard layers of the exit code policy stack, one named instance per concern.</summary>
internal static class ExitCodePolicyLayers
{
    /// <summary>Creates the layer that turns a policy answering no exit code into a named failure.</summary>
    /// <typeparam name="TResult">What the command produced.</typeparam>
    /// <returns>A layer wrapping policies in <see cref="CheckedExitCodePolicy{TResult}"/>.</returns>
    public static IExitCodePolicyLayer<TResult> Checked<TResult>() => new CheckedLayer<TResult>();

    /// <summary>The layer that checks the codes policies answer.</summary>
    /// <typeparam name="TResult">What the command produced.</typeparam>
    private sealed class CheckedLayer<TResult> : IExitCodePolicyLayer<TResult>
    {
        /// <inheritdoc />
        public IExitCodePolicy<TResult> Wrap(IExitCodePolicy<TResult> inner) => CheckedExitCodePolicy<TResult>.Over(inner);
    }
}
