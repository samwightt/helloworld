using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Patterns.Requests;

namespace Halcyon.Tests.Domain.Patterns.Requests;

public class RequestHistoryTests
{
    [Theory]
    [InlineData(1, 0, "")]
    [InlineData(2, 0, " (request 2)")]
    [InlineData(1, 1, " (request 1, after 1 earlier failure)")]
    [InlineData(9, 3, " (request 9, after 3 earlier failures)")]
    public void Say_WordsOnlyWhatIsInformative(long sequence, long failures, string expected) =>
        Assert.Equal(expected, RequestHistory.Say(sequence, failures));

    [Fact]
    public void Say_RejectsImpossibleCounts()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => RequestHistory.Say(0, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => RequestHistory.Say(1, -1));
    }

    [Fact]
    public void Say_NamesWhichNumberWasOutOfRange()
    {
        Assert.Contains("A request's sequence number must be at least 1, but was 0.", Assert.Throws<ArgumentOutOfRangeException>(() => RequestHistory.Say(0, 0)).Message);
        Assert.Contains("The count of earlier failures must not be negative, but was -2.", Assert.Throws<ArgumentOutOfRangeException>(() => RequestHistory.Say(1, -2)).Message);
    }
}
