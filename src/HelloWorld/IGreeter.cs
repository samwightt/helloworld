namespace HelloWorld;

/// <summary>Creates greeting messages.</summary>
public interface IGreeter
{
    string Greet(Recipient recipient);
}
