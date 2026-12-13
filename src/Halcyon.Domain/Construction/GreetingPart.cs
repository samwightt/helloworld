namespace Halcyon.Domain.Construction;

/// <summary>
/// One of the parts a greeting is made of, as a value object of its own (a salutation or a
/// recipient). Replaces the bare strings the builder used to pass around for "what is missing", so
/// the names live in one place, a part can answer for its own absence, and the failure wording is
/// not assembled by whoever happens to notice.
/// </summary>
internal sealed record GreetingPart
{
    /// <summary>The greeting's opening word.</summary>
    public static GreetingPart Salutation { get; } = new("salutation");

    /// <summary>Who is greeted.</summary>
    public static GreetingPart Recipient { get; } = new("recipient");

    /// <summary>Creates a part with the given name.</summary>
    /// <param name="name">What the part is called in messages.</param>
    private GreetingPart(string name) => Name = name;

    /// <summary>What the part is called in messages, e.g. <c>salutation</c>.</summary>
    public string Name { get; }

    /// <summary>Words the failure for a greeting that cannot be built without this part.</summary>
    /// <returns>A sentence naming this part as required, e.g. <c>A greeting needs a salutation.</c></returns>
    public string Requirement() => $"A greeting needs a {Name}.";

    /// <inheritdoc />
    public override string ToString() => Name;
}
