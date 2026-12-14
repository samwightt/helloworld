using Halcyon.Application.Commands.Decorators;
using Halcyon.Application.Commands.Stacking;
using Halcyon.Application.Commands;

namespace Halcyon.Tests.Application.Commands;

public class CommandStackTests
{
    private sealed class Command(string? result) : ICommand<string>
    {
        public string Execute() => result!;
    }

    [Fact]
    public void Safe_ReturnsTheCommandsResult() =>
        Assert.Equal("done", CommandStack.Safe<string>(new Command("done")).Execute());

    [Fact]
    public void Safe_FailsWhenTheCommandProducesNoResult() =>
        Assert.Throws<InvalidOperationException>(() => CommandStack.Safe<string>(new Command(null)).Execute());

    [Fact]
    public void Safe_RejectsANullCommand() =>
        Assert.Throws<ArgumentNullException>(() => CommandStack.Safe<string>(null!));

    [Fact]
    public void Safe_PutsTheSynchronizingLayerOutermost() =>
        Assert.IsType<SynchronizedCommand<string>>(CommandStack.Safe<string>(new Command("x")));

    [Fact]
    public void Safe_LeavesACommandThatIsAlreadySafeAlone()
    {
        var safe = CommandStack.Safe<string>(new Command("x"));

        Assert.Same(safe, CommandStack.Safe(safe));
    }

    [Fact]
    public void Safe_StillReturnsTheCommandResult() =>
        Assert.Equal("x", CommandStack.Safe<string>(new Command("x")).Execute());
}
