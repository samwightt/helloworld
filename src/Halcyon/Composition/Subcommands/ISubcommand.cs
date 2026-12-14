using Halcyon.Application.ExitCodes;

namespace Halcyon.Composition.Subcommands;

/// <summary>
/// A named command of its own (<c>halcyon lorem ...</c>) with its own options, beside the original greeting command.
/// New capabilities arrive as subcommands, so each can grow its flags without touching the root command.
/// </summary>
internal interface ISubcommand
{
    /// <summary>The word that selects it: the first argument, as in <c>halcyon lorem</c>.</summary>
    string Name { get; }

    /// <summary>One line saying what it does, for the help text.</summary>
    string Summary { get; }

    /// <summary>The usage line, starting <c>Usage: halcyon &lt;name&gt;</c>, shown after a mistake.</summary>
    string Usage { get; }

    /// <summary>Runs it.</summary>
    /// <param name="args">The arguments after the subcommand's name.</param>
    /// <param name="io">Where it reads and writes.</param>
    /// <returns><see cref="ExitCode.Success"/>, <see cref="SubcommandCatalog.UsageError"/> for arguments it does not understand, or <see cref="ExitCode.Failure"/>.</returns>
    ExitCode Run(IReadOnlyList<string> args, SubcommandIo io);
}
