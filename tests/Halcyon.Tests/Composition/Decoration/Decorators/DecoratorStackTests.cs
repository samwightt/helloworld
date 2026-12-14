using Halcyon.Composition.Factories;
using Halcyon.Composition.Decoration.Decorators;
using Halcyon.Application;
using Halcyon.Composition;
using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Decoration;

namespace Halcyon.Tests.Composition.Decoration;

public class DecoratorStackTests
{
    private sealed class App : IApplication
    {
        public ExitCode Run() => ExitCode.Success;
    }

    private sealed class Factory(string name) : IApplicationFactory
    {
        public string Name { get; } = name;

        public IApplication Create() => new App();
    }

    private sealed class Tagging(string tag) : IApplicationFactoryDecorator
    {
        public IApplicationFactory Decorate(IApplicationFactory inner) => new Factory($"{tag}({((Factory)inner).Name})");
    }

    [Fact]
    public void Apply_WithNoStages_ReturnsTheFactoryItself()
    {
        var factory = new Factory("core");

        Assert.Same(factory, new DecoratorStack([]).Apply(factory));
    }

    [Fact]
    public void Apply_WrapsTheFirstStageInnermost()
    {
        var stack = new DecoratorStack([new Tagging("a"), new Tagging("b"), new Tagging("c")]);

        var result = (Factory)stack.Apply(new Factory("core"));

        Assert.Equal("c(b(a(core)))", result.Name);
    }

    [Fact]
    public void Constructor_CopiesTheStages()
    {
        var stages = new List<IApplicationFactoryDecorator> { new Tagging("a") };
        var stack = new DecoratorStack(stages);

        stages.Add(new Tagging("b"));

        Assert.Equal("a(core)", ((Factory)stack.Apply(new Factory("core"))).Name);
    }

    [Fact]
    public void Apply_CanBeRepeated()
    {
        var stack = new DecoratorStack([new Tagging("a")]);

        Assert.Equal("a(x)", ((Factory)stack.Apply(new Factory("x"))).Name);
        Assert.Equal("a(y)", ((Factory)stack.Apply(new Factory("y"))).Name);
    }

    [Fact]
    public void Constructor_RejectsNullStagesAndNullStage()
    {
        Assert.Throws<ArgumentNullException>(() => new DecoratorStack(null!));
        Assert.Throws<ArgumentNullException>(() => new DecoratorStack([null!]));
    }

    [Fact]
    public void Apply_RejectsNullFactory() =>
        Assert.Throws<ArgumentNullException>(() => new DecoratorStack([]).Apply(null!));

    [Fact]
    public void Empty_AppliesNothing()
    {
        var factory = new Factory("core");

        Assert.Same(factory, DecoratorStack.Empty.Apply(factory));
    }

    [Fact]
    public void Then_AddsTheStageOutermost()
    {
        var stack = DecoratorStack.Empty.Then(new Tagging("a")).Then(new Tagging("b"));

        Assert.Equal("b(a(core))", ((Factory)stack.Apply(new Factory("core"))).Name);
    }

    [Fact]
    public void Then_DoesNotChangeTheStackItWasCalledOn()
    {
        var original = new DecoratorStack([new Tagging("a")]);

        original.Then(new Tagging("b"));

        Assert.Equal("a(core)", ((Factory)original.Apply(new Factory("core"))).Name);
    }

    [Fact]
    public void Then_RejectsNullStage() =>
        Assert.Throws<ArgumentNullException>(() => DecoratorStack.Empty.Then(null!));

    [Fact]
    public void Decorate_IsTheSameAsApply()
    {
        var stack = new DecoratorStack([new Tagging("a"), new Tagging("b")]);

        Assert.Equal("b(a(core))", ((Factory)stack.Decorate(new Factory("core"))).Name);
    }

    [Fact]
    public void Decorate_RejectsNullFactory() =>
        Assert.Throws<ArgumentNullException>(() => DecoratorStack.Empty.Decorate(null!));

    [Fact]
    public void AStackCanBeAStageOfAnotherStack()
    {
        var inner = new DecoratorStack([new Tagging("a"), new Tagging("b")]);
        var outer = DecoratorStack.Empty.Then(inner).Then(new Tagging("c"));

        Assert.Equal("c(b(a(core)))", ((Factory)outer.Apply(new Factory("core"))).Name);
    }

    [Fact]
    public void AStack_IsAStage() =>
        Assert.IsAssignableFrom<IApplicationFactoryDecorator>(DecoratorStack.Empty);

    [Fact]
    public void Then_WithAStageAlreadyInTheStack_ThrowsNamingTheStage()
    {
        var stage = new Tagging("a");
        var stack = DecoratorStack.Empty.Then(stage);

        var error = Assert.Throws<InvalidOperationException>(() => stack.Then(stage));

        Assert.Equal("An ordered chain may hold each link once. Repeated: Tagging.", error.Message);
    }

    [Fact]
    public void Constructor_AcceptsTwoEqualStagesThatAreDifferentInstances() =>
        Assert.NotNull(new DecoratorStack([new Tagging("a"), new Tagging("a")]));

    private sealed class Vanishing : IApplicationFactoryDecorator
    {
        public IApplicationFactory Decorate(IApplicationFactory inner) => null!;
    }

    [Fact]
    public void Apply_NamesThePositionAndTypeOfAStageThatReturnsNothing()
    {
        var stack = new DecoratorStack([new Tagging("a"), new Vanishing(), new Tagging("c")]);

        var failure = Assert.Throws<InvalidOperationException>(() => stack.Apply(new Factory("core")));

        Assert.StartsWith("Layer 2 of 3 (Vanishing) returned nothing.", failure.Message);
    }
}
