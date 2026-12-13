namespace HelloWorld.Domain;

/// <summary>
/// Checks that a collaborator honoured its contract. An interface promises a result that the
/// type system cannot always enforce across implementations; this is the one place that turns a
/// broken promise into a clear <see cref="InvalidOperationException"/> at the point of the
/// breach, instead of each guard writing its own null check and throw.
/// </summary>
internal static class Contract
{
    /// <summary>Returns a value a collaborator promised to supply, or fails if it supplied none.</summary>
    /// <typeparam name="T">The type of value promised.</typeparam>
    /// <param name="value">What the collaborator returned.</param>
    /// <param name="breach">The message used if nothing was returned, naming what was promised.</param>
    /// <returns><paramref name="value"/>, known not to be <see langword="null"/>.</returns>
    /// <exception cref="InvalidOperationException"><paramref name="value"/> is <see langword="null"/>.</exception>
    public static T Honoured<T>(T? value, string breach)
        where T : class =>
        value ?? throw new InvalidOperationException(breach);
}
