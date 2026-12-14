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

    [Fact]
    public void Describe_ListsTheRequirementsInOrder()
    {
        var book = Rulebook<int, Verdict>.Accepting(Accepted)
            .Requiring(Specification<int>.Where("big", n => n >= 10), TooSmall)
            .Requiring(Specification<int>.Where("even", n => n % 2 == 0), Odd);

        Assert.Equal("big, then even", book.Describe());
        Assert.Equal("nothing", Rulebook<int, Verdict>.Accepting(Accepted).Describe());
    }

    [Fact]
    public void Requiring_RefusesTheAcceptingVerdictAsARefusal()
    {
        var book = Rulebook<int, Verdict>.Accepting(Accepted).Requiring(Specification<int>.Where("big", n => n >= 10), TooSmall);

        var refused = Assert.Throws<ArgumentException>(() => book.Requiring(Specification<int>.Where("even", n => n % 2 == 0), Accepted));

        Assert.Contains("\"even\" is the accepting verdict", refused.Message);
        Assert.Contains("Requires: big.", refused.Message);
    }

    [Fact]
    public void Requiring_AcceptsTheMostRequirementsAndRefusesOneMore()
    {
        var book = Rulebook<int, Verdict>.Accepting(Accepted);
        for (var i = 0; i < Rulebook<int, Verdict>.MostRequirements; i++)
        {
            book = book.Requiring(Specification<int>.Where($"r{i}", _ => true), Odd);
        }

        var refused = Assert.Throws<ArgumentException>(() => book.Requiring(Specification<int>.Where("extra", _ => true), Odd));

        Assert.Contains("at most 12 requirements; \"extra\" is one too many", refused.Message);
        Assert.Contains("Requires: r0, then r1, then r2, then r3, then r4, then r5, and 6 more.", refused.Message);
    }
}
