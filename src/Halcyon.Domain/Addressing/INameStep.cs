namespace Halcyon.Domain.Addressing;

/// <summary>One link of a <see cref="NamePipeline"/>: it takes the names so far and gives back the names the next link receives.</summary>
internal interface INameStep
{
    /// <summary>What the step is called in a problem message, such as the option that asked for it.</summary>
    string Label { get; }

    /// <summary>Whether a step that leaves nobody is a failure, as it is for filters (it is not for steps that only reshape names).</summary>
    bool MustLeaveSomeone { get; }

    /// <summary>Applies the step.</summary>
    /// <param name="names">The names so far.</param>
    /// <returns>The names after the step.</returns>
    IReadOnlyList<string> Apply(IReadOnlyList<string> names);
}
