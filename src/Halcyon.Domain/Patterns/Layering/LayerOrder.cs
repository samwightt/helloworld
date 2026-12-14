using Halcyon.Domain.Text;
using Halcyon.Domain.Patterns.Diagnostics;

using Halcyon.Domain.Patterns.Layering;
using Halcyon.Domain.Patterns.Sequencing;
namespace Halcyon.Domain.Patterns.Layering;

/// <summary>
/// The ordering rules shared by every layer stack, named once. Each stack used to leave its order
/// as a comment and a list; a layer moved by mistake would then compile, pass every single-threaded
/// test, and fail only when two threads met. Stating a rule here and asserting it where the stack is
/// declared turns that mistake into an immediate, explained failure.
/// </summary>
internal static class LayerOrder
{
    /// <summary>The breach of a stack that holds one kind of layer more than once.</summary>
    private static readonly Breach LayerKindRepeated = Breach.Of("A stack may hold each kind of layer once, or the subject is wrapped twice.");

    /// <summary>The failure for two layers that explain themselves alike.</summary>
    private static readonly Breach LayerNameRepeated = Breach.Of("Each layer of a stack must have a name of its own, or a failure cannot say which one it means.");

    /// <summary>Why the lock must wrap the guard rather than sit beneath it.</summary>
    private const string LockOutsideGuardReason =
        "beneath the guard, a second thread would reach it and be mistaken for a nested call.";

    /// <summary>
    /// Asserts that the layer which makes threads take turns sits outside the layer which refuses
    /// re-entry, so only a genuinely nested call on one thread reaches the guard.
    /// </summary>
    /// <typeparam name="TLayer">The type of layer in the chain.</typeparam>
    /// <param name="layers">The stack's layers, innermost first.</param>
    /// <param name="synchronized">The layer that makes threads take turns.</param>
    /// <param name="nonReentrant">The layer that refuses re-entry.</param>
    /// <returns><paramref name="layers"/>, once checked.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">The lock is not outside the guard, or either is missing.</exception>
    public static Chain<TLayer> LockOutsideGuard<TLayer>(this Chain<TLayer> layers, TLayer synchronized, TLayer nonReentrant)
        where TLayer : class
    {
        if (layers is null)
        {
            throw new ArgumentNullException(nameof(layers), "A lock-outside-guard rule needs a chain to apply to.");
        }

        return layers.RequireOutside(synchronized, nonReentrant, LockOutsideGuardReason);
    }

    /// <summary>
    /// Asserts that the layer which refuses a missing argument is the outermost, so a missing value is
    /// turned away before any other layer (and the subject itself) can be handed it.
    /// </summary>
    /// <typeparam name="TLayer">The type of layer in the chain.</typeparam>
    /// <param name="layers">The stack's layers, innermost first.</param>
    /// <param name="argumentGuard">The layer that refuses missing arguments.</param>
    /// <returns><paramref name="layers"/>, once checked.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">The layer is missing or is not the last one.</exception>
    public static Chain<TLayer> ArgumentGuardOutermost<TLayer>(this Chain<TLayer> layers, TLayer argumentGuard)
        where TLayer : class =>
        Outermost(layers, argumentGuard, "so a missing argument never reaches the layers beneath it");

    /// <summary>
    /// Asserts that the layer which refuses re-entry is the outermost, so a nested call is turned away
    /// before it can touch any other layer, and so the stack can recognise a subject it already wrapped.
    /// </summary>
    /// <typeparam name="TLayer">The type of layer in the chain.</typeparam>
    /// <param name="layers">The stack's layers, innermost first.</param>
    /// <param name="reentryGuard">The layer that refuses re-entry.</param>
    /// <returns><paramref name="layers"/>, once checked.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">The layer is missing or is not the last one.</exception>
    public static Chain<TLayer> ReentryGuardOutermost<TLayer>(this Chain<TLayer> layers, TLayer reentryGuard)
        where TLayer : class =>
        Outermost(layers, reentryGuard, "so a nested call is refused before it reaches the layers beneath it");

    /// <summary>Says where a layer actually stands in a chain, for the message of an ordering rule it broke.</summary>
    /// <typeparam name="TLayer">The kind of layer.</typeparam>
    /// <param name="layers">The chain that was checked.</param>
    /// <param name="layer">The layer the rule was about.</param>
    /// <returns>"It is layer 3 of 5, counted from the innermost." or "It is not in the stack."</returns>
    private static string Whereabouts<TLayer>(Chain<TLayer> layers, TLayer layer)
        where TLayer : class
    {
        for (var place = 0; place < layers.Links.Count; place++)
        {
            if (ReferenceEquals(layers.Links[place], layer))
            {
                return $"It is {new Ordinal(place, layers.Links.Count).Of("layer")}, counted from the innermost.";
            }
        }

        return "It is not in the stack.";
    }

    /// <summary>Asserts that a layer is the last, outermost one, giving the reason a violation is explained with.</summary>
    /// <typeparam name="TLayer">The type of layer in the chain.</typeparam>
    /// <param name="layers">The stack's layers, innermost first.</param>
    /// <param name="layer">The layer that must be outermost.</param>
    /// <param name="why">What the position is for, finishing the sentence "it must be the outermost layer ...".</param>
    /// <returns><paramref name="layers"/>, once checked.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">The layer is missing or is not the last one.</exception>
    private static Chain<TLayer> Outermost<TLayer>(Chain<TLayer> layers, TLayer layer, string why)
        where TLayer : class
    {
        if (layers is null)
        {
            throw new ArgumentNullException(nameof(layers), "An outermost-layer rule needs a chain to apply to.");
        }

        if (layer is null)
        {
            throw new ArgumentNullException(nameof(layer), "An outermost-layer rule needs the layer that must be outermost.");
        }

        if (!ReferenceEquals(layers.Outermost, layer))
        {
            throw Breach.Of($"{TypeNames.Of(layer)} must be the outermost layer {why}. {Whereabouts(layers, layer)} Stack: {layers.Describe()}.").ToException();
        }

        return layers;
    }

    /// <summary>
    /// Asserts that a validating layer is the innermost, so it judges exactly what reaches the subject
    /// and no layer beneath it can change the value after it was checked.
    /// </summary>
    /// <typeparam name="TLayer">The type of layer in the chain.</typeparam>
    /// <param name="layers">The stack's layers, innermost first.</param>
    /// <param name="validator">The layer that must sit directly around the subject.</param>
    /// <returns><paramref name="layers"/>, once checked.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">The layer is missing or is not the first one.</exception>
    public static Chain<TLayer> ValidatorInnermost<TLayer>(this Chain<TLayer> layers, TLayer validator)
        where TLayer : class
    {
        if (layers is null)
        {
            throw new ArgumentNullException(nameof(layers), "A validator-innermost rule needs a chain to apply to.");
        }

        if (validator is null)
        {
            throw new ArgumentNullException(nameof(validator), "A validator-innermost rule needs the validator layer.");
        }

        if (!ReferenceEquals(layers.Innermost, validator))
        {
            throw Breach.Of($"{TypeNames.Of(validator)} must be the innermost layer so it checks exactly what reaches the subject. {Whereabouts(layers, validator)} Stack: {layers.Describe()}.").ToException();
        }

        return layers;
    }

    /// <summary>
    /// Asserts that several validating layers are the innermost ones, in the order given, so every
    /// check judges exactly what reaches the subject and no other layer sits between two of them
    /// or beneath them. The several-validator form of <see cref="ValidatorInnermost{TLayer}"/>.
    /// </summary>
    /// <typeparam name="TLayer">The type of layer in the chain.</typeparam>
    /// <param name="layers">The stack's layers, innermost first.</param>
    /// <param name="validators">The layers that must be the first ones, innermost first.</param>
    /// <returns><paramref name="layers"/>, once checked.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">The stack does not start with exactly these layers in this order; the message names the one out of place.</exception>
    public static Chain<TLayer> ValidatorsInnermost<TLayer>(this Chain<TLayer> layers, params TLayer[] validators)
        where TLayer : class
    {
        if (layers is null)
        {
            throw new ArgumentNullException(nameof(layers), "A validators-innermost rule needs a chain to apply to.");
        }

        if (validators is null)
        {
            throw new ArgumentNullException(nameof(validators), "A validators-innermost rule needs the validator layers.");
        }

        for (var place = 0; place < validators.Length; place++)
        {
            var found = place < layers.Links.Count ? layers.Links[place] : null;
            if (!ReferenceEquals(found, validators[place]))
            {
                throw Breach.Of($"{Explanations.Of(validators[place])} must be innermost layer {place + 1} so it checks exactly what reaches the subject. {Whereabouts(layers, validators[place])} Stack: {layers.Describe()}.").ToException();
            }
        }

        return layers;
    }

    /// <summary>
    /// Asserts that no kind of layer appears twice, even as two different instances (which the
    /// by-reference repeat check cannot see). A second instance of the same layer wraps the subject
    /// a second time, doubling its checks and, for a guard, making the outer copy see the inner one
    /// as a nested call.
    /// </summary>
    /// <typeparam name="TLayer">The type of layer in the chain.</typeparam>
    /// <param name="layers">The stack's layers, innermost first.</param>
    /// <returns><paramref name="layers"/>, once checked.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="layers"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Two layers are of the same type; the message names the types.</exception>
    public static Chain<TLayer> DistinctLayerTypes<TLayer>(this Chain<TLayer> layers)
        where TLayer : class
    {
        if (layers is null)
        {
            throw new ArgumentNullException(nameof(layers), "A distinct-layer-types rule needs a chain to apply to.");
        }

        var repeated = new Offenders();
        repeated.AddEach(
            layers.Links.GroupBy(layer => layer.GetType()).Where(group => group.Count() > 1).Select(group => group.Key),
            static type => TypeNames.Of(type));
        repeated.Report(() => LayerKindRepeated, "Repeated", () => $"Stack: {layers.Describe()}.");
        return layers.DistinctLayerNames();
    }

    /// <summary>
    /// Requires that no two layers of a stack explain themselves with the same words. A stack's
    /// failures name their layers by explanation, so two layers of different types that both say
    /// "Checked" would make "Stack: Checked &gt; Checked" impossible to read.
    /// </summary>
    /// <typeparam name="TLayer">The type of layer in the chain.</typeparam>
    /// <param name="layers">The stack's layers, innermost first.</param>
    /// <returns><paramref name="layers"/>, once checked.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="layers"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">Two layers share an explanation; the message names it.</exception>
    public static Chain<TLayer> DistinctLayerNames<TLayer>(this Chain<TLayer> layers)
        where TLayer : class
    {
        if (layers is null)
        {
            throw new ArgumentNullException(nameof(layers), "A distinct-layer-names rule needs a chain to apply to.");
        }

        var repeated = new Offenders();
        repeated.AddEach(
            layers.Links.GroupBy(layer => Explanations.Of(layer)).Where(group => group.Count() > 1).Select(group => group.Key),
            static name => name);
        repeated.Report(() => LayerNameRepeated, "Same name", () => $"Stack: {layers.Describe()}.");
        return layers;
    }
}
