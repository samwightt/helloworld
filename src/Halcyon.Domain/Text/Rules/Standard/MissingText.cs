namespace Halcyon.Domain.Text.Rules.Standard;

/// <summary>What a rule does when it is handed no text at all.</summary>
internal enum MissingText
{
    /// <summary>Hand the missing text on, leaving a later rule (such as not-blank) to judge it.</summary>
    PassOn,

    /// <summary>Refuse it, because the rule cannot work without text to act on.</summary>
    Refuse,

    /// <summary>Let the rule decide, by overriding <see cref="ValueRule.WhenMissing"/>, so it can word its own refusal.</summary>
    Judge,
}
