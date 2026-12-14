using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Text.Lines;

using Halcyon.Domain.Patterns.Layering;
using Halcyon.Domain.Patterns.Sequencing;
namespace Halcyon.Domain.Patterns.Layering;

/// <summary>
/// What assembling a stack throws when one of its layers fails: which layer, where it sits among how many,
/// and the whole stack, with the layer's own failure kept as the inner exception. Without it a failure deep
/// in assembly reads as a bare message from nowhere in particular.
/// </summary>
internal sealed class LayerFailure : InvalidOperationException
{
    /// <summary>The longest the reason may be in the message, in visible characters.</summary>
    public const int LongestReason = 160;

    /// <summary>Creates the failure.</summary>
    /// <param name="position">The one-based position of the failing layer.</param>
    /// <param name="layers">How many layers the stack has.</param>
    /// <param name="layer">The readable name of the failing layer's type.</param>
    /// <param name="stack">The described stack.</param>
    /// <param name="built">The decorators built so far, outermost first, as <see cref="Decoration.Decorations.Describe"/> words them.</param>
    /// <param name="cause">What the layer threw.</param>
    public LayerFailure(int position, int layers, string layer, string stack, string built, Exception cause)
        : base(Word(position, layers, layer, stack, built, cause), cause)
    {
        Position = position;
        Layers = layers;
        Built = built;
    }

    /// <summary>The one-based position of the failing layer, from the innermost.</summary>
    public int Position { get; }

    /// <summary>How many layers the stack has.</summary>
    public int Layers { get; }

    /// <summary>What had been built when the layer failed, outermost first.</summary>
    public string Built { get; }

    /// <summary>Words the failure on one line.</summary>
    /// <param name="position">The one-based position of the failing layer.</param>
    /// <param name="layers">How many layers the stack has.</param>
    /// <param name="layer">The readable name of the failing layer's type.</param>
    /// <param name="stack">The described stack.</param>
    /// <param name="built">The decorators built so far, outermost first, as <see cref="Decoration.Decorations.Describe"/> words them.</param>
    /// <param name="cause">What the layer threw.</param>
    /// <returns>"Layer 2 of 5 (Name) failed: reason Built so far: X > Y. Stack: A > B."</returns>
    private static string Word(int position, int layers, string layer, string stack, string built, Exception cause)
    {
        var reason = LineText.Squeeze(cause.Message ?? string.Empty, LongestReason);
        return $"Layer {position} of {layers}{Place(position, layers)} ({layer}) failed: {(reason.Length == 0 ? cause.GetType().Name : reason)} Built so far: {built}. Stack: {stack}.";
    }

    /// <summary>Says when a layer is at an end of its stack, where a failure is most telling.</summary>
    /// <param name="position">The one-based position of the layer.</param>
    /// <param name="layers">How many layers the stack has.</param>
    /// <returns>" (innermost)" or " (outermost)" at the ends, otherwise nothing; a lone layer is neither.</returns>
    private static string Place(int position, int layers)
    {
        if (layers == 1)
        {
            return string.Empty;
        }

        return position == 1 ? " innermost" : position == layers ? " outermost" : string.Empty;
    }
}
