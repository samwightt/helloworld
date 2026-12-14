using Halcyon.Domain.Text.Alignment;

namespace Halcyon.Tests.Domain.Text.Alignment;

public class SequenceAlignerTests
{
    [Fact]
    public void IdenticalSequencesMatchEverywhere()
    {
        var result = SequenceAligner.Align("abc", "abc", 1, -1, -1, false);

        Assert.Equal(new SequenceAlignment("abc", "|||", "abc", 3), result);
    }

    [Fact]
    public void GapsAreInsertedWhereTheyScoreBest()
    {
        var result = SequenceAligner.Align("GATTACA", "GCATGCU", 1, -1, -1, false);

        Assert.Equal(new SequenceAlignment("G-ATTACA", "| | |.|.", "GCA-TGCU", 0), result);
    }

    [Fact]
    public void MismatchesAreMarkedWithADot() =>
        Assert.Equal(new SequenceAlignment("kitten-", ".|||.| ", "sitting", 1), SequenceAligner.Align("kitten", "sitting", 1, -1, -1, false));

    [Fact]
    public void ACostlyGapIsAvoidedForAMismatch()
    {
        var result = SequenceAligner.Align("ab", "ac", 1, -1, -5, false);

        Assert.Equal(new SequenceAlignment("ab", "|.", "ac", 0), result);
    }

    [Fact]
    public void IgnoreCaseTreatsLettersAlike() =>
        Assert.Equal(3, SequenceAligner.Align("ABC", "abc", 1, -1, -1, true).Score);

    [Fact]
    public void CaseDiffersByDefault() =>
        Assert.Equal(-3, SequenceAligner.Align("ABC", "abc", 1, -1, -1, false).Score);

    [Fact]
    public void AnEmptySequenceIsAllGaps() =>
        Assert.Equal(new SequenceAlignment("---", "   ", "abc", -3), SequenceAligner.Align("", "abc", 1, -1, -1, false));

    [Fact]
    public void TheAlignmentRemovesBackToTheInputs()
    {
        var result = SequenceAligner.Align("intention", "execution", 2, -1, -2, false);

        Assert.Equal("intention", result.Top.Replace("-", ""));
        Assert.Equal("execution", result.Bottom.Replace("-", ""));
        Assert.Equal(result.Top.Length, result.Bottom.Length);
    }

    [Fact]
    public void OverlongSequencesAreRejected() =>
        Assert.Throws<ArgumentException>(() => SequenceAligner.Align(new string('a', SequenceAligner.MaximumLength + 1), "a", 1, -1, -1, false));
}
