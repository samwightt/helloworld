namespace Halcyon.Domain.Text.Painting;

/// <summary>The span of hues <see cref="TextPainter" /> sweeps across a text.</summary>
internal enum PaintScheme
{
    /// <summary>Red through yellow, green, cyan and blue to magenta.</summary>
    Rainbow,

    /// <summary>Red to yellow.</summary>
    Fire,

    /// <summary>Cyan to blue.</summary>
    Ocean,

    /// <summary>Yellow-green to green-cyan.</summary>
    Forest,
}
