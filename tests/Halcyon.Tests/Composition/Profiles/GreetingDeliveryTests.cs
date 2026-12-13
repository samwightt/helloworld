using Halcyon.Composition;
using Halcyon.Domain;
using Halcyon.Application.ExitCodes;
using Halcyon.Output.Formatting;
using Halcyon.Output.Terminals;
using Halcyon.Composition.Profiles;

namespace Halcyon.Tests.Composition.Profiles;

public class GreetingDeliveryTests
{
    [Fact]
    public void Constructor_ExposesSourceAndTerminal()
    {
        var terminal = Terminal.Over(new StringWriter(), new StringWriter());

        var delivery = new GreetingDelivery(Greeting.HelloWorld, terminal);

        Assert.Same(Greeting.HelloWorld, delivery.Source);
        Assert.Same(terminal, delivery.Terminal);
    }

    [Fact]
    public void ToFactory_GreetsOnTheTerminalOutputOnly()
    {
        var output = new StringWriter { NewLine = "\n" };
        var error = new StringWriter { NewLine = "\n" };

        var code = new GreetingDelivery(Greeting.HelloWorld, Terminal.Over(output, error)).ToFactory().Create().Run();

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("Hello, World!\n", output.ToString());
        Assert.Equal("", error.ToString());
    }

    [Fact]
    public void WithSource_ChangesTheGreetingAndKeepsTheTerminal()
    {
        var output = new StringWriter { NewLine = "\n" };
        var terminal = Terminal.Over(output, new StringWriter());
        var original = new GreetingDelivery(Greeting.HelloWorld, terminal);

        var changed = original.WithSource(Salutation.Hello.Greet(new Recipient("Sam")));
        changed.ToFactory().Create().Run();

        Assert.Same(terminal, changed.Terminal);
        Assert.Same(Greeting.HelloWorld, original.Source);
        Assert.Equal("Hello, Sam!\n", output.ToString());
    }

    [Fact]
    public void Constructor_RejectsNullArguments()
    {
        var terminal = Terminal.Over(new StringWriter(), new StringWriter());
        Assert.Throws<ArgumentNullException>(() => new GreetingDelivery(null!, terminal));
        Assert.Throws<ArgumentNullException>(() => new GreetingDelivery(Greeting.HelloWorld, null!));
    }

    [Fact]
    public void WithSource_RejectsNullSource() =>
        Assert.Throws<ArgumentNullException>(() =>
            new GreetingDelivery(Greeting.HelloWorld, Terminal.Over(new StringWriter(), new StringWriter())).WithSource(null!));

    [Fact]
    public void Default_DeliversTheDomainDefaultGreetingToTheTerminal()
    {
        var output = new StringWriter { NewLine = "\n" };
        var terminal = Terminal.Over(output, new StringWriter());

        var delivery = GreetingDelivery.Default(terminal);
        delivery.ToFactory().Create().Run();

        Assert.Same(Greeting.HelloWorld, delivery.Source);
        Assert.Same(terminal, delivery.Terminal);
        Assert.Equal("Hello, World!\n", output.ToString());
    }

    [Fact]
    public void Default_RejectsNullTerminal() =>
        Assert.Throws<ArgumentNullException>(() => GreetingDelivery.Default(null!));

    [Fact]
    public void WithLayout_ChangesTheLayoutAndKeepsSourceAndTerminal()
    {
        var output = new StringWriter { NewLine = "\n" };
        var original = new GreetingDelivery(Greeting.HelloWorld, Terminal.Over(output, new StringWriter()));

        var changed = original.WithLayout(new GreetingLayout(" ~ ", "."));
        changed.ToFactory().Create().Run();

        Assert.Same(GreetingLayout.Classic, original.Layout);
        Assert.Equal("Hello ~ World.\n", output.ToString());
    }

    [Fact]
    public void WithSource_KeepsTheLayout()
    {
        var layout = new GreetingLayout("-", "?");
        var delivery = new GreetingDelivery(Greeting.HelloWorld, Terminal.Over(new StringWriter(), new StringWriter())).WithLayout(layout);

        Assert.Same(layout, delivery.WithSource(Greeting.HelloWorld).Layout);
    }

    [Fact]
    public void WithLayout_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() =>
            new GreetingDelivery(Greeting.HelloWorld, Terminal.Over(new StringWriter(), new StringWriter())).WithLayout(null!));

    [Fact]
    public void ToPlan_DeliversTheSourcesGreetingToTheTerminalInTheLayout()
    {
        var output = new StringWriter { NewLine = "\n" };
        var delivery = new GreetingDelivery(Greeting.HelloWorld, Terminal.Over(output, new StringWriter()), new GreetingLayout(" ~ ", "."));

        delivery.ToPlan().ToPipeline().Run();

        Assert.Equal("Hello ~ World.\n", output.ToString());
    }
}
