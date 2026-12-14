using Halcyon.Domain;
using Halcyon.Domain.Addressing;

namespace Halcyon.Output.Formatting;

/// <summary>A greeting formatter that writes particular people's lines with formatters of their own and everyone else's with a default one (a Strategy chosen per person).</summary>
internal sealed class PersonalGreetingFormatter : IGreetingFormatter
{
    /// <summary>The formatter for everyone without one of their own.</summary>
    private readonly IGreetingFormatter fallback;

    /// <summary>The formatters of particular people, found by name or pattern; the last matching entry wins.</summary>
    private readonly PersonalRules<IGreetingFormatter> own;

    /// <summary>Creates the formatter.</summary>
    /// <param name="fallback">The formatter for everyone without one of their own.</param>
    /// <param name="own">The formatters of particular people, by name or <see cref="NamePattern"/>.</param>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null"/>.</exception>
    public PersonalGreetingFormatter(IGreetingFormatter fallback, IEnumerable<KeyValuePair<string, IGreetingFormatter>> own)
    {
        this.fallback = Argument.NotNull(fallback, typeof(PersonalGreetingFormatter));
        this.own = new PersonalRules<IGreetingFormatter>(Argument.NotNull(own, typeof(PersonalGreetingFormatter)));
    }

    /// <summary>Formats the greeting with its recipient's formatter, or the default one.</summary>
    /// <param name="value">The greeting to format.</param>
    /// <returns>The line the chosen formatter writes.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    public string Format(Greeting value) =>
        (own.TryFind(Argument.NotNull(value, typeof(PersonalGreetingFormatter)).Recipient.ToString(), out var theirs) ? theirs : fallback).Format(value);
}
