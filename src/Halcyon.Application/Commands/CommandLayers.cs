namespace Halcyon.Application.Commands;

/// <summary>The standard layers of the command stack, one named instance per concern.</summary>
internal static class CommandLayers
{
    /// <summary>Creates the layer that turns a command producing no result into a named failure.</summary>
    /// <typeparam name="TResult">What the command produces.</typeparam>
    /// <returns>A layer wrapping commands in <see cref="ResultCheckedCommand{TResult}"/>.</returns>
    public static ICommandLayer<TResult> Checked<TResult>() => new CheckedLayer<TResult>();

    /// <summary>The layer that checks the results commands produce.</summary>
    /// <typeparam name="TResult">What the command produces.</typeparam>
    private sealed class CheckedLayer<TResult> : ICommandLayer<TResult>
    {
        /// <inheritdoc />
        public ICommand<TResult> Wrap(ICommand<TResult> inner) => ResultCheckedCommand<TResult>.Over(inner);
    }
}
