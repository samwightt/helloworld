using Halcyon.Domain.Text.Rules;
namespace Halcyon.Domain.Text;

/// <summary>
/// Base for domain value objects that are a single non-blank piece of text
/// (<see cref="Recipient"/>, <see cref="Salutation"/>, ...). Owns the one
/// "not blank, trimmed" validation rule, the string rendering and value
/// equality, so subclasses only add their own vocabulary and behaviour.
/// </summary>
public abstract record NonBlankValue
{
    /// <summary>The validated, trimmed text this value object holds.</summary>
    private readonly string _value;

    /// <summary>Validates and stores the given text.</summary>
    /// <param name="value">The raw text; surrounding whitespace is trimmed.</param>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="value"/> is empty or only whitespace.</exception>
    protected NonBlankValue(string value) : this(value, TextRuleSet.Short)
    {
    }

    /// <summary>Validates and stores the given text by the rules of a kind of value whose size differs from a name's.</summary>
    /// <param name="value">The raw text.</param>
    /// <param name="rules">The rules this kind of value must satisfy.</param>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> or <paramref name="rules"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="value"/> breaks a rule.</exception>
    private protected NonBlankValue(string value, TextRuleSet rules)
    {
        if (value is null)
        {
            throw new ArgumentNullException(nameof(value), $"A {TypeNames.Of(GetType())} needs some text.");
        }

        try
        {
            _value = NonBlankText.Normalize(value, rules);
        }
        catch (ArgumentException failure) when (failure is not ArgumentNullException)
        {
            throw Rejected(GetType(), value, failure);
        }
    }

    /// <summary>Makes the failure of text a value type refuses, quoting the text and saying how long it was when it had to be cut.</summary>
    /// <param name="type">The kind of value that refused.</param>
    /// <param name="value">The refused text.</param>
    /// <param name="cause">Why the rules refused it.</param>
    /// <returns>An <see cref="ArgumentException"/> naming the type and quoting the start of the text, with <paramref name="cause"/> as its cause.</returns>
    private static ArgumentException Rejected(Type type, string value, ArgumentException cause)
    {
        var size = value.Length > QuotedLength ? $" ({value.Length} characters)" : string.Empty;
        return new ArgumentException($"A {TypeNames.Of(type)} cannot be made from \"{Lines.LineText.Safely(value, QuotedLength)}\"{size}: {Halcyon.Domain.Patterns.Diagnostics.ArgumentFailures.Reason(cause)}", cause.ParamName, cause);
    }

    /// <summary>The most visible characters of the rejected text a message quotes.</summary>
    private const int QuotedLength = 30;

    /// <summary>The validated text, trimmed and never blank.</summary>
    protected string Value => _value;

    /// <summary>Returns the held text.</summary>
    public sealed override string ToString() => Value;
}
