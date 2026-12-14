namespace Halcyon.Domain.Text.Framing;

/// <summary>The characters <see cref="TextFrame" /> draws a border with.</summary>
internal enum FrameStyle
{
    /// <summary>Plain ASCII: <c>+</c>, <c>-</c> and <c>|</c>.</summary>
    Ascii,

    /// <summary>Single box-drawing lines.</summary>
    Single,

    /// <summary>Double box-drawing lines.</summary>
    Double,

    /// <summary>Single lines with rounded corners.</summary>
    Round,
}
