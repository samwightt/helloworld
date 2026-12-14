using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Generators;
using Halcyon.Composition.Subcommands.Generators.Prose;
using Halcyon.Composition.Subcommands.Generators.Games;
using Halcyon.Composition.Subcommands.Generators.Puzzles;
using Halcyon.Composition.Subcommands.Generators.Simulations;
using Halcyon.Composition.Subcommands.Scripting;
using Halcyon.Composition.Subcommands.Transforms;
using Halcyon.Composition.Subcommands.Transforms.Layout;
using Halcyon.Composition.Subcommands.Transforms.Analysis;
using Halcyon.Composition.Subcommands.Transforms.Encoding;
using Halcyon.Composition.Subcommands.Transforms.Editing;

namespace Halcyon.Composition.Subcommands;

/// <summary>The catalogue of subcommands, and the exit code they share for arguments they do not understand.</summary>
internal static class SubcommandCatalog
{
    /// <summary>Every subcommand, in the order the help lists them: generators, then transforms, then the scripting commands (each group keeps its own registry's order).</summary>
    public static IReadOnlyList<ISubcommand> All { get; } = [.. GeneratorSubcommands.All, .. TransformSubcommands.All, .. ScriptingSubcommands.All];

    /// <summary>The exit code for arguments that were not understood, following the usual convention of 2.</summary>
    public static ExitCode UsageError { get; } = ExitCode.Of(2);

    /// <summary>Finds a subcommand by its name.</summary>
    /// <param name="name">The first command-line argument.</param>
    /// <param name="subcommand">The subcommand, when there is one by that name.</param>
    /// <returns><see langword="true"/> when there is one; names are matched exactly.</returns>
    public static bool TryFind(string? name, out ISubcommand subcommand)
    {
        subcommand = All.FirstOrDefault(candidate => candidate.Name == name)!;
        return subcommand is not null;
    }

    /// <summary>The lines the help text adds to list the subcommands.</summary>
    public static IReadOnlyList<string> HelpLines { get; } =
        ["", "Subcommands (a wrong argument prints that subcommand's usage):", .. All.Select(command => $"  {command.Name,-8} {command.Summary}")];

    /// <summary>Reports an exception raised while validating arguments (the .NET "(Parameter 'x')" suffix is dropped from its message).</summary>
    /// <param name="subcommand">The subcommand whose usage is shown.</param>
    /// <param name="io">Where the report goes.</param>
    /// <param name="failure">The exception to report.</param>
    /// <returns><see cref="UsageError"/>.</returns>
    public static ExitCode Refuse(ISubcommand subcommand, SubcommandIo io, Exception failure) =>
        Refuse(subcommand, io, Describe(failure));

    /// <summary>Gets an exception's message as a sentence for the user, without the parameter-name suffix that .NET argument exceptions append.</summary>
    /// <param name="failure">The exception to describe.</param>
    /// <returns>The message up to any <c> (Parameter ...)</c> suffix.</returns>
    public static string Describe(Exception failure) => failure.Message.Split(" (Parameter")[0];

    /// <summary>Reports a mistake in a subcommand's arguments.</summary>
    /// <param name="subcommand">The subcommand whose usage is shown.</param>
    /// <param name="io">Where the report goes.</param>
    /// <param name="problem">What was wrong, in a sentence.</param>
    /// <returns><see cref="UsageError"/>.</returns>
    public static ExitCode Refuse(ISubcommand subcommand, SubcommandIo io, string problem)
    {
        io.Error.WriteLine($"halcyon {subcommand.Name}: {problem}");
        io.Error.WriteLine(subcommand.Usage);
        return UsageError;
    }
}
