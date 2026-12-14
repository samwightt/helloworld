using Halcyon.Composition.Cli.Options;

namespace Halcyon.Tests.Composition.Cli.Options;

public class EntryListTests
{
    private static bool Digits(string entry, out int value, out string? problem)
    {
        problem = null;
        if (int.TryParse(entry, out value))
        {
            return true;
        }

        problem = $"'{entry}' is not a number.";
        return false;
    }

    [Fact]
    public void TryRead_TurnsEachTrimmedEntryIntoAValueInOrder()
    {
        Assert.True(EntryList.TryRead<int>("3, 1 ,2", "--x", "number", Digits, out var items, out var problem));
        Assert.Null(problem);
        Assert.Equal([3, 1, 2], items);
    }

    [Fact]
    public void TryRead_NamesTheOptionAndNounForAnEmptyEntry()
    {
        Assert.False(EntryList.TryRead<int>("1,", "--x", "number", Digits, out var items, out var problem));
        Assert.Empty(items);
        Assert.Equal("--x has an empty number in its list.", problem);
    }

    [Fact]
    public void TryRead_StopsAtTheFirstEntryTheReaderRefuses()
    {
        Assert.False(EntryList.TryRead<int>("1,two,three", "--x", "number", Digits, out var items, out var problem));
        Assert.Empty(items);
        Assert.Equal("'two' is not a number.", problem);
    }

    [Fact]
    public void TryRead_RejectsNulls()
    {
        Assert.Throws<ArgumentNullException>(() => EntryList.TryRead<int>(null!, "--x", "n", Digits, out _, out _));
        Assert.Throws<ArgumentNullException>(() => EntryList.TryRead<int>("1", null!, "n", Digits, out _, out _));
        Assert.Throws<ArgumentNullException>(() => EntryList.TryRead<int>("1", "--x", null!, Digits, out _, out _));
        Assert.Throws<ArgumentNullException>(() => EntryList.TryRead<int>("1", "--x", "n", null!, out _, out _));
    }
}
