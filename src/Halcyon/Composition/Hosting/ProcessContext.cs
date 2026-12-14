using System.Text;

namespace Halcyon.Composition.Hosting;

/// <summary>
/// Everything the process can be asked about besides its arguments, gathered into one value (a
/// Parameter Object): the environment, the input, the clock and the way files are opened. The entry
/// point reads the world only through this, so a test hands it a fake world instead of the entry
/// point growing another overload every time a feature needs something new from the outside.
/// </summary>
/// <param name="Environment">Looks up an environment variable by name, giving <see langword="null"/> when it is not set.</param>
/// <param name="Input">Where names are read from when <c>--name -</c> is given.</param>
/// <param name="Now">Gives the current local time.</param>
/// <param name="OpenInputFile">Opens a file to read, such as a config file.</param>
/// <param name="OpenOutput">Opens a file to write greetings to: given the path and whether to append, adds to what is there when appending and replaces it otherwise.</param>
internal sealed record ProcessContext(
    Func<string, string?> Environment,
    TextReader Input,
    Func<DateTime> Now,
    Func<string, bool, TextWriter> OpenOutput,
    Func<string, TextReader> OpenInputFile)
{
    /// <summary>The real world: the process's environment, standard input, the local clock and the file system.</summary>
    /// <remarks>A property that reads <see cref="Console.In"/> each time, so a test that swaps the console sees its swap.</remarks>
    public static ProcessContext Real => new(
        System.Environment.GetEnvironmentVariable,
        Console.In,
        () => DateTime.Now,
        (path, append) => new StreamWriter(path, append, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false)),
        path => new StreamReader(path));

    /// <summary>Copies the context with a different environment.</summary>
    /// <param name="environment">Looks up an environment variable by name.</param>
    /// <returns>A new context; this instance is unchanged.</returns>
    public ProcessContext WithEnvironment(Func<string, string?> environment) => this with { Environment = environment };

    /// <summary>Copies the context with a different input.</summary>
    /// <param name="input">Where names are read from.</param>
    /// <returns>A new context; this instance is unchanged.</returns>
    public ProcessContext WithInput(TextReader input) => this with { Input = input };

    /// <summary>Copies the context with a different clock.</summary>
    /// <param name="now">Gives the current local time.</param>
    /// <returns>A new context; this instance is unchanged.</returns>
    public ProcessContext WithClock(Func<DateTime> now) => this with { Now = now };

    /// <summary>Copies the context with a different way of opening output files.</summary>
    /// <param name="openOutput">Opens a file to write to, given its path and whether to append.</param>
    /// <returns>A new context; this instance is unchanged.</returns>
    public ProcessContext WithOutputOpener(Func<string, bool, TextWriter> openOutput) => this with { OpenOutput = openOutput };

    /// <summary>Copies the context with a different way of opening files to read.</summary>
    /// <param name="openInputFile">Opens a file to read, given its path.</param>
    /// <returns>A new context; this instance is unchanged.</returns>
    public ProcessContext WithFileReader(Func<string, TextReader> openInputFile) => this with { OpenInputFile = openInputFile };
}
