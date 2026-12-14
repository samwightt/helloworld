using Halcyon.Application;
using Halcyon.Application.ExitCodes;
using Halcyon.Application.Stacking;

namespace Halcyon.Tests.Application.Stacking;

public class ApplicationStackTests
{
    private sealed class FixedApplication(ExitCode? code) : IApplication
    {
        public int Runs { get; private set; }

        public ExitCode Run()
        {
            Runs++;
            return code!;
        }
    }

    [Fact]
    public void Run_ReturnsTheExitCodeTheApplicationReturns()
    {
        var inner = new FixedApplication(new ExitCode(7));

        Assert.Equal(new ExitCode(7), CheckedApplication.Over(inner).Run());
        Assert.Equal(1, inner.Runs);
    }

    private sealed class DroppingApplication(IApplication inner) : ApplicationDecorator(inner)
    {
        public override ExitCode Run() => null!;
    }

    [Fact]
    public void Run_OfALoneApplication_SaysItReturnedNothingItself()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => CheckedApplication.Over(new FixedApplication(null)).Run());

        Assert.Contains("The application FixedApplication finished without an exit code. It returned nothing itself.", failure.Message);
    }

    [Fact]
    public void Run_OfAChain_NamesTheChainAndBlamesTheInnermostOrTheDecoratorsAroundIt()
    {
        var chain = CheckedApplication.Over(new DroppingApplication(new FixedApplication(ExitCode.Success)));

        var failure = Assert.Throws<InvalidOperationException>(() => chain.Run());

        Assert.Contains("The application DroppingApplication > FixedApplication finished without an exit code.", failure.Message);
        Assert.Contains("Either FixedApplication, the innermost, returned nothing or the decorator DroppingApplication dropped the code.", failure.Message);
    }

    [Fact]
    public void Run_NamesTheBreachWhenTheApplicationReturnsNoCode()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => CheckedApplication.Over(new FixedApplication(null)).Run());

        Assert.Contains("without an exit code", failure.Message);
        Assert.Contains("FixedApplication", failure.Message);
    }

    [Fact]
    public void Over_RejectsANullApplication() =>
        Assert.Throws<ArgumentNullException>(() => CheckedApplication.Over(null!));

    [Fact]
    public void Layer_WrapsInACheck()
    {
        Assert.IsType<CheckedApplication>(ApplicationLayers.Checked.Wrap(new FixedApplication(ExitCode.Success)));
        Assert.Throws<ArgumentNullException>(() => ApplicationLayers.Checked.Wrap(null!));
    }

    [Fact]
    public void Safe_ChecksTheCodeAndDoesNotRunTheApplicationItself()
    {
        var inner = new FixedApplication(ExitCode.Success);
        var safe = ApplicationStack.Safe(inner);

        Assert.Equal(0, inner.Runs);
        Assert.Equal(ExitCode.Success, safe.Run());
        Assert.Throws<InvalidOperationException>(() => ApplicationStack.Safe(new FixedApplication(null)).Run());
    }

    [Fact]
    public void Safe_RejectsANullApplication() =>
        Assert.Throws<ArgumentNullException>(() => ApplicationStack.Safe(null!));

    [Fact]
    public void Safe_LeavesAnApplicationThatIsAlreadySafeAlone()
    {
        var safe = ApplicationStack.Safe(new FixedApplication(new ExitCode(0)));

        Assert.Same(safe, ApplicationStack.Safe(safe));
    }

    [Fact]
    public void Checked_SaysWhichRunFinishedWithoutACode()
    {
        var app = CheckedApplication.Over(new FixedApplication(null));

        Assert.Throws<InvalidOperationException>(() => app.Run());
        var second = Assert.Throws<InvalidOperationException>(() => app.Run());

        Assert.EndsWith("(request 2, after 1 earlier failure)", second.Message);
    }
}
