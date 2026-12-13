using HelloWorld.Application;

namespace HelloWorld.Tests.Application;

public class CommandApplicationTests
{
    private sealed class CountingCommand : ICommand<int>
    {
        public int Executed { get; private set; }

        public int Execute() => ++Executed;
    }

    private sealed class ThrowingCommand : ICommand<string>
    {
        public string Execute() => throw new InvalidOperationException("nope");
    }

    [Fact]
    public void Run_ExecutesTheCommandEachTimeAndReportsTheGivenCode()
    {
        var command = new CountingCommand();
        var app = new CommandApplication<int>(command, new ExitCode(6));

        Assert.Equal(new ExitCode(6), app.Run());
        Assert.Equal(new ExitCode(6), app.Run());
        Assert.Equal(2, command.Executed);
    }

    [Fact]
    public void Run_LetsCommandFailuresPropagate() =>
        Assert.Throws<InvalidOperationException>(
            new CommandApplication<string>(new ThrowingCommand(), ExitCode.Success).Run);

    [Fact]
    public void Constructor_RejectsNullArguments()
    {
        Assert.Throws<ArgumentNullException>(() => new CommandApplication<int>(null!, ExitCode.Success));
        Assert.Throws<ArgumentNullException>(() => new CommandApplication<int>(new CountingCommand(), null!));
    }
}
