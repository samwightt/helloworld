using Halcyon.Output.Terminals;
namespace Halcyon.Output.Terminals.Sources;

/// <summary>Opens the terminal an application writes to (the Factory Method pattern), so where a terminal comes from is a replaceable choice.</summary>
internal interface ITerminalSource
{
    /// <summary>Opens a terminal.</summary>
    /// <returns>A terminal over this source's output and error streams.</returns>
    Terminal Open();
}
