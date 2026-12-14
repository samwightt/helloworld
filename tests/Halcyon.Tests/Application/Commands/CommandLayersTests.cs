using Halcyon.Application.Commands.Decorators;
using Halcyon.Application.Commands.Stacking;
using Halcyon.Application.Commands;

namespace Halcyon.Tests.Application.Commands;

public class CommandLayersTests
{
    private sealed class Command(string? result) : ICommand<string>
    {
        public string Execute() => result!;
    }

    [Fact]
    public void Checked_WrapsInTheResultCheckedCommand() =>
        Assert.IsType<ResultCheckedCommand<string>>(CommandLayers.Checked<string>().Wrap(new Command("x")));

    [Fact]
    public void Checked_CreatesAnIndependentLayerPerResultType() =>
        Assert.IsType<ResultCheckedCommand<int>>(CommandLayers.Checked<int>().Wrap(new IntCommand()));

    private sealed class IntCommand : ICommand<int>
    {
        public int Execute() => 1;
    }

    [Fact]
    public void Safe_StillChecksTheResult() =>
        Assert.Throws<InvalidOperationException>(() => CommandStack.Safe<string>(new Command(null)).Execute());
}
