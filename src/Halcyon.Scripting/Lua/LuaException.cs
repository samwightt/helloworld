namespace Halcyon.Scripting.Lua;

/// <summary>A Lua script could not be run: it does not parse, it raised an error, or a host function it called refused its arguments.</summary>
internal sealed class LuaException : Exception
{
    /// <summary>Creates the exception.</summary>
    /// <param name="message">What went wrong, including where in the script when that is known.</param>
    /// <param name="inner">The underlying failure.</param>
    public LuaException(string message, Exception? inner = null) : base(message, inner)
    {
    }
}
