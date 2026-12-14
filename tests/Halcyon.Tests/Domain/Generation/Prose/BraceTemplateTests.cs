using Halcyon.Domain.Generation.Prose;

namespace Halcyon.Tests.Domain.Generation.Prose;

public class BraceTemplateTests
{
    private static string Run(string text) =>
        string.Concat(BraceTemplate.Parse<int>(text, (spec, position) => _ => $"<{spec}@{position}>").Select(part => part(0)));

    [Fact]
    public void LiteralsAndPlaceholders_AreSplitInOrder() =>
        Assert.Equal("a <x@3> b <yz@9> c", Run("a {x} b {yz} c"));

    [Fact]
    public void DoubledBraces_AreLiteral() =>
        Assert.Equal("{a} <x@7>", Run("{{a}} {x}"));

    [Fact]
    public void AnEmptyTemplate_HasNoParts() =>
        Assert.Empty(BraceTemplate.Parse<int>("", (_, _) => _ => ""));

    [Theory]
    [InlineData("{x", "The '{' at position 1 is never closed")]
    [InlineData("ab}", "Unexpected '}' at position 3")]
    public void StrayBraces_AreRefusedWithTheirPosition(string text, string message) =>
        Assert.Contains(message, Assert.Throws<FormatException>(() => Run(text)).Message);

    [Fact]
    public void APlaceholderTheFactoryRejects_Propagates() =>
        Assert.Throws<FormatException>(() => BraceTemplate.Parse<int>("{x}", (_, _) => throw new FormatException("no")));

    [Fact]
    public void Nulls_AreRejected()
    {
        Assert.Throws<ArgumentNullException>(() => BraceTemplate.Parse<int>(null!, (_, _) => _ => ""));
        Assert.Throws<ArgumentNullException>(() => BraceTemplate.Parse<int>("", null!));
    }
}
