using Halcyon.Application.Commands.Decorators;
using Halcyon.Application.Commands.Stacking;
namespace Halcyon.Application.Commands;

/// <summary>A unit of work that can be executed and yields a result (the Command pattern).</summary>
/// <typeparam name="TResult">What executing the command produces.</typeparam>
internal interface ICommand<out TResult>
{
    /// <summary>Performs the work.</summary>
    /// <returns>The result of the work.</returns>
    /// <exception cref="Exception">Whatever the work throws propagates unchanged.</exception>
    TResult Execute();
}
