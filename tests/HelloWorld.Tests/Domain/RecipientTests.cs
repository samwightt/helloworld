using HelloWorld.Domain;

namespace HelloWorld.Tests.Domain;

public class RecipientTests
{
    [Fact]
    public void Constructor_StoresName() =>
        Assert.Equal("Sam", new Recipient("Sam").ToString());

    [Fact]
    public void Constructor_TrimsSurroundingWhitespace() =>
        Assert.Equal("Sam", new Recipient("  Sam ").ToString());

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_RejectsBlankName(string name) =>
        Assert.Throws<ArgumentException>(() => new Recipient(name));

    [Fact]
    public void Constructor_RejectsNullName() =>
        Assert.Throws<ArgumentNullException>(() => new Recipient(null!));

    [Fact]
    public void World_IsNamedWorld() =>
        Assert.Equal("World", Recipient.World.ToString());

    [Fact]
    public void Recipients_WithSameName_AreEqual() =>
        Assert.Equal(new Recipient("Sam"), new Recipient(" Sam"));

    [Fact]
    public void ToString_ReturnsName() =>
        Assert.Equal("Sam", new Recipient("Sam").ToString());
}
