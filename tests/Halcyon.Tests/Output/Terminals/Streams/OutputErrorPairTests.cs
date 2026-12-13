using Halcyon.Output.Terminals.Streams;
using Halcyon.Output.Terminals.Sources;
using Halcyon.Output.Sinks;
using Halcyon.Output.Terminals;
using Halcyon.Output.Sinks.Factories;

namespace Halcyon.Tests.Output.Terminals.Streams;

public class OutputErrorPairTests
{
    [Fact]
    public void Constructor_KeepsEachHalf()
    {
        var pair = new OutputErrorPair<string>("out", "err");

        Assert.Equal("out", pair.Output);
        Assert.Equal("err", pair.Error);
    }

    [Fact]
    public void Constructor_RejectsNullHalves()
    {
        Assert.Throws<ArgumentNullException>(() => new OutputErrorPair<string>(null!, "err"));
        Assert.Throws<ArgumentNullException>(() => new OutputErrorPair<string>("out", null!));
    }

    [Fact]
    public void Map_ConvertsBothHalvesOutputFirst()
    {
        var order = new List<string>();

        var mapped = new OutputErrorPair<string>("out", "err").Map(half =>
        {
            order.Add(half);
            return half.Length.ToString();
        });

        Assert.Equal(["out", "err"], order);
        Assert.Equal(new OutputErrorPair<string>("3", "3"), mapped);
    }

    [Fact]
    public void Map_StopsWhenTheOutputConversionFails()
    {
        var seen = new List<string>();

        Assert.Throws<InvalidOperationException>(() => new OutputErrorPair<string>("out", "err").Map<string>(half =>
        {
            seen.Add(half);
            throw new InvalidOperationException();
        }));

        Assert.Equal(["out"], seen);
    }

    [Fact]
    public void Map_RejectsANullConversion() =>
        Assert.Throws<ArgumentNullException>(() => new OutputErrorPair<string>("a", "b").Map<string>(null!));

    [Fact]
    public void Map_RejectsAConversionThatYieldsNull() =>
        Assert.Throws<ArgumentNullException>(() => new OutputErrorPair<string>("a", "b").Map<string>(_ => null!));

    [Fact]
    public void StreamPair_MapsItsStreamsThroughTheSamePairing()
    {
        var output = new StringWriter();
        var error = new StringWriter();

        var mapped = new StreamPair(output, error).Map(writer => writer);

        Assert.Same(output, mapped.Output);
        Assert.Same(error, mapped.Error);
    }

    [Fact]
    public void LineSinkPair_Create_FromStreamsBuildsOutputThenErrorSinks()
    {
        var output = new StringWriter { NewLine = "\n" };
        var error = new StringWriter { NewLine = "\n" };

        var sinks = LineSinkPair.Create(new StreamPair(output, error), SynchronizedLineSinkFactory.Instance);
        sinks.Output.WriteLine("o");
        sinks.Error.WriteLine("e");

        Assert.Equal("o\n", output.ToString());
        Assert.Equal("e\n", error.ToString());
    }

    [Fact]
    public void LineSinkPair_Create_RejectsNullStreams() =>
        Assert.Throws<ArgumentNullException>(() => LineSinkPair.Create((StreamPair)null!, SynchronizedLineSinkFactory.Instance));

    [Fact]
    public void Of_PairsTheHalvesInTheirRoles()
    {
        var pair = OutputErrorPair<string>.Of("out", "err");

        Assert.Equal("out", pair.Output);
        Assert.Equal("err", pair.Error);
    }

    [Fact]
    public void Of_EqualsAPairBuiltDirectly() =>
        Assert.Equal(new OutputErrorPair<string>("a", "b"), OutputErrorPair<string>.Of("a", "b"));

    [Fact]
    public void Of_RejectsNullHalves()
    {
        Assert.Throws<ArgumentNullException>(() => OutputErrorPair<string>.Of(null!, "b"));
        Assert.Throws<ArgumentNullException>(() => OutputErrorPair<string>.Of("a", null!));
    }
}
