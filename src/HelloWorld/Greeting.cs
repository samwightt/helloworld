namespace HelloWorld;

/// <summary>An immutable, non-blank greeting message ready to be delivered.</summary>
public sealed record Greeting
{
    public string Text { get; }

    public Greeting(string text)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);
        Text = text;
    }

    public override string ToString() => Text;
}
