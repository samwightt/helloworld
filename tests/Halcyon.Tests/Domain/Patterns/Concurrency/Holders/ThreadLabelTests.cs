using Halcyon.Domain.Patterns.Concurrency.Holders;
using Halcyon.Domain.Patterns.Concurrency;

namespace Halcyon.Tests.Domain.Patterns.Concurrency;

public class ThreadLabelTests
{
    [Fact]
    public void Of_NamesAnUnnamedThreadByItsId()
    {
        string? label = null;
        var thread = new Thread(() => label = ThreadLabel.Current());
        thread.Start();
        thread.Join();

        Assert.Equal($"thread {thread.ManagedThreadId}", label);
    }

    [Fact]
    public void Of_AddsTheTrimmedNameOfANamedThread()
    {
        var thread = new Thread(() => { }) { Name = "  greeter " };

        Assert.Equal($"thread {thread.ManagedThreadId} (greeter)", ThreadLabel.Of(thread));
    }

    [Fact]
    public void Of_TreatsABlankNameAsNone()
    {
        var thread = new Thread(() => { }) { Name = "   " };

        Assert.Equal($"thread {thread.ManagedThreadId}", ThreadLabel.Of(thread));
    }

    [Fact]
    public void Of_RefusesAMissingThread() =>
        Assert.Contains("without the thread", Assert.Throws<ArgumentNullException>(() => ThreadLabel.Of(null!)).Message);

    [Fact]
    public void Current_LabelsTheCallingThread() =>
        Assert.Equal(ThreadLabel.Of(Thread.CurrentThread), ThreadLabel.Current());
}
