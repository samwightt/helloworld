namespace Halcyon.Domain.Sources;

/// <summary>Supplies the greeting an application should deliver, hiding who it is for and how it is made.</summary>
public interface IGreetingSource
{
    /// <summary>Produces the next greeting to deliver.</summary>
    /// <returns>A greeting ready to be written.</returns>
    Greeting Next();
}
