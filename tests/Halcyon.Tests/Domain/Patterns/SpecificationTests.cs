using Halcyon.Domain.Patterns;

namespace Halcyon.Tests.Domain.Patterns;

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
}
