namespace Halcyon.Composition.Cli;

/// <summary>Where the greetings go: the screen, or a file that is replaced or added to.</summary>
internal sealed record OutputTarget
{
    /// <summary>Creates a target.</summary>
    /// <param name="path">The file to write to; <see langword="null"/> for the screen.</param>
    /// <param name="append">Whether to add to the file instead of replacing it; meaningless for the screen.</param>
    private OutputTarget(string? path, bool append)
    {
        Path = path;
        Append = path is not null && append;
    }

    /// <summary>The screen (standard output), the default.</summary>
    public static OutputTarget Screen { get; } = new(null, false);

    /// <summary>The file to write to, or <see langword="null"/> for the screen.</summary>
    public string? Path { get; }

    /// <summary>Whether the file is added to instead of replaced; always <see langword="false"/> for the screen.</summary>
    public bool Append { get; }

    /// <summary>Names a file to write to.</summary>
    /// <param name="path">The file.</param>
    /// <param name="append">Whether to add to it instead of replacing it.</param>
    /// <returns>A target for the file.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="path"/> is <see langword="null"/>.</exception>
    public static OutputTarget File(string path, bool append = false) =>
        new(path ?? throw new ArgumentNullException(nameof(path), "A file target needs a path."), append);
}
