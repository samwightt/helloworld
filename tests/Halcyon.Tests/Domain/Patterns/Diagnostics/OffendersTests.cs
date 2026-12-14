using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Diagnostics;

namespace Halcyon.Tests.Domain.Patterns.Diagnostics;

public class OffendersTests
{
    private static readonly Breach Broken = Breach.Of("Broken.");

    [Fact]
    public void Report_WithNoOffenders_ReturnsQuietly() =>
        new Offenders().Report(() => Broken, "Repeated");

    [Fact]
    public void Add_RecordsOnlyWhenTheThingOffended()
    {
        var offenders = new Offenders();

        Assert.False(offenders.Add(false, "fine"));
        Assert.True(offenders.Add(true, "bad"));

        Assert.Equal(1, offenders.Count);
    }

    [Fact]
    public void Report_NamesEveryOffenderOnceInFirstSeenOrder()
    {
        var offenders = new Offenders();
        offenders.Add(true, "b");
        offenders.Add(true, "a");
        offenders.Add(true, "b");

        var error = Assert.Throws<InvalidOperationException>(() => offenders.Report(() => Broken, "Repeated", () => "Note."));

        Assert.Equal("Broken. Repeated: b, a. Note.", error.Message);
    }

    [Fact]
    public void Add_RejectsAMissingName() =>
        Assert.Throws<ArgumentNullException>(() => new Offenders().Add(true, null!));

    [Fact]
    public void Report_RejectsAMissingBreach() =>
        Assert.Throws<ArgumentNullException>(() => new Offenders().Report(null!, "Repeated"));

    [Fact]
    public void AddEach_RecordsEveryItemByItsName_AndCountsWhatItWasGiven()
    {
        var offenders = new Offenders();

        var given = offenders.AddEach([1, 2, 2], n => $"n{n}");

        Assert.Equal(3, given);
        Assert.Equal(2, offenders.Count);
    }

    [Fact]
    public void AddEach_RejectsMissingArguments()
    {
        var offenders = new Offenders();

        Assert.Throws<ArgumentNullException>(() => offenders.AddEach<int>(null!, n => "x"));
        Assert.Throws<ArgumentNullException>(() => offenders.AddEach([1], null!));
    }

    [Fact]
    public void Names_ListsTheRecordedOffendersInFirstSeenOrder()
    {
        var offenders = new Offenders();
        offenders.Add(true, "b");
        offenders.Add(false, "skipped");
        offenders.Add(true, "a");

        Assert.Equal(["b", "a"], offenders.Names);
    }

    [Fact]
    public void Report_WithNoOffenders_NeverBuildsTheBreachOrTheNote()
    {
        var built = 0;

        new Offenders().Report(() => { built++; return Broken; }, "Repeated", () => { built++; return "Note."; });

        Assert.Equal(0, built);
    }

    [Fact]
    public void Report_WithOffenders_BuildsEachOnceAndAppendsTheNote()
    {
        var offenders = new Offenders();
        offenders.AddEach(["a", "b"], static name => name);
        var built = 0;

        var error = Assert.Throws<InvalidOperationException>(() =>
            offenders.Report(() => { built++; return Broken; }, "Repeated", () => { built++; return "Note."; }));

        Assert.Equal(2, built);
        Assert.Contains("Repeated: a, b.", error.Message);
        Assert.EndsWith("Note.", error.Message);
    }

    [Fact]
    public void NullArguments_SayWhatTheyWereFor()
    {
        var offenders = new Offenders();
        var name = Assert.Throws<ArgumentNullException>(() => offenders.Add(true, null!));
        var items = Assert.Throws<ArgumentNullException>(() => offenders.AddEach<int>(null!, n => "x"));
        var naming = Assert.Throws<ArgumentNullException>(() => offenders.AddEach([1], null!));
        var report = Assert.Throws<ArgumentNullException>(() => offenders.Report(null!, "Repeated"));

        Assert.Contains("without the name to list it under", name.Message);
        Assert.Contains("no items to record offenders from", items.Message);
        Assert.Contains("without a naming function", naming.Message);
        Assert.Contains("needs a way to make the breach", report.Message);
    }
}
