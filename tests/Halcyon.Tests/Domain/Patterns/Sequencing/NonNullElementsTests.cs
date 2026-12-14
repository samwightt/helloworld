using Halcyon.Domain.Patterns.Lazy;
using Halcyon.Domain.Patterns.Sequencing;
using Halcyon.Domain.Patterns;

namespace Halcyon.Tests.Domain.Patterns.Sequencing;

public class NonNullElementsTests
{
    [Fact]
    public void Copy_ReturnsANewArrayWithTheSameElements()
    {
        var items = new[] { "a", "b" };

        var copy = NonNullElements.Copy(items);

        Assert.Equal(items, copy);
        Assert.NotSame(items, copy);
    }

    [Fact]
    public void Copy_IsUnaffectedByLaterChangesToTheOriginal()
    {
        var items = new[] { "a", "b" };
        var copy = NonNullElements.Copy(items);

        items[0] = "z";

        Assert.Equal(["a", "b"], copy);
    }

    [Fact]
    public void Copy_AcceptsAnEmptyArray() =>
        Assert.Empty(NonNullElements.Copy(Array.Empty<string>()));

    [Fact]
    public void Copy_RejectsANullArrayNamingTheArgument()
    {
        string[] missing = null!;

        var failure = Assert.Throws<ArgumentNullException>(() => NonNullElements.Copy(missing));

        Assert.Equal("missing", failure.ParamName);
    }

    [Fact]
    public void Copy_RejectsNullElements()
    {
        var items = new string?[] { "a", null }!;

        var failure = Assert.Throws<ArgumentNullException>(() => NonNullElements.Copy(items));

        Assert.Equal("items", failure.ParamName);
    }

    [Fact]
    public void Append_ReturnsANewArrayWithTheItemAtTheEnd()
    {
        string[] original = ["a", "b"];

        var grown = NonNullElements.Append(original, "c");

        Assert.Equal(["a", "b", "c"], grown);
        Assert.Equal(["a", "b"], original);
        Assert.NotSame(original, grown);
    }

    [Fact]
    public void Append_ToAnEmptySequenceYieldsJustTheItem() =>
        Assert.Equal(["a"], NonNullElements.Append([], "a"));

    [Fact]
    public void Append_RejectsANullItemOrSequence()
    {
        Assert.Throws<ArgumentNullException>(() => NonNullElements.Append(["a"], (string)null!));
        Assert.Throws<ArgumentNullException>(() => NonNullElements.Append((string[])null!, "a"));
    }

    [Fact]
    public void CopyOf_CopiesAnySequenceInOrder()
    {
        IEnumerable<string> query = new[] { "a", "b", "c" }.Where(item => item != "b");

        Assert.Equal(["a", "c"], NonNullElements.CopyOf(query));
    }

    [Fact]
    public void CopyOf_RejectsANullSequence() =>
        Assert.Throws<ArgumentNullException>(() => NonNullElements.CopyOf((IEnumerable<string>)null!));

    [Fact]
    public void CopyOf_RejectsANullElement()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => NonNullElements.CopyOf(new List<string?> { "a", null }));

        Assert.Contains("null elements", failure.Message);
    }

    [Fact]
    public void CopyOf_NamesTheArgumentInTheFailure()
    {
        IEnumerable<string>? stages = null;

        var failure = Assert.Throws<ArgumentNullException>(() => NonNullElements.CopyOf(stages!));

        Assert.Equal("stages", failure.ParamName);
    }

    [Fact]
    public void Copy_NamesEveryPositionWhereAnElementIsMissing()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => NonNullElements.Copy(new string?[] { "a", null, "c", null }));

        Assert.Contains("Null at positions: 2, 4. (2 missing)", failure.Message);
    }

    [Fact]
    public void CopyOf_NamesThePositionOfASingleMissingElement()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => NonNullElements.CopyOf(new List<string?> { null, "b" }));

        Assert.Contains("Null at position: 1.", failure.Message);
    }

    [Fact]
    public void Append_NamesThePositionTheMissingItemWouldHave()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => NonNullElements.Append(new[] { "a", "b" }, (string)null!));

        Assert.Equal("item", failure.ParamName);
        Assert.Contains("Null at position: 3.", failure.Message);
    }

    [Fact]
    public void Append_NamesTheMissingCheckedArray()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => NonNullElements.Append<string>(null!, "x"));
        Assert.Equal("checkedItems", failure.ParamName);
        Assert.Contains("already checked", failure.Message);
    }

    [Fact]
    public void CopyAndCopyOf_NameTheHelperAndTheCallersArgument()
    {
        string[]? missing = null;
        IEnumerable<string?>? absent = null;

        var copy = Assert.Throws<ArgumentNullException>(() => NonNullElements.Copy(missing!));
        var copyOf = Assert.Throws<ArgumentNullException>(() => NonNullElements.CopyOf(absent!));

        Assert.Equal("missing", copy.ParamName);
        Assert.Contains("A NonNullElements needs a String[], and 'missing' was null.", copy.Message);
        Assert.Equal("absent", copyOf.ParamName);
        Assert.Contains("A NonNullElements needs an", copyOf.Message);
    }
}
