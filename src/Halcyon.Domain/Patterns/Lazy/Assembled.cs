using Halcyon.Domain.Patterns.Concurrency.Gates;
using Halcyon.Domain.Text.Lines;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Concurrency;
using Halcyon.Domain.Text;
using Halcyon.Domain.Patterns.Diagnostics;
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
    /// <summary>What the assembled value is, for messages.</summary>
    private static readonly string Name = TypeNames.Of(typeof(T));

    /// <summary>The breach of an assembly that asks for its own value.</summary>
    private static readonly Breach SelfReferential = Breach.Of($"The assembly of a {Name} asked for the value it was assembling.");

    /// <summary>Puts the value together; called again only after an attempt that failed.</summary>
    private readonly Func<T?> _assembly;

    /// <summary>Guards the single run of the assembly.</summary>
    private readonly ExclusiveGate _gate = ExclusiveGate.For(typeof(Assembled<T>));

    /// <summary>Refuses an assembly that asks for the very value it is assembling, which would otherwise recurse forever.</summary>
    private readonly ReentryGuard _assembling = ReentryGuard.Reporting(SelfReferential);

    /// <summary>How many assemblies have been started, so a repeated failure is reported as such.</summary>
    private int _attempts;

    /// <summary>Why the latest failed attempt failed, so the next report can say what went wrong before; <see langword="null"/> when none has.</summary>
    private string? _lastFailure;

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
    public bool IsAssembled => _gate.Compute(this, static self => self._value is not null);

    /// <summary>The assembled value, produced on first read and the same instance afterwards.</summary>
    /// <exception cref="InvalidOperationException">The assembly produced nothing, or asked for its own value.</exception>
    public T Value => _gate.Compute(this, static self => self._value ??= self.Assemble());

    /// <summary>The most characters of an earlier failure's message quoted in a later one; the message may be long or span lines.</summary>
    private const int LongestRemembered = 120;

    /// <summary>Runs the assembly once, refusing a re-entrant request for the value being assembled.</summary>
    /// <returns>The assembled value.</returns>
    /// <exception cref="InvalidOperationException">The assembly produced nothing, or asked for its own value.</exception>
    private T Assemble()
    {
        _attempts++;
        try
        {
            var assembled = _assembling.Compute(_assembly, static assembly => assembly());
            return assembled ?? throw Breach.Of($"The assembly of a {Name} produced nothing{Retried()}{TypeNames.Credit(_assembly)}.").ToException();
        }
        catch (Exception failure)
        {
            _lastFailure = LineText.Squeeze(failure.Message, LongestRemembered);
            throw;
        }
    }

    /// <summary>Says when an assembly is a repeat of one that already failed.</summary>
    /// <returns>An empty string for the first attempt, otherwise a note giving the attempt number and, if known, why the one before failed.</returns>
    private string Retried() => _attempts switch
    {
        1 => string.Empty,
        _ when _lastFailure is null => $" (attempt {_attempts})",
        _ => $" (attempt {_attempts}; the one before failed: {_lastFailure.TrimEnd('.')})",
    };
}
