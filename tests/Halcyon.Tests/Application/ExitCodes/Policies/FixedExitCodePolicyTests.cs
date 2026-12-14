using Halcyon.Application.Commands.Decorators;
using Halcyon.Application.Commands.Stacking;
using Halcyon.Application.ExitCodes.Policies;
using Halcyon.Application.Commands;
using Halcyon.Application.ExitCodes;

namespace Halcyon.Tests.Application.ExitCodes.Policies;

public class FixedExitCodePolicyTests
{
    private sealed class ResultCommand(int result) : ICommand<int>
    {
        public int Execute() => result;
    }

    private sealed class ResultAsCodePolicy : IExitCodePolicy<int>
    {
        public ExitCode CodeFor(int result) => new(result);
    }

    [Fact]
    public void CodeFor_ReportsTheSameCodeWhateverTheResult()
    {
        var policy = new FixedExitCodePolicy<string>(new ExitCode(9));

        Assert.Equal(new ExitCode(9), policy.CodeFor("a"));
        Assert.Equal(new ExitCode(9), policy.CodeFor(""));
    }

    [Fact]
    public void Constructor_RejectsNullCode() =>
        Assert.Throws<ArgumentNullException>(() => new FixedExitCodePolicy<int>(null!));

    [Fact]
    public void CommandApplication_ReportsWhatTheGivenPolicyChoosesFromTheResult() =>
        Assert.Equal(new ExitCode(4), new CommandApplication<int>(new ResultCommand(4), new ResultAsCodePolicy()).Run());

    [Fact]
    public void CommandApplication_RejectsANullPolicy() =>
        Assert.Throws<ArgumentNullException>(() => new CommandApplication<int>(new ResultCommand(1), (IExitCodePolicy<int>)null!));

    [Fact]
    public void Constructor_SaysWhatThePolicyNeeds()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => new FixedExitCodePolicy<int>(null!));

        Assert.Contains("A fixed exit code policy needs the code it answers with.", failure.Message);
    }
}
