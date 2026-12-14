using MoonSharp.Interpreter;

namespace Halcyon.Scripting.Lua;

/// <summary>
/// Runs Lua scripts in a sandbox (no file, operating-system or module access) with a <c>halcyon</c> table of host functions and
/// <c>print</c> sent to a writer. The only class that knows the Lua library, so the rest of the application stays free of it.
/// </summary>
internal static class LuaEngine
{
    /// <summary>Runs a script to completion.</summary>
    /// <param name="source">The Lua source text.</param>
    /// <param name="chunkName">Names the script in error messages (a file name, or <c>-e</c> for inline code).</param>
    /// <param name="functions">The host functions, offered as <c>halcyon.&lt;name&gt;</c>.</param>
    /// <param name="output">Where <c>print</c> writes; each call is one line.</param>
    /// <returns>What the script returned (<see cref="string"/>, <see cref="double"/>, <see cref="bool"/>), or <see langword="null"/> when it returned nothing.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    /// <exception cref="LuaException">The script does not parse, raises an error, or a host function throws.</exception>
    public static object? Run(string source, string chunkName, IEnumerable<LuaFunction> functions, TextWriter output)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(chunkName);
        ArgumentNullException.ThrowIfNull(functions);
        ArgumentNullException.ThrowIfNull(output);

        var script = new Script(CoreModules.Preset_SoftSandbox);
        script.Options.DebugPrint = text => output.WriteLine(text);

        var host = new Table(script);
        foreach (var function in functions)
        {
            var body = function.Body;
            host[function.Name] = DynValue.NewCallback((_, arguments) => Invoke(body, function.Name, arguments));
        }

        script.Globals["halcyon"] = host;

        try
        {
            return ToHost(script.DoString(source, null, chunkName));
        }
        catch (InterpreterException failure)
        {
            throw new LuaException(failure.DecoratedMessage ?? failure.Message, failure);
        }
    }

    private static DynValue Invoke(Func<IReadOnlyList<object?>, object?> body, string name, CallbackArguments arguments)
    {
        var values = Enumerable.Range(0, arguments.Count).Select(index => ToHost(arguments[index])).ToArray();
        try
        {
            return FromHost(body(values));
        }
        catch (Exception failure) when (failure is ArgumentException or InvalidCastException or FormatException)
        {
            throw new ScriptRuntimeException($"halcyon.{name}: {failure.Message}");
        }
    }

    private static object? ToHost(DynValue value) => value.Type switch
    {
        DataType.String => value.String,
        DataType.Number => value.Number,
        DataType.Boolean => value.Boolean,
        DataType.Tuple => value.Tuple.Length == 0 ? null : ToHost(value.Tuple[0]),
        _ => null,
    };

    private static DynValue FromHost(object? value) => value switch
    {
        null => DynValue.Nil,
        string text => DynValue.NewString(text),
        double number => DynValue.NewNumber(number),
        int number => DynValue.NewNumber(number),
        bool flag => DynValue.NewBoolean(flag),
        _ => DynValue.NewString(value.ToString() ?? string.Empty),
    };
}
