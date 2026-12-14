using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Tokenizing;

namespace Halcyon.Composition.Subcommands.Scripting;

/// <summary>
/// <c>halcyon pipe</c>: runs several subcommands as a pipeline inside one invocation. Each stage is one quoted argument holding a subcommand and its
/// own arguments (<c>halcyon pipe "lorem --words 50 --seed 1" "stats --top 3"</c>); a stage's output is the next stage's standard input.
/// The first stage reads this command's own standard input, the last writes to its output, and the pipeline stops at the first stage that fails.
/// </summary>
internal sealed class PipeSubcommand : ISubcommand
{
    /// <inheritdoc />
    public string Name => "pipe";

    /// <inheritdoc />
    public string Summary => "Chain subcommands: halcyon pipe \"lorem --words 50\" \"stats\" feeds each stage's output to the next.";

    /// <inheritdoc />
    public string Usage => "Usage: halcyon pipe \"<subcommand> [args]\" \"<subcommand> [args]\"...";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (args.Count == 0)
        {
            return SubcommandCatalog.Refuse(this, io, "Give at least one stage, such as \"lorem --words 20\".");
        }

        var stages = new List<(ISubcommand Command, IReadOnlyList<string> Args)>();
        for (var number = 1; number <= args.Count; number++)
        {
            IReadOnlyList<string> words;
            try
            {
                words = ShellWords.Split(args[number - 1]);
            }
            catch (FormatException failure)
            {
                return SubcommandCatalog.Refuse(this, io, $"Stage {number}: {failure.Message}");
            }

            if (words.Count == 0)
            {
                return SubcommandCatalog.Refuse(this, io, $"Stage {number} is empty.");
            }

            if (words[0] == Name)
            {
                return SubcommandCatalog.Refuse(this, io, $"Stage {number}: a pipeline cannot contain 'pipe'.");
            }

            if (!SubcommandCatalog.TryFind(words[0], out var command))
            {
                return SubcommandCatalog.Refuse(this, io, $"Stage {number}: '{words[0]}' is not a subcommand.");
            }

            stages.Add((command, words.Skip(1).ToList()));
        }

        var input = io.Context.Input;
        for (var index = 0; index < stages.Count; index++)
        {
            var last = index == stages.Count - 1;
            var captured = new StringWriter { NewLine = "\n" };
            var stageIo = new SubcommandIo(last ? io.Out : captured, io.Error, io.Context.WithInput(input));
            var code = stages[index].Command.Run(stages[index].Args, stageIo);
            if (code != ExitCode.Success)
            {
                io.Error.WriteLine($"halcyon pipe: stage {index + 1} ({stages[index].Command.Name}) exited with code {code.Value}.");
                return code;
            }

            input = new StringReader(captured.ToString());
        }

        return ExitCode.Success;
    }
}
