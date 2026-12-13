using HelloWorld.Output;
using HelloWorld.Composition;
using HelloWorld.Application;

namespace HelloWorld.Tests.Composition;

public class FailureReportingApplicationFactoryTests
{
    private sealed class ThrowingFactory : IApplicationFactory
    {
        public IApplication Create() => new ThrowingApp();

        private sealed class ThrowingApp : IApplication
        {
            public ExitCode Run() => throw new InvalidOperationException("nope");
        }
    }

    [Fact]
    public void Create_WrapsTheInnerAppSoFailuresAreReported()
    {
        var error = new StringWriter { NewLine = "\n" };

        var code = new FailureReportingApplicationFactory(new ThrowingFactory(), new TextFailureReporter(new TextWriterLineSink(error))).Create().Run();

        Assert.Equal(ExitCode.Failure, code);
        Assert.Equal("error: nope\n", error.ToString());
    }

    [Fact]
    public void Create_KeepsTheNormalBehaviourOfTheInnerFactory()
    {
        var output = new StringWriter { NewLine = "\n" };
        var factory = new FailureReportingApplicationFactory(new GreetingApplicationFactory(new TextWriterLineSink(output)), new TextFailureReporter(new TextWriterLineSink(new StringWriter())));

        var code = factory.Create().Run();

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("Hello, World!\n", output.ToString());
    }

    [Fact]
    public void Constructor_RejectsNullInner() =>
        Assert.Throws<ArgumentNullException>(() => new FailureReportingApplicationFactory(null!, new TextFailureReporter(new TextWriterLineSink(new StringWriter()))));

    [Fact]
    public void Constructor_RejectsNullReporter() =>
        Assert.Throws<ArgumentNullException>(() => new FailureReportingApplicationFactory(new ThrowingFactory(), null!));

    [Fact]
    public void Create_UsesTheConfiguredFailureCode()
    {
        var reporter = new TextFailureReporter(new TextWriterLineSink(new StringWriter()));

        var code = new FailureReportingApplicationFactory(new ThrowingFactory(), reporter, new ExitCode(70)).Create().Run();

        Assert.Equal(new ExitCode(70), code);
    }

    [Fact]
    public void Constructor_RejectsNullFailureCode() =>
        Assert.Throws<ArgumentNullException>(() => new FailureReportingApplicationFactory(
            new ThrowingFactory(), new TextFailureReporter(new TextWriterLineSink(new StringWriter())), null!));
}
