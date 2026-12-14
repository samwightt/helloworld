using Halcyon.Domain.Trees;

namespace Halcyon.Tests.Domain.Trees;

public class TrieTests
{
    private static Trie Build(params string[] words)
    {
        var trie = new Trie();
        foreach (var word in words)
        {
            trie.Insert(word);
        }

        return trie;
    }

    [Fact]
    public void SharedPrefixesShareNodes()
    {
        var trie = Build("car", "cart", "cat");
        Assert.Equal(3, trie.WordCount);
        Assert.Equal(5, trie.NodeCount);
    }

    [Fact]
    public void InsertingAWordAgainReportsItWasKnown()
    {
        var trie = new Trie();
        Assert.True(trie.Insert("hello"));
        Assert.False(trie.Insert("hello"));
        Assert.Equal(1, trie.WordCount);
    }

    [Fact]
    public void AWordThatIsAPrefixOfAnotherCountsSeparately()
    {
        var trie = Build("do", "dog");
        Assert.Equal(["do", "dog"], trie.Complete("do"));
    }

    [Fact]
    public void CompletionsAreAlphabetical() => Assert.Equal(["apple", "apply", "apt"], Build("apt", "apply", "apple", "banana").Complete("ap"));

    [Fact]
    public void AnEmptyPrefixListsEverything() => Assert.Equal(["a", "b", "c"], Build("c", "a", "b").Complete(string.Empty));

    [Fact]
    public void AMissingPrefixListsNothing() => Assert.Empty(Build("car").Complete("z"));

    [Fact]
    public void ThePrefixMustBeAWholePathNotJustAnyLetters() => Assert.Empty(Build("car").Complete("cr"));

    [Fact]
    public void RenderDrawsBranchesAndMarksWordEnds() =>
        Assert.Equal(["└── c", "    └── a", "        ├── r•", "        │   └── t•", "        └── t•"], Build("car", "cart", "cat").Render(false));

    [Fact]
    public void AsciiRenderAvoidsBoxCharacters() =>
        Assert.Equal(["`-- d", "    `-- o*", "        `-- g*"], Build("do", "dog").Render(true));

    [Fact]
    public void EmptyWordsAreRefused() => Assert.Throws<ArgumentException>(() => new Trie().Insert(string.Empty));

    [Fact]
    public void TheWordLimitIsEnforced()
    {
        var trie = new Trie();
        foreach (var number in Enumerable.Range(0, Trie.MostWords))
        {
            trie.Insert($"w{number}");
        }

        Assert.Throws<ArgumentException>(() => trie.Insert("one-too-many"));
    }
}
