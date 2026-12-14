using Halcyon.Domain.Patterns.Rules;

namespace Halcyon.Tests.Domain.Patterns.Rules;

public class SpecificationTests
{
    private static readonly Specification<string?> Present = Specification<string?>.Where(static s => s is not null);

    [Theory]
    [InlineData("x", true)]
    [InlineData(null, false)]
    public void Where_IsSatisfiedExactlyWhenTheTestHolds(string? candidate, bool expected) =>
        Assert.Equal(expected, Present.IsSatisfiedBy(candidate));

    [Fact]
    public void And_RequiresBothSpecifications()
    {
        var longEnough = Specification<string?>.Where(static s => s!.Length > 2);

        var both = Present.And(longEnough);

        Assert.True(both.IsSatisfiedBy("abc"));
        Assert.False(both.IsSatisfiedBy("ab"));
        Assert.False(both.IsSatisfiedBy(null));
    }

    [Fact]
    public void And_AsksTheSecondSpecificationOnlyWhenTheFirstHolds()
    {
        var asked = 0;
        var second = Specification<string?>.Where(_ =>
        {
            asked++;
            return true;
        });

        var both = Present.And(second);

        Assert.False(both.IsSatisfiedBy(null));
        Assert.Equal(0, asked);
        Assert.True(both.IsSatisfiedBy("x"));
        Assert.Equal(1, asked);
    }

    [Fact]
    public void And_DoesNotChangeEitherOperand()
    {
        var never = Specification<string?>.Where(static _ => false);

        _ = Present.And(never);

        Assert.True(Present.IsSatisfiedBy("x"));
    }

    [Fact]
    public void Construction_RejectsNullArguments()
    {
        Assert.Throws<ArgumentNullException>(() => Specification<string>.Where(null!));
        Assert.Throws<ArgumentNullException>(() => Present.And(null!));
    }

    [Fact]
    public void Unmet_NamesTheRequirementTheCandidateFails()
    {
        var spec = Specification<string>.Where("not empty", s => s.Length > 0);

        Assert.Equal(["not empty"], spec.Unmet(""));
        Assert.Empty(spec.Unmet("x"));
    }

    [Fact]
    public void Unmet_ListsEveryFailedRequirementInOrderEvenAfterTheFirst()
    {
        var spec = Specification<string>.Where("short", s => s.Length < 3)
            .And(Specification<string>.Where("lower", s => s == s.ToLowerInvariant()))
            .And(Specification<string>.Where("no digits", s => !s.Any(char.IsDigit)));

        Assert.Equal(["short", "lower", "no digits"], spec.Unmet("ABCD1"));
        Assert.Equal(["lower"], spec.Unmet("A"));
        Assert.Empty(spec.Unmet("a"));
    }

    [Fact]
    public void Unmet_NamesAnUnnamedSpecificationAsACondition() =>
        Assert.Equal(["condition"], Specification<int>.Where(n => n > 0).Unmet(0));

    [Fact]
    public void Where_RejectsANullNameOrTest()
    {
        Assert.Throws<ArgumentNullException>(() => Specification<int>.Where(null!, n => true));
        Assert.Throws<ArgumentNullException>(() => Specification<int>.Where("name", null!));
    }

    [Fact]
    public void AllOf_ListsTheUnmetRequirementsOfEveryMember()
    {
        var all = Specification<int>.AllOf(
        [
            Specification<int>.Where("positive", n => n > 0),
            Specification<int>.Where("even", n => n % 2 == 0),
        ]);

        Assert.Equal(["positive", "even"], all.Unmet(-3));
        Assert.Equal(["even"], all.Unmet(3));
        Assert.True(all.IsSatisfiedBy(4));
    }

    [Fact]
    public void AllOf_NoRequirementsIsSatisfiedByEveryCandidate()
    {
        var all = Specification<int>.AllOf([]);

        Assert.True(all.IsSatisfiedBy(0));
        Assert.Empty(all.Unmet(0));
    }

    [Fact]
    public void AllOf_RejectsNullRequirementsAndNullElements()
    {
        Assert.Throws<ArgumentNullException>(() => Specification<int>.AllOf(null!));
        Assert.Throws<ArgumentNullException>(() => Specification<int>.AllOf([null!]));
    }

    [Fact]
    public void Name_IsTheGivenNameOrConditionAndJoinsComposedNames()
    {
        Assert.Equal("condition", Specification<int>.Where(n => true).Name);
        Assert.Equal("a", Specification<int>.Where("a", n => true).Name);
        Assert.Equal("a and b", Specification<int>.Where("a", n => true).And(Specification<int>.Where("b", n => true)).Name);
        Assert.Equal("anything", Specification<int>.AllOf([]).Name);
    }

    [Fact]
    public void AllOf_NamesTheMissingRequirements()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => Specification<string>.AllOf(null!));
        Assert.Equal("requirements", failure.ParamName);
        Assert.Contains("combined specification", failure.Message);
    }
}
