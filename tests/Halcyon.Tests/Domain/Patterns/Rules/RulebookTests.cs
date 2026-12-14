using Halcyon.Domain.Patterns.Rules;

namespace Halcyon.Tests.Domain.Patterns.Rules;

public class RulebookTests
{
    private sealed class Verdict(string name)
    {
        public override string ToString() => name;
    }

    private static readonly Verdict Accepted = new("accepted");
    private static readonly Verdict TooSmall = new("too small");
    private static readonly Verdict Odd = new("odd");

    private static Rulebook<int, Verdict> Book() =>
        Rulebook<int, Verdict>.Accepting(Accepted)
            .Requiring(Specification<int>.Where(n => n >= 10), TooSmall)
            .Requiring(Specification<int>.Where(n => n % 2 == 0), Odd);

    [Fact]
    public void Judge_WithNoRequirements_AcceptsEverything() =>
        Assert.Same(Accepted, Rulebook<int, Verdict>.Accepting(Accepted).Judge(-1));

    [Fact]
    public void Judge_AcceptsACandidateThatMeetsEveryRequirement() =>
        Assert.Same(Accepted, Book().Judge(12));

    [Fact]
    public void Judge_GivesTheRefusalOfTheFirstRequirementFailed()
    {
        Assert.Same(TooSmall, Book().Judge(3));
        Assert.Same(Odd, Book().Judge(11));
    }

    [Fact]
    public void Judge_DoesNotAskLaterRequirementsOnceOneFailed()
    {
        var asked = 0;
        var book = Rulebook<int, Verdict>.Accepting(Accepted)
            .Requiring(Specification<int>.Where(_ => false), TooSmall)
            .Requiring(Specification<int>.Where(_ => { asked++; return true; }), Odd);

        Assert.Same(TooSmall, book.Judge(1));
        Assert.Equal(0, asked);
    }

    [Fact]
    public void Requiring_LeavesTheOriginalRulebookUnchanged()
    {
        var original = Rulebook<int, Verdict>.Accepting(Accepted);

        original.Requiring(Specification<int>.Where(_ => false), TooSmall);

        Assert.Same(Accepted, original.Judge(1));
    }

    [Fact]
    public void RejectsMissingArguments()
    {
        Assert.Throws<ArgumentNullException>(() => Rulebook<int, Verdict>.Accepting(null!));
        Assert.Throws<ArgumentNullException>(() => Rulebook<int, Verdict>.Accepting(Accepted).Requiring(null!, TooSmall));
        Assert.Throws<ArgumentNullException>(() => Rulebook<int, Verdict>.Accepting(Accepted).Requiring(Specification<int>.Where(_ => true), null!));
    }
}
