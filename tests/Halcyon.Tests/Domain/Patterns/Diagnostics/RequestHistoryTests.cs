using Halcyon.Domain.Patterns.Diagnostics;

namespace Halcyon.Tests.Domain.Patterns.Diagnostics;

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
}
