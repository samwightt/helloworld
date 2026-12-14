using Halcyon.Composition.Factories;
using Halcyon.Composition.Hosting;
using Halcyon.Application;
using Halcyon.Composition;
using Halcyon.Application.ExitCodes;

namespace Halcyon.Tests.Composition.Hosting;

[Collection("Console")]
public class ConsoleEntryPointTests
{
    [Fact]
    public void Run_PrintsHelloWorldToStandardOutputAndSucceeds()
    {
        var originalOut = Console.Out;
        var originalError = Console.Error;
        var output = new StringWriter { NewLine = "\n" };
        var error = new StringWriter { NewLine = "\n" };
        try
        {
            Console.SetOut(output);
            Console.SetError(error);

            var code = ConsoleEntryPoint.Run();

            Assert.Equal(ExitCode.Success, code);
            Assert.Equal("Hello, World!\n", output.ToString());
            Assert.Equal("", error.ToString());
        }
        finally
        {
            Console.SetOut(originalOut);
            Console.SetError(originalError);
        }
    }

    [Fact]
    public void Run_CanBeCalledRepeatedlyWithTheSameResult()
    {
        var originalOut = Console.Out;
        var output = new StringWriter { NewLine = "\n" };
        try
        {
            Console.SetOut(output);

            ConsoleEntryPoint.Run();
            ConsoleEntryPoint.Run();

            Assert.Equal("Hello, World!\nHello, World!\n", output.ToString());
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }

    private sealed class FixedApplication(ExitCode code) : IApplication
    {
        public ExitCode Run() => code;
    }

    private sealed class FixedFactory(ExitCode code) : IApplicationFactory
    {
        public IApplication Create() => new FixedApplication(code);
    }

    [Fact]
    public void Run_WithAHost_ReturnsThatHostsExitCodeWithoutTouchingTheConsole()
    {
        var originalOut = Console.Out;
        var output = new StringWriter();
        try
        {
            Console.SetOut(output);

            var code = ConsoleEntryPoint.Run(new ApplicationHost(new FixedFactory(new ExitCode(42))));

            Assert.Equal(new ExitCode(42), code);
            Assert.Equal("", output.ToString());
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }

    [Fact]
    public void Run_WithAHost_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => ConsoleEntryPoint.Run(null!));

    [Fact]
    public void Run_NamesTheMissingHost()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => ConsoleEntryPoint.Run(null!));

        Assert.Equal("host", failure.ParamName);
        Assert.Contains("has no application host to run", failure.Message);
    }
}
