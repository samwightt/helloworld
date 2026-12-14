using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Text.Lines;

namespace Halcyon.Domain.Patterns.Sequencing;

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
    /// <param name="cause">What the layer threw.</param>
    public LayerFailure(int position, int layers, string layer, string stack, Exception cause)
        : base(Word(position, layers, layer, stack, cause), cause)
    {
        Position = position;
        Layers = layers;
    }

    /// <summary>The one-based position of the failing layer, from the innermost.</summary>
    public int Position { get; }

    /// <summary>How many layers the stack has.</summary>
    public int Layers { get; }

    /// <summary>Words the failure on one line.</summary>
    /// <param name="position">The one-based position of the failing layer.</param>
    /// <param name="layers">How many layers the stack has.</param>
    /// <param name="layer">The readable name of the failing layer's type.</param>
    /// <param name="stack">The described stack.</param>
    /// <param name="cause">What the layer threw.</param>
    /// <returns>"Layer 2 of 5 (Name) failed: reason Stack: A > B."</returns>
    private static string Word(int position, int layers, string layer, string stack, Exception cause)
    {
        var reason = LineText.Squeeze(cause.Message ?? string.Empty, LongestReason);
        return $"Layer {position} of {layers} ({layer}) failed: {(reason.Length == 0 ? cause.GetType().Name : reason)} Stack: {stack}.";
    }
}
