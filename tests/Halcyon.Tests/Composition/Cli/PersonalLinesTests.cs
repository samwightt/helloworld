using Halcyon.Composition.Cli;
using Halcyon.Domain;
using Halcyon.Output.Formatting;

namespace Halcyon.Tests.Composition.Cli;

public class PersonalLinesTests
{
    private static Greeting Of(string name) => Greeting.Of(Salutation.Hello, new Recipient(name));

    private static TemplateGreetingFormatter Template(string text)
    {
        Assert.True(TemplateGreetingFormatter.TryParse(text, out var formatter, out _, _ => null));
        return formatter!;
    }

    [Fact]
    public void None_ChangesNothing()
    {
        Assert.Null(PersonalLines.None.Rotation());
        Assert.Same(GreetingLayout.Classic, PersonalLines.None.Apply(GreetingLayout.Classic));
        Assert.All(PersonalLines.None.Named(), entry => Assert.Empty(entry.Names));
    }

    [Fact]
    public void Apply_LetsATemplateBeatAStyleAndLayersMarksAndTags()
    {
        var personal = new PersonalLines
        {
            Styles = [KeyValuePair.Create("Ada", new GreetingLayout(", ", "!!")), KeyValuePair.Create("Bo", new GreetingLayout(", ", "?"))],
            Templates = [KeyValuePair.Create("Ada", Template("Yo {name}"))],
            Marks = [KeyValuePair.Create("Bo", "*")],
            Tags = [KeyValuePair.Create("Bo", "(b)")],
            TagCycle = ["#"],
        };

        var formatter = personal.Apply(GreetingLayout.Classic);

        Assert.Equal("Yo Ada #", formatter.Format(Of("Ada")));
        Assert.Equal("* Hello, Bo? (b)", formatter.Format(Of("Bo")));
        Assert.Equal("Hello, Cy! #", formatter.Format(Of("Cy")));
    }

    [Fact]
    public void Rotation_PrefersTheTemplateCycleOverTheStyleCycle()
    {
        var personal = new PersonalLines { TemplateCycle = [Template("A {name}")], StyleCycle = [new GreetingLayout(", ", "?")] };

        Assert.Equal("A Ada", personal.Rotation()!.Format(Of("Ada")));
        Assert.Equal("Hello, Ada?", new PersonalLines { StyleCycle = personal.StyleCycle }.Rotation()!.Format(Of("Ada")));
    }

    [Fact]
    public void Named_ListsEachOptionsNamesInTheOrderTheyAreChecked()
    {
        var personal = new PersonalLines
        {
            Styles = [KeyValuePair.Create("S*", new GreetingLayout(", ", "?"))],
            Templates = [KeyValuePair.Create("T*", Template("{name}"))],
            Marks = [KeyValuePair.Create("M*", "*")],
            Tags = [KeyValuePair.Create("G*", "x")],
        };

        Assert.Equal(
            [("--style-for", "S*"), ("--template-for", "T*"), ("--mark-for", "M*"), ("--tag-for", "G*")],
            personal.Named().Select(entry => (entry.Option, Assert.Single(entry.Names))));
    }

    [Fact]
    public void Apply_WithNull_Throws() =>
        Assert.Throws<ArgumentNullException>(() => PersonalLines.None.Apply(null!));
}
