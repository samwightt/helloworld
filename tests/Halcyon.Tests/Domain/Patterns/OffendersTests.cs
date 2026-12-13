using Halcyon.Domain.Patterns;

namespace Halcyon.Tests.Domain.Patterns;

public class OffendersTests
{
    private static readonly Breach Broken = Breach.Of("Broken.");

    [Fact]
    public void Report_WithNoOffenders_ReturnsQuietly() =>
        new Offenders().Report(Broken, "Repeated");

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

        var error = Assert.Throws<InvalidOperationException>(() => offenders.Report(Broken, "Repeated", "Note."));

        Assert.Equal("Broken. Repeated: b, a. Note.", error.Message);
    }

    [Fact]
    public void Add_RejectsAMissingName() =>
        Assert.Throws<ArgumentNullException>(() => new Offenders().Add(true, null!));

    [Fact]
    public void Report_RejectsAMissingBreach() =>
        Assert.Throws<ArgumentNullException>(() => new Offenders().Report(null!, "Repeated"));
}
