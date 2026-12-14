using Halcyon.Composition.Hosting;
using Halcyon.Composition.Hosting.Expansion;

namespace Halcyon.Tests.Composition.Hosting.Expansion;

public class ExpansionPipelineTests
{
    private static ProcessContext Context(Func<string, TextReader>? files = null, TextReader? input = null, Func<DateTime>? now = null) =>
        ProcessContext.Real
            .WithEnvironment(_ => null)
            .WithInput(input ?? TextReader.Null)
            .WithClock(now ?? (() => new DateTime(2026, 12, 14, 9, 5, 0)))
            .WithFileReader(files ?? (_ => throw new FileNotFoundException("no file")));

    private static DelegateExpander Append(string word) =>
        new((args, _) => ExpansionResult.Of(args.Append(word).ToArray()));

    [Fact]
    public void Run_AppliesTheStepsInOrder_EachSeeingTheLastOnesOutput()
    {
        var pipeline = new ExpansionPipeline([Append("a"), Append("b"), new DelegateExpander((args, _) => ExpansionResult.Of([string.Join("+", args)]))]);

        Assert.Equal(["x+a+b"], pipeline.Run(["x"], Context()).Args);
    }

    [Fact]
    public void Run_StopsAtTheFirstProblem_WithoutRunningLaterSteps()
    {
        var ran = false;
        var pipeline = new ExpansionPipeline([new DelegateExpander((_, _) => ExpansionResult.Failed("broken")), new DelegateExpander((args, _) => { ran = true; return ExpansionResult.Of(args); })]);

        var result = pipeline.Run([], Context());

        Assert.Equal("broken", result.Problem);
        Assert.Null(result.Args);
        Assert.False(ran);
    }

    [Fact]
    public void Run_WithNoSteps_ReturnsTheArguments() =>
        Assert.Equal(["--name", "Ada"], new ExpansionPipeline([]).Run(["--name", "Ada"], Context()).Args);

    [Fact]
    public void Standard_ExpandsFilesStampsInputAndDayPartsTogether()
    {
        var result = ExpansionPipeline.Standard.Run(
            ["--name", "@g", "--timestamp", "time", "--time-of-day", "auto"],
            Context(_ => new StringReader("Ada\nGrace"), now: () => new DateTime(2026, 12, 14, 9, 5, 0)));

        Assert.Null(result.Problem);
        Assert.Equal(["--name", "Ada,Grace", "--prefix", "[09:05] ", "--time-of-day", "morning"], result.Args);
    }

    [Fact]
    public void Standard_ResolvesTimeOfDayAutoFromTheEnvironmentToo()
    {
        var context = Context(now: () => new DateTime(2026, 12, 14, 19, 0, 0)).WithEnvironment(name => name == "HALCYON_TIME_OF_DAY" ? " AUTO" : null);

        Assert.Equal(["--name", "Ada", "--time-of-day", "evening"], ExpansionPipeline.Standard.Run(["--name", "Ada"], context).Args);
    }

    [Fact]
    public void Standard_FillsTheClockPlaceholdersOfABanner() =>
        Assert.Equal(["--footer", "Run 2026-12-14 09:00"], ExpansionPipeline.Standard.Run(["--footer", "Run {date} {time}"], Context(now: () => new DateTime(2026, 12, 14, 9, 0, 0))).Args);

    [Fact]
    public void Standard_ResolvesAutoInPerPersonDayAndTimeLists() =>
        Assert.Equal(["--on-for", "Ada=monday", "--time-cycle", "morning,night"], ExpansionPipeline.Standard.Run(["--on-for", "Ada=auto", "--time-cycle", "auto,night"], Context(now: () => new DateTime(2026, 12, 14, 9, 0, 0))).Args);

    [Fact]
    public void Standard_ResolvesOnAutoToTodaysDay() =>
        Assert.Equal(["--on", "monday"], ExpansionPipeline.Standard.Run(["--on", "auto"], Context(now: () => new DateTime(2026, 12, 14, 9, 0, 0))).Args);

    [Fact]
    public void Standard_ResolvesOnAutoFromTheEnvironmentToo()
    {
        var context = Context(now: () => new DateTime(2026, 12, 14, 9, 0, 0)).WithEnvironment(name => name == "HALCYON_ON" ? "Auto" : null);

        Assert.Equal(["--name", "Ada", "--on", "monday"], ExpansionPipeline.Standard.Run(["--name", "Ada"], context).Args);
    }

    [Fact]
    public void Standard_LetsAnExplicitDayBeatTheEnvironment()
    {
        var context = Context().WithEnvironment(name => name == "HALCYON_ON" ? "auto" : null);

        Assert.Equal(["--on", "friday"], ExpansionPipeline.Standard.Run(["--on", "friday"], context).Args);
    }

    [Fact]
    public void Standard_LetsAnExplicitTimeOfDayBeatTheEnvironment()
    {
        var context = Context().WithEnvironment(name => name == "HALCYON_TIME_OF_DAY" ? "auto" : null);

        Assert.Equal(["--time-of-day", "morning"], ExpansionPipeline.Standard.Run(["--time-of-day", "morning"], context).Args);
    }

    [Fact]
    public void Standard_ReadsStandardInputForANameDash() =>
        Assert.Equal(["--name", "Ada"], ExpansionPipeline.Standard.Run(["--name", "-"], Context(input: new StringReader("Ada\n"))).Args);

    [Theory]
    [InlineData("cannot read the names file 'g': no file", "--name", "@g")]
    [InlineData("Unknown timestamp 'noon'. Choose one of: time, seconds, date, datetime, iso, long.", "--timestamp", "noon")]
    public void Standard_ReportsTheFirstProblem(string problem, params string[] args) =>
        Assert.Equal(problem, ExpansionPipeline.Standard.Run(args, Context()).Problem);

    [Fact]
    public void Run_WithNullArguments_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => ExpansionPipeline.Standard.Run(null!, Context()));
        Assert.Throws<ArgumentNullException>(() => ExpansionPipeline.Standard.Run([], null!));
        Assert.Throws<ArgumentNullException>(() => new ExpansionPipeline(null!));
        Assert.Throws<ArgumentNullException>(() => new DelegateExpander(null!));
    }
}
