using Halcyon.Domain.Text;

namespace Halcyon.Tests.Domain.Text;

public class TypeNamesMakerTests
{
    private sealed class Writer
    {
        public string Write(int value) => value.ToString();

        public static string Shout(int value) => value + "!";
    }

    [Fact]
    public void OfMaker_NamesTheTypeAnInstanceMethodIsBoundTo() =>
        Assert.Equal("Writer", TypeNames.OfMaker(new Writer().Write));

    [Fact]
    public void OfMaker_NamesTheDeclaringTypeOfAStaticMethod() =>
        Assert.Equal("Writer", TypeNames.OfMaker(Writer.Shout));

    [Fact]
    public void OfMaker_LooksPastTheClassHoldingALambda()
    {
        Func<int, string> lambda = static value => value.ToString();
        Assert.Equal("TypeNamesMakerTests", TypeNames.OfMaker(lambda));
    }

    [Fact]
    public void OfMaker_LooksPastTheClassHoldingACapturedVariable()
    {
        var suffix = "?";
        Func<int, string> closure = value => value + suffix;
        Assert.Equal("TypeNamesMakerTests", TypeNames.OfMaker(closure));
    }

    [Fact]
    public void Credit_SaysWhoMadeItInParentheses() =>
        Assert.Equal(" (Writer made it)", TypeNames.Credit(new Writer().Write));

    [Fact]
    public void Credit_NamesEachDistinctMakerOfACombinedDelegate()
    {
        Func<int, string> combined = new Writer().Write;
        combined += Writer.Shout;
        combined += static value => value.ToString();
        Assert.Equal(" (Writer and a lambda in TypeNamesMakerTests made it)", TypeNames.Credit(combined));
    }

    [Fact]
    public void Credit_RefusesAMissingDelegate() =>
        Assert.Throws<ArgumentNullException>(() => TypeNames.Credit(null!));

    [Fact]
    public void OfMaker_RefusesAMissingDelegate() =>
        Assert.Throws<ArgumentNullException>(() => TypeNames.OfMaker(null!));

    private sealed class Second
    {
        public static string Run(int value) => "2";
    }

    private sealed class Third
    {
        public static string Run(int value) => "3";
    }

    private sealed class Fourth
    {
        public static string Run(int value) => "4";
    }

    [Fact]
    public void Credit_CountsMakersPastTheThird()
    {
        Func<int, string> many = Writer.Shout;
        many += Second.Run;
        many += Third.Run;
        many += Fourth.Run;
        Assert.Equal(" (Writer, Second, Third and 1 more made it)", TypeNames.Credit(many));
    }

    [Fact]
    public void Credit_CallsALambdaALambdaAndAMethodByItsType()
    {
        Func<int, string> lambda = static value => value.ToString();
        Assert.Equal(" (a lambda in TypeNamesMakerTests made it)", TypeNames.Credit(lambda));
        Assert.Equal(" (Writer made it)", TypeNames.Credit(Writer.Shout));
    }
}
