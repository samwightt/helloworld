using Halcyon.Domain.Patterns.Concurrency.Flags;
using Halcyon.Domain.Rendering.Renderers.Decorators;
using Halcyon.Domain.Text.Rules;
using Halcyon.Domain.Sources.Decorators;
using Halcyon.Domain.Sources.Stacking;
using Halcyon.Application.Failures.Reporting;
using Halcyon.Application.Failures.Policies;
using Halcyon.Composition.Decoration.Factories;
using Halcyon.Domain.Patterns.Lazy;
using Halcyon.Domain.Patterns.Sequencing;
using Halcyon.Domain.Rendering.Renderers;
using Halcyon.Composition.Factories;
using Halcyon.Output.Formatting.Decorators;
using Halcyon.Domain.Text;
using System.Reflection;
using Halcyon.Application;
using Halcyon.Composition;
using Halcyon.Domain;
using Halcyon.Application.ExitCodes;
using Halcyon.Application.Failures;
using Halcyon.Domain.Construction;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Rendering;
using Halcyon.Domain.Sources;
using Halcyon.Domain.Patterns.Concurrency;
using Halcyon.Output.Formatting;
using Halcyon.Output.Sinks;
using Halcyon.Output.Terminals;
using Halcyon.Output.Writers;
using Halcyon.Composition.Decoration;
using Halcyon.Output.Writers.Assembly;
using Halcyon.Domain.Patterns.Diagnostics;

using Halcyon.Domain.Patterns.Decoration;
namespace Halcyon.Tests;

/// <summary>Pins down which types are part of the public surface and which are hidden implementation details.</summary>
public class EncapsulationTests
{
    private static readonly Assembly App = typeof(IApplication).Assembly;

    [Theory]
    [InlineData(typeof(GreetingApp))]
    [InlineData(typeof(GreetingApplicationFactory))]
    [InlineData(typeof(FailureHandlingApplication))]
    [InlineData(typeof(FailureHandlingApplicationFactory))]
    [InlineData(typeof(TextGreetingWriter))]
    [InlineData(typeof(TextFailureReporter))]
    [InlineData(typeof(ReportingFailurePolicy))]
    [InlineData(typeof(TextWriterLineSink))]
    [InlineData(typeof(ConsoleApplicationFactory))]
    [InlineData(typeof(Terminal))]
    [InlineData(typeof(FixedGreetingSource))]
    [InlineData(typeof(CheckedGreetingSource))]
    [InlineData(typeof(NonBlankText))]
    [InlineData(typeof(TextFormatterDecorator<object>))]
    [InlineData(typeof(Breach))]
    [InlineData(typeof(CheckedSequence<string>))]
    [InlineData(typeof(WriterChoices))]
    [InlineData(typeof(Framing))]
    [InlineData(typeof(GreetingChoices))]
    [InlineData(typeof(PunctuatedLine))]
    [InlineData(typeof(NonNullElements))]
    [InlineData(typeof(Fanout<object>))]
    [InlineData(typeof(GreetingBuilder))]
    [InlineData(typeof(GreetingSourceDecorator))]
    [InlineData(typeof(GreetingRenderer))]
    [InlineData(typeof(ExitCodePool))]
    [InlineData(typeof(AtomicFlag))]
    [InlineData(typeof(ExitCodeRange))]
    [InlineData(typeof(Assembled<object>))]
    [InlineData(typeof(CheckedGreetingRenderer))]
    public void ConcreteImplementations_AreNotPublic(Type type) =>
        Assert.False(type.IsPublic, $"{type.Name} should be internal");

    [Fact]
    public void PublicTypes_AreOnlyInterfacesAndValueObjects()
    {
        var concretePublicClasses = App.GetExportedTypes().Concat(typeof(IApplicationFactory).Assembly.GetExportedTypes()).Concat(typeof(Greeting).Assembly.GetExportedTypes()).Concat(typeof(GreetingLayout).Assembly.GetExportedTypes())
            .Where(t => t.IsClass && !t.IsAbstract && !typeof(NonBlankValue).IsAssignableFrom(t))
            .Select(t => t.Name)
            .Order()
            .ToArray();

        // Records that are value objects remain public; services must not be.
        Assert.Equal(["ExitCode", "FailureLayout", "Greeting", "GreetingLayout", "LineAlignment", "LineFrame", "Punctuation"], concretePublicClasses);
    }
}
