namespace Halcyon.Composition.Subcommands.Scripting;

/// <summary>
/// Reads the arguments a Lua script passed to a host function, refusing the wrong kind of value with a message naming the argument.
/// </summary>
internal static class LuaArguments
{
    /// <summary>Reads a required string argument.</summary>
    /// <param name="args">The arguments the script passed.</param>
    /// <param name="index">The zero-based position.</param>
    /// <returns>The string.</returns>
    /// <exception cref="ArgumentException">The argument is missing or not a string.</exception>
    public static string Text(IReadOnlyList<object?> args, int index) =>
        args.Count > index && args[index] is string text ? text : throw new ArgumentException($"argument {index + 1} must be a string.");

    /// <summary>Reads a required whole-number argument.</summary>
    /// <param name="args">The arguments the script passed.</param>
    /// <param name="index">The zero-based position.</param>
    /// <returns>The number.</returns>
    /// <exception cref="ArgumentException">The argument is missing or not a whole number.</exception>
    public static int Count(IReadOnlyList<object?> args, int index) =>
        args.Count > index && args[index] is double number && number == Math.Floor(number) && Math.Abs(number) < int.MaxValue
            ? (int)number
            : throw new ArgumentException($"argument {index + 1} must be a whole number.");

    /// <summary>Reads an optional seed argument.</summary>
    /// <param name="args">The arguments the script passed.</param>
    /// <param name="index">The zero-based position.</param>
    /// <returns>The seed, or 0 when the script passed nothing (or nil).</returns>
    /// <exception cref="ArgumentException">The argument is given but not a whole number.</exception>
    public static int Seed(IReadOnlyList<object?> args, int index) =>
        args.Count > index && args[index] is not null ? Count(args, index) : 0;

    /// <summary>Reads an optional string argument.</summary>
    /// <param name="args">The arguments the script passed.</param>
    /// <param name="index">The zero-based position.</param>
    /// <param name="fallback">What to use when the script passed nothing (or nil).</param>
    /// <returns>The string, or <paramref name="fallback" />.</returns>
    /// <exception cref="ArgumentException">The argument is given but not a string.</exception>
    public static string TextOr(IReadOnlyList<object?> args, int index, string fallback) =>
        args.Count > index && args[index] is not null ? Text(args, index) : fallback;

    /// <summary>Reads an optional true/false argument.</summary>
    /// <param name="args">The arguments the script passed.</param>
    /// <param name="index">The zero-based position.</param>
    /// <returns><see langword="true" /> only when the script passed <c>true</c>.</returns>
    public static bool Flag(IReadOnlyList<object?> args, int index) => args.Count > index && args[index] is true;
}
