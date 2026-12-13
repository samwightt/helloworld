namespace HelloWorld;

/// <summary>Creates greeting messages.</summary>
public interface IGreeter
{
    Greeting Greet(Recipient recipient);
}
