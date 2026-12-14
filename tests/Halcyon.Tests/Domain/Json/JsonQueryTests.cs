using Halcyon.Domain.Json;

namespace Halcyon.Tests.Domain.Json;

public class JsonQueryTests
{
    private const string Sample = "{\"users\":[{\"name\":\"Ada\",\"tags\":[\"x\",\"y\"]},{\"name\":\"Grace\"}],\"it's\":true,\"n\":null,\"count\":3}";

    private static string Pick(string path, bool raw = false) =>
        JsonQuery.Write(JsonQuery.Select(JsonQuery.Parse(Sample), path), false, raw);

    [Theory]
    [InlineData("users[0].name", "\"Ada\"")]
    [InlineData("users[1].name", "\"Grace\"")]
    [InlineData("users[0].tags[1]", "\"y\"")]
    [InlineData("count", "3")]
    [InlineData("n", "null")]
    [InlineData("[\"it's\"]", "true")]
    [InlineData("users[0].tags", "[\"x\",\"y\"]")]
    public void ItFollowsPaths(string path, string expected) => Assert.Equal(expected, Pick(path));

    [Fact]
    public void TheEmptyPathIsTheWholeValue() => Assert.StartsWith("{\"users\"", Pick(""));

    [Fact]
    public void RawWritesStringsWithoutQuotes()
    {
        Assert.Equal("Ada", Pick("users[0].name", raw: true));
        Assert.Equal("3", Pick("count", raw: true));
    }

    [Fact]
    public void PrettyIndentsAndKeepsNonAsciiText()
    {
        var node = JsonQuery.Parse("{\"a\":[1],\"b\":\"caf\\u00e9 <x>\"}");

        Assert.Equal("{\n  \"a\": [\n    1\n  ],\n  \"b\": \"café <x>\"\n}", JsonQuery.Write(node, true, false).Replace("\r\n", "\n"));
    }

    [Fact]
    public void KeysListsPropertiesOrPositions()
    {
        var root = JsonQuery.Parse(Sample);

        Assert.Equal(["users", "it's", "n", "count"], JsonQuery.Keys(root));
        Assert.Equal(["0", "1"], JsonQuery.Keys(JsonQuery.Select(root, "users")));
        Assert.Empty(JsonQuery.Keys(JsonQuery.Select(root, "count")));
        Assert.Empty(JsonQuery.Keys(null));
    }

    [Fact]
    public void ParseAcceptsCommentsAndTrailingCommas() => Assert.Equal("[1,2]", JsonQuery.Write(JsonQuery.Parse("[1, // one\n 2,]"), false, false));

    [Fact]
    public void ParseOfNullGivesNull() => Assert.Null(JsonQuery.Parse("null"));

    [Theory]
    [InlineData("{", "Not valid JSON")]
    [InlineData("", "Not valid JSON")]
    [InlineData("{\"a\" 1}", "Not valid JSON")]
    public void BadJsonIsRefused(string json, string message) =>
        Assert.Contains(message, Assert.Throws<FormatException>(() => JsonQuery.Parse(json)).Message);

    [Theory]
    [InlineData("missing", "nothing at 'missing'")]
    [InlineData("users[5]", "nothing at 'users[5]'")]
    [InlineData("users[0].age", "nothing at 'users[0].age'")]
    [InlineData("count.x", "nothing at 'count.x'")]
    [InlineData("count[0]", "nothing at 'count[0]'")]
    [InlineData("users.name", "nothing at 'users.name'")]
    public void MissingValuesAreReported(string path, string message) =>
        Assert.Contains(message, Assert.Throws<KeyNotFoundException>(() => JsonQuery.Select(JsonQuery.Parse(Sample), path)).Message);

    [Theory]
    [InlineData("a.", "after the dot")]
    [InlineData("a..b", "after the dot")]
    [InlineData(".a.[0]", "after the dot")]
    [InlineData("a[0", "never closed")]
    [InlineData("a[x]", "whole number or a quoted name")]
    [InlineData("a[-1]", "whole number or a quoted name")]
    [InlineData("a[0]b", "Expected '.' or '['")]
    public void MalformedPathsAreRefused(string path, string message) =>
        Assert.Contains(message, Assert.Throws<ArgumentException>(() => JsonQuery.Select(JsonQuery.Parse(Sample), path)).Message);

    [Fact]
    public void NullsAreRefused()
    {
        Assert.Throws<ArgumentNullException>(() => JsonQuery.Parse(null!));
        Assert.Throws<ArgumentNullException>(() => JsonQuery.Select(null, null!));
    }

    [Fact]
    public void ANullRootHasNothingBelowIt() => Assert.Throws<KeyNotFoundException>(() => JsonQuery.Select(null, "a"));

    [Fact]
    public void WriteOfNullIsNull() => Assert.Equal("null", JsonQuery.Write(null, true, true));
}
