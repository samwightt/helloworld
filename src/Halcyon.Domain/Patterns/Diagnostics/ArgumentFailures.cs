using Halcyon.Domain.Patterns.Guarding;
namespace Halcyon.Domain.Patterns.Diagnostics;

/// <summary>
/// Words argument failures for messages that quote them. An <see cref="ArgumentException"/> appends
/// " (Parameter 'name')" to its own message; when one failure is quoted inside another the suffix is
/// repeated and the sentence ends in noise. One helper removes it, so every message that wraps an
/// argument failure quotes the reason the same way.
/// </summary>
internal static class ArgumentFailures
{
    /// <summary>Gets the reason an argument was refused, without the parameter suffix.</summary>
    /// <param name="failure">The argument failure to quote.</param>
    /// <returns>The message of <paramref name="failure"/> without the trailing " (Parameter 'name')" the framework adds.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="failure"/> is <see langword="null"/>.</exception>
    public static string Reason(ArgumentException failure)
    {
        if (failure is null)
        {
            throw Absence.Needed("Taking the reason out of an argument failure", "the failure", nameof(failure));
        }
        var suffix = $" (Parameter '{failure.ParamName}')";
        return !string.IsNullOrEmpty(failure.ParamName) && failure.Message.EndsWith(suffix, StringComparison.Ordinal)
            ? failure.Message[..^suffix.Length]
            : failure.Message;
    }
}
