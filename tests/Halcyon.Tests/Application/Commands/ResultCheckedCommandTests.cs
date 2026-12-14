using Halcyon.Application.Commands.Decorators;
using Halcyon.Application.Commands.Stacking;
using Halcyon.Application.Commands;
using Halcyon.Application.ExitCodes;

namespace Halcyon.Tests.Application.Commands;

public class ResultCheckedCommandTests
{
    private sealed class ReturningCommand<T>(T result) : ICommand<T>
    {
        public T Execute() => result;
    }

    private sealed class FailingCommand : ICommand<string>
    {
        public string Execute() => throw new IOException("boom");
    }

    [Fact]
    public void Execute_ReturnsTheWrappedCommandsResult() =>
        Assert.Equal("done", ResultCheckedCommand<string>.Over(new ReturningCommand<string>("done")).Execute());

    private sealed class DroppingCommand(ICommand<string> inner) : CommandDecorator<string>(inner)
    {
        protected override string Review(string result) => null!;
    }

    [Fact]
    public void Execute_OfAChain_NamesTheChainAndBlamesTheInnermostOrTheDecoratorAboveIt()
    {
        var chain = ResultCheckedCommand<string>.Over(new DroppingCommand(new ReturningCommand<string>("done")));

        var error = Assert.Throws<InvalidOperationException>(() => chain.Execute());

        Assert.Contains("The command DroppingCommand > ReturningCommand<String> completed without producing a String result.", error.Message);
        Assert.Contains("Either ReturningCommand<String>, the innermost, produced nothing or the decorator DroppingCommand dropped the result.", error.Message);
    }

    [Fact]
    public void Execute_AcceptsValueTypeResults() =>
        Assert.Equal(0, ResultCheckedCommand<int>.Over(new ReturningCommand<int>(0)).Execute());

    [Fact]
    public void Execute_FailsClearlyWhenNoResultIsProduced()
    {
        var error = Assert.Throws<InvalidOperationException>(
            () => ResultCheckedCommand<string>.Over(new ReturningCommand<string>(null!)).Execute());

        Assert.Contains("The command ReturningCommand<String> completed without producing a String result. It produced nothing itself.", error.Message);
    }

    [Fact]
    public void Execute_NamesTheCommandThatProducedNothing()
    {
        var error = Assert.Throws<InvalidOperationException>(
            () => ResultCheckedCommand<string>.Over(new ReturningCommand<string>(null!)).Execute());

        Assert.Contains("ReturningCommand<String>", error.Message);
    }

    [Fact]
    public void Execute_LetsTheWrappedCommandsFailurePropagate() =>
        Assert.Throws<IOException>(() => ResultCheckedCommand<string>.Over(new FailingCommand()).Execute());

    [Fact]
    public void Over_RejectsANullCommand() =>
        Assert.Throws<ArgumentNullException>(() => ResultCheckedCommand<string>.Over(null!));

    [Fact]
    public void CommandApplication_FailsWhenItsCommandProducesNoResult()
    {
        var application = new CommandApplication<string>(new ReturningCommand<string>(null!), ExitCode.Success);

        Assert.Throws<InvalidOperationException>(application.Run);
    }

    [Fact]
    public void CommandApplication_StillRejectsANullCommand() =>
        Assert.Throws<ArgumentNullException>(() => new CommandApplication<string>(null!, ExitCode.Success));

    [Fact]
    public void Execute_SaysWhichRunProducedNothing()
    {
        var command = ResultCheckedCommand<string>.Over(new ReturningCommand<string>(null!));

        Assert.Throws<InvalidOperationException>(() => command.Execute());
        var second = Assert.Throws<InvalidOperationException>(() => command.Execute());

        Assert.EndsWith("(request 2, after 1 earlier failure)", second.Message);
    }

    [Fact]
    public void CommandApplication_NamesWhatItIsMissing()
    {
        var command = Assert.Throws<ArgumentNullException>(() => new CommandApplication<string>(null!, ExitCode.Success));
        var policy = Assert.Throws<ArgumentNullException>(() =>
            new CommandApplication<string>(new ReturningCommand<string>("x"), (Halcyon.Application.ExitCodes.Policies.IExitCodePolicy<string>)null!));

        Assert.Equal("command", command.ParamName);
        Assert.Contains("CommandApplication<String> has no command to run", command.Message);
        Assert.Equal("policy", policy.ParamName);
        Assert.Contains("cannot turn a String result into an exit code without a policy", policy.Message);
    }
}
