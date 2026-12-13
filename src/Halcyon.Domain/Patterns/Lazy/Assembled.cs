using Halcyon.Domain.Patterns;
namespace Halcyon.Domain.Patterns.Lazy;

/// <summary>
/// A value that is put together on first use and then reused (lazy initialisation with a checked,
/// thread-safe single assembly). Objects that carry out the same description many times used to
/// rebuild everything the description names on every call; holding the assembled form here makes
/// "built once, on demand" a stated property, guarantees the assembly runs at most once even when
/// callers race, and refuses an assembly that produces nothing instead of caching a null.
/// </summary>
/// <typeparam name="T">The type of value assembled.</typeparam>
internal sealed class Assembled<T>
    where T : class
{
    /// <summary>The breach of an assembly that yields nothing.</summary>
    private static readonly Breach NothingAssembled = Breach.Of("The assembly produced nothing.");

    /// <summary>Puts the value together; called at most once.</summary>
    private readonly Func<T?> _assembly;

    /// <summary>Guards the single run of the assembly.</summary>
    private readonly object _gate = new();

    /// <summary>The assembled value; <see langword="null"/> until first use.</summary>
    private T? _value;

    /// <summary>Creates an assembled value from the way it is made.</summary>
    /// <param name="assembly">Puts the value together.</param>
    /// <exception cref="ArgumentNullException"><paramref name="assembly"/> is <see langword="null"/>.</exception>
    private Assembled(Func<T?> assembly)
    {
        _assembly = Argument.NotNull(assembly);
    }

    /// <summary>Describes a value to be assembled on first use.</summary>
    /// <param name="assembly">Puts the value together; it is not called until <see cref="Value"/> is first read.</param>
    /// <returns>An assembled value that has not been built yet.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="assembly"/> is <see langword="null"/>.</exception>
    public static Assembled<T> By(Func<T?> assembly) => new(assembly);

    /// <summary>Whether the value has been assembled yet.</summary>
    public bool IsAssembled
    {
        get
        {
            lock (_gate)
            {
                return _value is not null;
            }
        }
    }

    /// <summary>The value, assembled on the first read and the same instance on every later read.</summary>
    /// <exception cref="InvalidOperationException">The assembly produced nothing; it is tried again on the next read.</exception>
    /// <exception cref="Exception">Whatever the assembly throws propagates; it is tried again on the next read.</exception>
    public T Value
    {
        get
        {
            lock (_gate)
            {
                _value ??= NothingAssembled.Unless(_assembly());
                return _value;
            }
        }
    }
}
