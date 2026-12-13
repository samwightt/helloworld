namespace HelloWorld;

/// <summary>Delivers a greeting somewhere (console, file, ...).</summary>
public interface IGreetingWriter
{
    void Write(Greeting greeting);
}
