using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Hosting;
using Halcyon.Composition.Subcommands;

namespace Halcyon.Tests.Composition.Subcommands;

/// <summary>Runs a subcommand against in-memory streams and a fake file system.</summary>
internal static class SubcommandTestHost
{
    /// <summary>Runs the subcommand and collects what it wrote.</summary>
    public static (ExitCode Code, string Out, string Error) Run(ISubcommand command, string[] args, string input = "", Dictionary<string, string>? files = null, Func<DateTime>? now = null, Func<string, string?>? environment = null)
    {
        var output = new StringWriter { NewLine = "\n" };
        var error = new StringWriter { NewLine = "\n" };
        var context = ProcessContext.Real
            .WithEnvironment(environment ?? (_ => null))
            .WithClock(now ?? (() => DateTime.Now))
            .WithInput(new StringReader(input))
            .WithFileReader(path => files is not null && files.TryGetValue(path, out var text) ? new StringReader(text) : throw new FileNotFoundException($"no file {path}"));
        var code = command.Run(args, new SubcommandIo(output, error, context));
        return (code, output.ToString(), error.ToString());
    }
}
