using Halcyon.Application.Commands.Decorators;
using Halcyon.Application.Commands.Stacking;
using Halcyon.Application.Commands;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Tests.Application.Commands;

public class CommandDecoratorTests
{
    private sealed class JournalCommand(List<string> journal, string result) : ICommand<string>
    {
        public string Execute()
        {
            journal.Add("executed");
            return result;
        }
    }

    private sealed class FailingCommand : ICommand<string>
    {
        public string Execute() => throw new IOException("down");
    }

    private sealed class Reviewing(ICommand<string> inner, List<string> journal) : CommandDecorator<string>(inner)
    {
        protected override string Review(string result)
        {
            journal.Add("reviewed:" + result);
            return result + "!";
        }
    }

    [Fact]
    public void Execute_ExecutesThenReviewsAndReturnsTheReviewedResult()
    {
        var journal = new List<string>();

        var result = new Reviewing(new JournalCommand(journal, "done"), journal).Execute();

        Assert.Equal("done!", result);
        Assert.Equal(["executed", "reviewed:done"], journal);
    }

    [Fact]
    public void Execute_DoesNotReviewWhenTheWrappedCommandFails()
    {
        var journal = new List<string>();

        Assert.Throws<IOException>(() => new Reviewing(new FailingCommand(), journal).Execute());
        Assert.Empty(journal);
    }

    [Fact]
    public void Constructor_RejectsANullCommand() =>
        Assert.Throws<ArgumentNullException>(() => new Reviewing(null!, []));

    [Fact]
    public void ResultCheckedCommand_IsACommandDecoratorThatPassesPresentResultsThrough()
    {
        var checkedCommand = ResultCheckedCommand<string>.Over(new JournalCommand([], "done"));

        Assert.IsAssignableFrom<CommandDecorator<string>>(checkedCommand);
        Assert.Equal("done", checkedCommand.Execute());
    }
}
