namespace HelloWorld;

/// <summary>An immutable, non-blank greeting message ready to be delivered.</summary>
public sealed record Greeting
{
    private readonly NonBlankText _text;

    public Greeting(string text) => _text = new NonBlankText(text);

    public string Text => _text.Value;

    public override string ToString() => Text;
}
