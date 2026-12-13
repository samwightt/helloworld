namespace HelloWorld;

/// <summary>Delivers a message somewhere (console, file, ...).</summary>
public interface IMessageWriter
{
    void Write(string message);
}
