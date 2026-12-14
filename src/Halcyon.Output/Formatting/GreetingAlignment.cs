namespace Halcyon.Output.Formatting;

/// <summary>Where a greeting's line sits within a given width.</summary>
public enum GreetingAlignment
{
    /// <summary>At the left edge, exactly as laid out.</summary>
    Left,

    /// <summary>Centred, with the extra space (if any) on the right, which is never printed.</summary>
    Center,

    /// <summary>Flush against the right edge.</summary>
    Right,
}
