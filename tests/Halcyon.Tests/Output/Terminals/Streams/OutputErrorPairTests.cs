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
    public void Map_NamesTheOutputHalfWhenItsConversionYieldsNull()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => new OutputErrorPair<string>("a", "b").Map<string>(_ => null!));

        Assert.Contains("output half", failure.Message);
    }

    [Fact]
    public void Map_NamesTheErrorHalfWhenOnlyItsConversionYieldsNull()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => new OutputErrorPair<string>("a", "b").Map<string>(half => half == "b" ? null! : half));

        Assert.Contains("error half", failure.Message);
    }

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

    [Fact]
    public void Half_PicksTheSideRequested()
    {
        var pair = new OutputErrorPair<string>("out", "err");

        Assert.Equal("out", pair.Half(StreamSide.Output));
        Assert.Equal("err", pair.Half(StreamSide.Error));
    }

    [Fact]
    public void Half_RejectsASideThatIsNotDefined() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new OutputErrorPair<string>("out", "err").Half((StreamSide)7));

    [Fact]
    public void Wording_NamesEachSide()
    {
        Assert.Equal("output half", StreamSide.Output.Wording());
        Assert.Equal("error half", StreamSide.Error.Wording());
    }

    [Fact]
    public void Build_MakesEachHalfFromItsSideOutputFirst()
    {
        var order = new List<StreamSide>();

        var pair = OutputErrorPair<string>.Build(side =>
        {
            order.Add(side);
            return side == StreamSide.Output ? "o" : "e";
        });

        Assert.Equal(("o", "e"), (pair.Output, pair.Error));
        Assert.Equal([StreamSide.Output, StreamSide.Error], order);
    }

    [Fact]
    public void Build_NamesTheHalfThatWasNotMade()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => OutputErrorPair<string>.Build(side => side == StreamSide.Error ? null! : "o"));

        Assert.StartsWith("Making the error half of the pair of String produced nothing although the output half was made as String", failure.Message);
    }

    [Fact]
    public void Build_DoesNotMentionAnOutputHalfWhenTheOutputHalfIsTheOneMissing()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => OutputErrorPair<string>.Build(_ => null!));

        Assert.Contains("Making the output half of the pair of String produced nothing (", failure.Message);
        Assert.DoesNotContain("although", failure.Message);
    }

    private sealed class EmptyMaker
    {
        public string? Make(StreamSide side) => null;
    }

    [Fact]
    public void Build_NamesTheMakerThatProducedNothing()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => OutputErrorPair<string>.Build(new EmptyMaker().Make!));

        Assert.Contains("(EmptyMaker made it)", failure.Message);
    }

    [Fact]
    public void Build_RejectsAMissingMaker() =>
        Assert.Throws<ArgumentNullException>(() => OutputErrorPair<string>.Build(null!));

    [Fact]
    public void Constructor_NamesTheMissingHalfAndParameter()
    {
        var output = Assert.Throws<ArgumentNullException>(() => new OutputErrorPair<string>(null!, "err"));
        var error = Assert.Throws<ArgumentNullException>(() => new OutputErrorPair<string>("out", null!));

        Assert.Equal("output", output.ParamName);
        Assert.Contains("output half", output.Message);
        Assert.Contains("String", output.Message);
        Assert.Equal("error", error.ParamName);
        Assert.Contains("error half", error.Message);
    }

    [Fact]
    public void IsOneObject_IsTrueOnlyForTheSameInstance()
    {
        var shared = new object();

        Assert.True(new OutputErrorPair<object>(shared, shared).IsOneObject);
        Assert.False(new OutputErrorPair<object>(shared, new object()).IsOneObject);
    }

    [Fact]
    public void Describe_CollapsesASharedHalfAndSplitsDistinctOnes()
    {
        var shared = new StringWriter();

        Assert.Equal("one StringWriter for output and error", new OutputErrorPair<TextWriter>(shared, shared).Describe());
        Assert.Equal("output: StringWriter, error: StreamWriter", new OutputErrorPair<TextWriter>(new StringWriter(), new StreamWriter(Stream.Null)).Describe());
    }

    [Fact]
    public void Half_NamesTheUnknownSideValue()
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => new OutputErrorPair<string>("o", "e").Half((StreamSide)7));

        Assert.Contains("not side 7", ex.Message);
    }

    [Fact]
    public void MissingFunctions_NameThePairType()
    {
        var map = Assert.Throws<ArgumentNullException>(() => new OutputErrorPair<string>("a", "b").Map<string>(null!));
        var build = Assert.Throws<ArgumentNullException>(() => OutputErrorPair<string>.Build(null!));

        Assert.Contains("A pair of String cannot be converted without a function to convert each half.", map.Message);
        Assert.Contains("A pair of String cannot be built without a function to make each half.", build.Message);
    }
}
