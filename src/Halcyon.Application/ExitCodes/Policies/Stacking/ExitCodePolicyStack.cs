using Halcyon.Application.ExitCodes.Policies.Decorators;
using Halcyon.Application.Commands.Decorators;
using Halcyon.Application.Commands.Stacking;
using Halcyon.Domain.Patterns.Sequencing;

using Halcyon.Domain.Patterns.Layering;
namespace Halcyon.Application.ExitCodes.Policies.Stacking;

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
        StandardLayers<TResult>.Chain
            .WrappedOnce<IExitCodePolicy<TResult>, NonReentrantExitCodePolicy<TResult>>(Argument.NotNull(policy, typeof(ExitCodePolicyStack)), static (inner, layer) => layer.Wrap(inner));

    /// <summary>
    /// The standard layers for one result type, built once per type instead of on every call (a static
    /// of a generic class exists once for each <typeparamref name="TResult"/>).
    /// </summary>
    /// <typeparam name="TResult">What the command produced.</typeparam>
    private static class StandardLayers<TResult>
    {
        /// <summary>The ordered chain of layers, innermost first.</summary>
        public static readonly Chain<IExitCodePolicyLayer<TResult>> Chain = Standard();

        /// <summary>Builds the chain, checking that the re-entrancy guard (a layer made fresh for each chain) is outermost.</summary>
        /// <returns>The checked chain of layers, innermost first.</returns>
        private static Chain<IExitCodePolicyLayer<TResult>> Standard()
        {
            var nonReentrant = ExitCodePolicyLayers.NonReentrant<TResult>();
            var checkedResult = ExitCodePolicyLayers.Checked<TResult>();
            return Chain<IExitCodePolicyLayer<TResult>>.Of([checkedResult, nonReentrant])
                .ValidatorInnermost(checkedResult)
            .DistinctLayerTypes()
                .ReentryGuardOutermost(nonReentrant);
        }
    }
}
