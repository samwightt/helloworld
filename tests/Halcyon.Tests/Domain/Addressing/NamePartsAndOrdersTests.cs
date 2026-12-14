using Halcyon.Domain.Addressing;

namespace Halcyon.Tests.Domain.Addressing;

public class NamePartsAndOrdersTests
{
    [Theory]
    [InlineData("Ada Lovelace", "Ada", "Lovelace", "Lovelace", "A.L.")]
    [InlineData("Ada", "Ada", "Ada", "Ada", "A.")]
    [InlineData(" Ada", " Ada", "Ada", "Ada", "A.")]
    [InlineData("Ada ", "Ada", "Ada ", "", "A.")]
    [InlineData("Mary-Jane Watson", "Mary-Jane", "Watson", "Watson", "M.J.W.")]
    [InlineData("42", "42", "42", "42", "42")]
    public void Parts_ReduceANameAsDocumented(string name, string first, string last, string surname, string initials)
    {
        Assert.Equal(first, NameParts.First(name));
        Assert.Equal(last, NameParts.Last(name));
        Assert.Equal(surname, NameParts.Surname(name));
        Assert.Equal(initials, NameParts.Initials(name));
    }

    private static readonly string[] Typed = ["Dionne", "Al", "cyd", "Bo"];

    [Fact]
    public void Orders_PutNamesInOrder()
    {
        Assert.Equal(Typed, NameOrders.Given(Typed));
        Assert.Equal(["Al", "Bo", "cyd", "Dionne"], NameOrders.Ascending(Typed));
        Assert.Equal(["Dionne", "cyd", "Bo", "Al"], NameOrders.Descending(Typed));
        Assert.Equal(["Bo", "cyd", "Al", "Dionne"], NameOrders.Reversed(Typed));
        Assert.Equal(["Al", "Bo", "cyd", "Dionne"], NameOrders.Shortest(Typed));
        Assert.Equal(["Dionne", "cyd", "Al", "Bo"], NameOrders.Longest(Typed));
    }

    [Fact]
    public void BySurname_SortsByTheLastWordKeepingTiesInOrder() =>
        Assert.Equal(["Grace Hopper", "Bo Lovelace", "Ada Lovelace", "Zed"], NameOrders.BySurname(["Bo Lovelace", "Zed", "Ada Lovelace", "Grace Hopper"]));

    [Fact]
    public void Shuffled_IsRepeatableAndDoesNotChangeTheInput()
    {
        var names = new[] { "a", "b", "c", "d", "e", "f" };

        Assert.Equal(NameOrders.Shuffled(names, 3), NameOrders.Shuffled(names, 3));
        Assert.Equal(["a", "b", "c", "d", "e", "f"], names);
    }

    [Fact]
    public void Orders_RejectNull() =>
        Assert.Throws<ArgumentNullException>(() => NameOrders.Ascending(null!));
}
