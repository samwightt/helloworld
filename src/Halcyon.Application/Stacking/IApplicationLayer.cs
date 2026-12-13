namespace Halcyon.Application.Stacking;

/// <summary>
/// One layer of the standard application stack (a Strategy for how to wrap an application): adds a
/// single concern around the application beneath it. A layer knows what it adds but not where in
/// the stack it sits, so the order lives in <see cref="ApplicationStack"/> alone.
/// </summary>
internal interface IApplicationLayer
{
    /// <summary>Wraps an application with this layer's concern.</summary>
    /// <param name="inner">The application beneath this layer.</param>
    /// <returns>An application that runs <paramref name="inner"/> with this layer's concern added.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="inner"/> is <see langword="null"/>.</exception>
    IApplication Wrap(IApplication inner);
}
