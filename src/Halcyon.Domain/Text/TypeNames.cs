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
