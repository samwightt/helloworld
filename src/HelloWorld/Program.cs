using HelloWorld.Application;
using HelloWorld.Composition;
using HelloWorld.Output;

// Entry point: delegates all wiring to the factory, runs the result and exits with its code.
// Failures are reported on stderr instead of crashing with a stack trace.
IApplicationFactory factory = new FailureReportingApplicationFactory(
    new GreetingApplicationFactory(new TextWriterLineSink(Console.Out)),
    new TextFailureReporter(new TextWriterLineSink(Console.Error)));

return factory.Create().Run().Value;
