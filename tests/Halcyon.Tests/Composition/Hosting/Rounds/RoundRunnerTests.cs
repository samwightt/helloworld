using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Cli;
using Halcyon.Composition.Hosting.Rounds;
using Halcyon.Composition.Cli.Choices;
using Halcyon.Domain;
using Halcyon.Output.Formatting;

namespace Halcyon.Tests.Composition.Hosting.Rounds;

public class RoundRunnerTests
{
    private static GreetingRequest Request(int times, params string[] names) =>
        new(names.Select(name => Greeting.Of(Salutation.Hello, new Recipient(name))).ToArray(), GreetingLayout.Classic, times);

    private static (RoundRunner<string> Runner, StringWriter Output, List<string> Ran, List<string> Built) Make(Func<string, ExitCode>? outcome = null)
    {
        var output = new StringWriter { NewLine = "\n" };
        var ran = new List<string>();
        var built = new List<string>();
        var runner = new RoundRunner<string>(
            single => { var step = single.Greeting.Recipient.ToString()!; built.Add(step); return step; },
            step => { ran.Add(step); return outcome?.Invoke(step) ?? ExitCode.Success; },
            output);
        return (runner, output, ran, built);
    }

    [Fact]
    public void Play_RunsEveryNameOfEveryRound()
    {
        var (runner, _, ran, _) = Make();

        Assert.Equal(ExitCode.Success, runner.Play(Request(2, "Ada", "Grace")));
        Assert.Equal(["Ada", "Grace", "Ada", "Grace"], ran);
    }

    [Fact]
    public void Play_BuildsEachDistinctListOfStepsOnce()
    {
        var (runner, _, _, built) = Make();

        runner.Play(Request(3, "Ada", "Grace"));

        Assert.Equal(["Ada", "Grace"], built);
    }

    [Fact]
    public void Play_WritesHeaderGapDividerRoundLinesAndFooterAroundTheRounds()
    {
        var (runner, output, _, _) = Make();
        var request = new GreetingRequest([Greeting.Of(Salutation.Hello, new Recipient("Ada"))], GreetingLayout.Classic, 2)
        {
            Header = "H",
            Footer = "F",
            RoundGap = 1,
            RoundDividers = ["", "--"],
            RoundHeaders = ["r1", "r2"],
            RoundFooters = ["e1", "e2"],
        };

        runner.Play(request);

        Assert.Equal("H\nr1\ne1\n\n--\nr2\ne2\nF\n", output.ToString());
    }

    [Fact]
    public void Play_StopsAtTheFirstFailureAndWritesNoFooter()
    {
        var (runner, output, ran, _) = Make(step => step == "Grace" ? ExitCode.Failure : ExitCode.Success);
        var request = new GreetingRequest([Greeting.Of(Salutation.Hello, new Recipient("Ada")), Greeting.Of(Salutation.Hello, new Recipient("Grace")), Greeting.Of(Salutation.Hello, new Recipient("Linus"))], GreetingLayout.Classic, 1) { Footer = "F" };

        Assert.Equal(ExitCode.Failure, runner.Play(request));
        Assert.Equal(["Ada", "Grace"], ran);
        Assert.DoesNotContain("F", output.ToString());
    }

    [Fact]
    public void Constructor_RejectsNulls()
    {
        var output = new StringWriter();
        Assert.Throws<ArgumentNullException>(() => new RoundRunner<string>(null!, _ => ExitCode.Success, output));
        Assert.Throws<ArgumentNullException>(() => new RoundRunner<string>(_ => "", null!, output));
        Assert.Throws<ArgumentNullException>(() => new RoundRunner<string>(_ => "", _ => ExitCode.Success, null!));
        Assert.Throws<ArgumentNullException>(() => Make().Runner.Play(null!));
    }
}
