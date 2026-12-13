using Halcyon.Domain.Patterns.Sequencing;

namespace Halcyon.Application.ExitCodes.Policies;

/// <summary>
/// Assembles the production layers around an exit code policy, in one place, like the application's
/// other stacks (<see cref="Halcyon.Application.Commands.CommandStack"/>): the standard layers are
/// folded innermost first, so a policy that answers nothing fails where it happened. Command
/// applications ask the stack for "a policy, made safe" instead of choosing decorators themselves.
/// </summary>
internal static class ExitCodePolicyStack
{
    /// <summary>Wraps a policy in the standard layers.</summary>
    /// <typeparam name="TResult">What the command produced.</typeparam>
    /// <param name="policy">The policy to make safe.</param>
    /// <returns>A policy that decides with <paramref name="policy"/> and verifies the code it answers.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="policy"/> is <see langword="null"/>.</exception>
    public static IExitCodePolicy<TResult> Safe<TResult>(IExitCodePolicy<TResult> policy) =>
        Chain<IExitCodePolicyLayer<TResult>>.Of([ExitCodePolicyLayers.Checked<TResult>()])
            .Wrapped(Argument.NotNull(policy), static (inner, layer) => layer.Wrap(inner));
}
