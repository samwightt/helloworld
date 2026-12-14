namespace Halcyon.Composition.Cli;

/// <summary>What kind of line a greeting is written as.</summary>
public enum LineFormat
{
    /// <summary>A sentence, laid out by the chosen style and punctuation.</summary>
    Text,

    /// <summary>One line of JSON describing the greeting.</summary>
    Json,

    /// <summary>Each greeting is one line of CSV: salutation, recipient, text.</summary>
    Csv,

    /// <summary>Each greeting is one XML <c>greeting</c> element.</summary>
    Xml,

    /// <summary>Each greeting is one HTML <c>li</c> element.</summary>
    Html,

    /// <summary>Each greeting is one YAML list item holding a flow mapping.</summary>
    Yaml,
}
