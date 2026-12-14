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
    public static string Of(Type type)
    {
        Argument.NotNull(type);
        if (type.IsArray)
        {
            return $"{Of(type.GetElementType()!)}[]";
        }

        var underlying = Nullable.GetUnderlyingType(type);
        if (underlying is not null)
        {
            return $"{Of(underlying)}?";
        }

        var name = type.Name;
        var arity = name.IndexOf('`');
        if (arity < 0 || !type.IsGenericType)
        {
            return name;
        }

        var arguments = new StringBuilder(name[..arity]).Append('<');
        arguments.AppendJoin(", ", type.GetGenericArguments().Select(Of));
        return arguments.Append('>').ToString();
    }
}
