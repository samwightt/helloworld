using Halcyon.Application.Failures.Policies;
using Halcyon.Composition.Decoration.Factories;
using Halcyon.Composition.Factories;
using Halcyon.Domain;
using Halcyon.Composition;
using Halcyon.Application;
using Halcyon.Application.ExitCodes;
using Halcyon.Application.Failures;
using Halcyon.Output.Sinks;
using Halcyon.Output.Terminals;
using Halcyon.Output.Writers;
using Halcyon.Composition.Decoration;

namespace Halcyon.Tests.Composition.Decoration;

public class FailureHandlingApplicationFactoryTests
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

        var code = new FailureHandlingApplicationFactory(new ThrowingFactory(), ReportingFailurePolicy.To(new TextWriterLineSink(error))).Create().Run();

        Assert.Equal(ExitCode.Failure, code);
        Assert.Equal("error: nope\n", error.ToString());
    }

    [Fact]
    public void Create_KeepsTheNormalBehaviourOfTheInnerFactory()
    {
        var output = new StringWriter { NewLine = "\n" };
        var factory = new FailureHandlingApplicationFactory(new GreetingApplicationFactory(Greeting.HelloWorld, new TextGreetingWriter(new TextWriterLineSink(output))), ReportingFailurePolicy.To(new TextWriterLineSink(new StringWriter())));

        var code = factory.Create().Run();

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("Hello, World!\n", output.ToString());
    }

    [Fact]
    public void Constructor_RejectsNullInner() =>
        Assert.Throws<ArgumentNullException>(() => new FailureHandlingApplicationFactory(null!, ReportingFailurePolicy.To(new TextWriterLineSink(new StringWriter()))));

    private sealed class FixedPolicy(ExitCode code) : IFailurePolicy
    {
        public ExitCode Handle(Exception failure) => code;
    }

    [Fact]
    public void Create_HandsFailuresToTheGivenPolicy() =>
        Assert.Equal(new ExitCode(9), new FailureHandlingApplicationFactory(new ThrowingFactory(), new FixedPolicy(new ExitCode(9))).Create().Run());

    [Fact]
    public void Constructor_RejectsNullPolicy() =>
        Assert.Throws<ArgumentNullException>(() => new FailureHandlingApplicationFactory(new ThrowingFactory(), (IFailurePolicy)null!));

    [Fact]
    public void ReportingTo_ReportsFailuresOnTheTerminalErrorOnly()
    {
        var output = new StringWriter { NewLine = "\n" };
        var error = new StringWriter { NewLine = "\n" };

        var code = FailureHandlingApplicationFactory.ReportingTo(new ThrowingFactory(), Terminal.Over(output, error)).Create().Run();

        Assert.Equal(ExitCode.Failure, code);
        Assert.Equal("error: nope\n", error.ToString());
        Assert.Equal("", output.ToString());
    }

    [Fact]
    public void ReportingTo_RejectsNullArguments()
    {
        Assert.Throws<ArgumentNullException>(() => FailureHandlingApplicationFactory.ReportingTo(new ThrowingFactory(), null!));
        Assert.Throws<ArgumentNullException>(() => FailureHandlingApplicationFactory.ReportingTo(null!, Terminal.Over(new StringWriter(), new StringWriter())));
    }

    [Fact]
    public void Guarding_HandsFailuresOfCreatedApplicationsToThePolicy()
    {
        var error = new StringWriter { NewLine = "\n" };

        var code = FailureHandlingApplicationFactory
            .Guarding(new ThrowingFactory(), ReportingFailurePolicy.To(new TextWriterLineSink(error)))
            .Create().Run();

        Assert.Equal(ExitCode.Failure, code);
        Assert.Equal("error: nope\n", error.ToString());
    }

    [Fact]
    public void Guarding_RejectsNullArguments()
    {
        var policy = ReportingFailurePolicy.To(new TextWriterLineSink(new StringWriter()));
        Assert.Throws<ArgumentNullException>(() => FailureHandlingApplicationFactory.Guarding(null!, policy));
        Assert.Throws<ArgumentNullException>(() => FailureHandlingApplicationFactory.Guarding(new ThrowingFactory(), null!));
    }
}
