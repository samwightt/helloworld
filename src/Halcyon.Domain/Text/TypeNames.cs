using System.Collections.Concurrent;
using System.Text;

namespace Halcyon.Domain.Text;

/// <summary>
/// Names types the way a person writes them. <see cref="Type.Name"/> reports a generic type as
/// <c>ResultCheckedCommand`1</c>, which is a poor thing to put in a failure message; the
/// failures that name a layer or a command say <c>ResultCheckedCommand&lt;String&gt;</c> instead,
/// so a reader can tell which closed type misbehaved.
/// </summary>
internal static class TypeNames
{
    /// <summary>Names the runtime type of an object.</summary>
    /// <param name="instance">The object whose type is named.</param>
    /// <returns>The readable name of <paramref name="instance"/>'s type.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="instance"/> is <see langword="null"/>.</exception>
    public static string Of(object instance) => Of(Argument.NotNull(instance).GetType());

    /// <summary>Names a type, with its type arguments in angle brackets when it is generic.</summary>
    /// <param name="type">The type to name.</param>
    /// <returns>
    /// The type's simple name, such as <c>Chain&lt;String, Int32&gt;</c>, <c>String[]</c> or <c>Int32?</c>;
    /// nested types keep only their own name.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="type"/> is <see langword="null"/>.</exception>
    public static string Of(Type type) => Remember(Argument.NotNull(type));

    /// <summary>The most names kept; a plain dictionary is used because <c>BoundedMemo</c> itself names types when it initializes, which would make the two wait on each other.</summary>
    /// <summary>
    /// Names whoever wrote a delegate: the type of the object it is bound to, or the type that declares
    /// its method, looking past the compiler-generated classes that hold lambdas and their captured
    /// variables (named like "&lt;&gt;c__DisplayClass1_0") to the type a person wrote.
    /// </summary>
    /// <param name="maker">The delegate to attribute.</param>
    /// <returns>The readable name of the type that wrote it, or <see langword="null"/> when only generated types are found.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="maker"/> is <see langword="null"/>.</exception>
    public static string? OfMaker(Delegate maker)
    {
        var owner = Argument.NotNull(maker, typeof(TypeNames)).Target?.GetType() ?? maker.Method.DeclaringType;
        while (owner is not null && IsGenerated(owner))
        {
            owner = owner.DeclaringType;
        }

        return owner is null ? null : Of(owner);
    }

    /// <summary>The most makers <see cref="Credit"/> names before it counts the rest.</summary>
    private const int MostCredited = 3;

    /// <summary>Credits a delegate's author in a failure message, for failures whose cause is "whatever made this".</summary>
    /// <param name="maker">The delegate that made, or failed to make, something.</param>
    /// <returns>" (Name made it)", or " (a lambda in Name made it)" for a lambda, " (A and B made it)" for a delegate that calls several makers, or nothing when no author can be named.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="maker"/> is <see langword="null"/>.</exception>
    public static string Credit(Delegate maker)
    {
        var owners = Argument.NotNull(maker, typeof(TypeNames)).GetInvocationList()
            .Select(static part => OfMaker(part) is { } owner ? (IsLambda(part) ? $"a lambda in {owner}" : owner) : null)
            .OfType<string>()
            .Distinct(StringComparer.Ordinal)
            .ToList();
        if (owners.Count == 0)
        {
            return string.Empty;
        }

        var shown = owners.Count > MostCredited ? string.Join(", ", owners.Take(MostCredited)) + $" and {owners.Count - MostCredited} more" : string.Join(" and ", owners);
        return $" ({shown} made it)";
    }

    /// <summary>Tells whether a delegate runs a lambda, whose method the compiler names like "&lt;Run&gt;b__0_0".</summary>
    /// <param name="maker">The delegate to inspect.</param>
    /// <returns><see langword="true"/> for a lambda, <see langword="false"/> for a method someone named.</returns>
    private static bool IsLambda(Delegate maker) => maker.Method.Name.Contains('<', StringComparison.Ordinal);

    /// <summary>Tells whether the compiler wrote a type, which it marks with angle brackets no person can type in a name.</summary>
    /// <param name="type">The type to inspect.</param>
    /// <returns><see langword="true"/> for a closure or lambda holder.</returns>
    private static bool IsGenerated(Type type) => type.Name.Contains('<', StringComparison.Ordinal);

    private const int Capacity = 256;

    /// <summary>The names already built, so the many breaches and decorators that name the same few types build each name once.</summary>
    private static readonly ConcurrentDictionary<Type, string> Remembered = new();

    /// <summary>Gives the remembered name of a type, building and keeping it on first ask.</summary>
    /// <param name="type">The type to name.</param>
    /// <returns>The readable name of the type.</returns>
    private static string Remember(Type type)
    {
        if (Remembered.TryGetValue(type, out var known))
        {
            return known;
        }

        var built = Render(type);
        if (Remembered.Count >= Capacity)
        {
            Remembered.Clear();
        }

        Remembered[type] = built;
        return built;
    }

    /// <summary>Builds the readable name of a type from scratch; the recursion stays here, outside the memory.</summary>
    /// <param name="type">The type to name.</param>
    /// <returns>The readable name.</returns>
    private static string Render(Type type)
    {
        if (type.IsArray)
        {
            return $"{Render(type.GetElementType()!)}[]";
        }

        var underlying = Nullable.GetUnderlyingType(type);
        if (underlying is not null)
        {
            return $"{Render(underlying)}?";
        }

        var name = type.Name;
        var arity = name.IndexOf('`');
        if (arity < 0 || !type.IsGenericType)
        {
            return name;
        }

        var arguments = new StringBuilder(name[..arity]).Append('<');
        arguments.AppendJoin(", ", type.GetGenericArguments().Select(Render));
        return arguments.Append('>').ToString();
    }
}
