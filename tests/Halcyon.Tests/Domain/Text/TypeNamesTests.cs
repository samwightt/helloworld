using Halcyon.Domain.Text;

namespace Halcyon.Tests.Domain.Text;

public class TypeNamesTests
{
    private sealed class Plain;

    private sealed class Box<T>;

    private sealed class Pair<TFirst, TSecond>;

    [Fact]
    public void Of_NamesAPlainTypeBySimpleName() => Assert.Equal("Plain", TypeNames.Of(new Plain()));

    [Fact]
    public void Of_ShowsTheTypeArgumentOfAGenericType() => Assert.Equal("Box<String>", TypeNames.Of(new Box<string>()));

    [Fact]
    public void Of_ShowsEveryTypeArgumentInOrder() => Assert.Equal("Pair<String, Int32>", TypeNames.Of(new Pair<string, int>()));

    [Fact]
    public void Of_NamesNestedGenericArguments() => Assert.Equal("Box<Box<Plain>>", TypeNames.Of(new Box<Box<Plain>>()));

    [Fact]
    public void Of_NamesAnOpenGenericTypeWithItsParameters() => Assert.Equal("Box<T>", TypeNames.Of(typeof(Box<>)));

    [Fact]
    public void Of_NamesArraysByTheirElementType() => Assert.Equal("Box<String>[]", TypeNames.Of(new Box<string>[0]));

    [Fact]
    public void Of_NamesNullableValueTypesWithAQuestionMark() => Assert.Equal("Int32?", TypeNames.Of(typeof(int?)));

    [Fact]
    public void Of_NamesGenericArgumentsThatAreArraysOrNullable() => Assert.Equal("Pair<String[], Int32?>", TypeNames.Of(new Pair<string[], int?>()));

    [Fact]
    public void Of_RejectsMissingArguments()
    {
        Assert.Throws<ArgumentNullException>(() => TypeNames.Of((object)null!));
        Assert.Throws<ArgumentNullException>(() => TypeNames.Of((Type)null!));
    }
}
