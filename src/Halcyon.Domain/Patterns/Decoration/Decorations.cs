using Halcyon.Domain.Patterns.Guarding;
using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Text;

namespace Halcyon.Domain.Patterns.Decoration;

/// <summary>
/// Questions about a stack of decorators once it is built, asked of the outermost object alone: what
/// does it wrap, all the way down, and does it still contain a given object. Written once here
/// because assembly checks and failure messages for every role (sinks, writers, renderers, ...) need
/// the same walk, and a walk that is repeated is a walk that is bounded differently each time.
/// </summary>
internal static class Decorations
{
    /// <summary>The most decorators the walk looks through, so a loop of wrappers cannot hang it.</summary>
    public const int MostNesting = 16;

    /// <summary>Lists an object and everything it wraps, outermost first.</summary>
    /// <param name="subject">The outermost object.</param>
    /// <returns>
    /// <paramref name="subject"/>, then what it wraps, then what that wraps, and so on until an object that is not a
    /// decorator or <see cref="MostNesting"/> objects have been listed.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="subject"/> is <see langword="null"/>.</exception>
    public static IReadOnlyList<object> Through(object subject)
    {
        if (subject is null)
        {
            throw new ArgumentNullException(nameof(subject), "Tracing the decorators around a subject needs the subject, and 'subject' was null.");
        }
        var seen = new List<object> { subject };
        while (seen.Count < MostNesting && seen[^1] is IWrapping wrapping)
        {
            seen.Add(wrapping.Wrapped);
        }

        return seen;
    }

    /// <summary>Says whether an outer object is, or wraps at any depth, a given object.</summary>
    /// <param name="outer">The outermost object.</param>
    /// <param name="target">The object to look for, by identity.</param>
    /// <returns><see langword="true"/> when <paramref name="target"/> is among <see cref="Through"/> of <paramref name="outer"/>.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static bool Reaches(object outer, object target)
    {
        if (target is null)
        {
            throw new ArgumentNullException(nameof(target), "Looking for a layer in a decorator chain needs the layer, and 'target' was null.");
        }
        return Through(outer).Any(layer => ReferenceEquals(layer, target));
    }

    /// <summary>Names a stack of decorators for a message.</summary>
    /// <param name="subject">The outermost object.</param>
    /// <returns>
    /// The readable type names, outermost first, joined with " > "; a run of the same type is written once with a
    /// count ("Guard ×3"), and "…" ends the list when it was cut at <see cref="MostNesting"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="subject"/> is <see langword="null"/>.</exception>
    public static string Describe(object subject)
    {
        var layers = Through(subject);
        var runs = new List<(string Name, int Count)>();
        foreach (var name in layers.Select(TypeNames.Of))
        {
            if (runs.Count > 0 && runs[^1].Name == name)
            {
                runs[^1] = (name, runs[^1].Count + 1);
            }
            else
            {
                runs.Add((name, 1));
            }
        }

        var text = string.Join(" > ", runs.Select(run => run.Count == 1 ? run.Name : $"{run.Name} ×{run.Count}"));
        return layers.Count == MostNesting && layers[^1] is IWrapping ? $"{text} > …" : text;
    }

    /// <summary>The most decorators <see cref="Blame"/> names one by one; more are counted instead, to keep the message short.</summary>
    private const int MostNamedSuspects = 3;

    /// <summary>
    /// Makes the breach of a checking decorator whose inner object handed back nothing: names the inner
    /// object, says what it failed to give, and blames either it or a decorator above it. Every checking
    /// decorator used to assemble this sentence itself.
    /// </summary>
    /// <param name="role">What kind of object the decorator checks, as it reads after "The" ("greeting source").</param>
    /// <param name="inner">The object that handed back nothing; also the bottom of the stack that is blamed.</param>
    /// <param name="verb">What the inner object was supposed to do, in the past tense ("returned", "created").</param>
    /// <param name="product">What it was supposed to give ("greeting").</param>
    /// <param name="history">Where the failure fell in the decorator's life, as <see cref="Requests.RequestHistory"/> words it; may be empty.</param>
    /// <param name="detail">Anything that follows the missing product in the first sentence ("for a Foo result"); trimmed, and a trailing full stop is dropped; empty if nothing does.</param>
    /// <param name="dropped">What a decorator above may have dropped, if that is not the product itself ("code" for an "exit code"); defaults to <paramref name="product"/>.</param>
    /// <returns>A breach that reads "The greeting source X returned no greeting. Either X, the innermost, returned nothing or ... dropped the greeting."</returns>
    /// <exception cref="ArgumentNullException">Any argument but <paramref name="detail"/> and <paramref name="dropped"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Any of the sentence parts is blank.</exception>
    public static Breach Emptied(string role, object inner, string verb, string product, string history, string detail = "", string? dropped = null)
    {
        Presence.NotBlank(role, "The role of a checked object");
        Presence.NotBlank(verb, "What the checked object was supposed to do");
        Presence.NotBlank(product, "What the checked object was supposed to give");
        if (inner is null)
        {
            throw new ArgumentNullException(nameof(inner), $"A breach about the {role} having given nothing needs the object that gave it, and 'inner' was null.");
        }

        if (history is null)
        {
            throw new ArgumentNullException(nameof(history), $"A breach about the {role} having given nothing needs where it fell, and 'history' was null (use an empty string for none).");
        }

        var lost = string.IsNullOrWhiteSpace(dropped) ? product : dropped.Trim();
        var more = string.IsNullOrWhiteSpace(detail) ? string.Empty : $" {detail.Trim()}";
        if (more.EndsWith('.'))
        {
            more = more.TrimEnd('.');
        }

        return Breach.Of($"The {role} {Describe(inner)} {verb} no {product}{more}. {Blame(inner, $"{verb} nothing", $"dropped the {lost}")}{history}");
    }

    /// <summary>
    /// Says who to suspect when something at the bottom of a decorator stack went missing: the innermost object itself, or
    /// a decorator that sits above it. One place words that for every checking decorator, so each reads the same way.
    /// </summary>
    /// <param name="subject">The outermost object of the stack that was found wanting.</param>
    /// <param name="itDid">What the innermost object may have done wrong, as a past-tense phrase ("returned nothing").</param>
    /// <param name="theyDid">What a decorator above it may have done wrong, as a past-tense phrase ("dropped the code").</param>
    /// <returns>
    /// "It returned nothing itself." for a lone object; otherwise "Either X, the innermost, returned nothing or the decorator Y
    /// dropped the code." (one decorator above), "...or one of the decorators Y, Z dropped the code." (up to <see cref="MostNamedSuspects"/>,
    /// outermost first) or "...or one of the N decorators around it (outermost Y) dropped the code."
    /// </returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null"/>.</exception>
    public static string Blame(object subject, string itDid, string theyDid)
    {
        if (itDid is null)
        {
            throw new ArgumentNullException(nameof(itDid), "Blaming a decorator chain needs what the subject did, and 'itDid' was null.");
        }
        if (theyDid is null)
        {
            throw new ArgumentNullException(nameof(theyDid), "Blaming a decorator chain needs what the layers beneath did, and 'theyDid' was null.");
        }
        var layers = Through(subject);
        if (layers.Count == 1)
        {
            return $"It {itDid} itself.";
        }

        var around = layers.Count - 1;
        var suspects = around switch
        {
            1 => $"the decorator {TypeNames.Of(layers[0])}",
            <= MostNamedSuspects => $"one of the decorators {string.Join(", ", layers.Take(around).Select(TypeNames.Of))}",
            _ => $"one of the {around} decorators around it (outermost {TypeNames.Of(layers[0])})",
        };
        return $"Either {TypeNames.Of(layers[^1])}, the innermost, {itDid} or {suspects} {theyDid}.";
    }

    /// <summary>
    /// Says whether what a layer or factory returned still contains what it was given: it is the same object, or a
    /// decorator (possibly under further decorators it added) that wraps it. Anything else means the maker replaced the
    /// subject, silently dropping every decorator applied before it.
    /// </summary>
    /// <param name="made">What was returned.</param>
    /// <param name="given">What was handed over.</param>
    /// <returns>
    /// <see langword="false"/> only when <paramref name="made"/> is a decorator whose wrapped objects never reach
    /// <paramref name="given"/>; a result that is not a decorator at all is not judged, since a maker may legitimately
    /// produce a different kind of object.
    /// </returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static bool Keeps(object made, object given)
    {
        if (made is null)
        {
            throw new ArgumentNullException(nameof(made), "Checking a decorator kept its input needs what it made, and 'made' was null.");
        }
        if (given is null)
        {
            throw new ArgumentNullException(nameof(given), "Checking a decorator kept its input needs what it was given, and 'given' was null.");
        }
        return made is not IWrapping || Reaches(made, given);
    }

    /// <summary>Builds the failure for a maker that did not keep what it was given.</summary>
    /// <param name="maker">Who made the result, such as "Layer 2 of 4 (Name)".</param>
    /// <param name="made">What was returned.</param>
    /// <param name="given">What was handed over.</param>
    /// <param name="context">Anything to add after the sentence, such as the stack; may be empty.</param>
    /// <returns>An exception saying what the maker returned, what it was given, and the context.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static InvalidOperationException Lost(string maker, object made, object given, string context)
    {
        if (maker is null)
        {
            throw new ArgumentNullException(nameof(maker), "Reporting a lost decorator needs the maker's name, and 'maker' was null.");
        }
        if (made is null)
        {
            throw new ArgumentNullException(nameof(made), "Reporting a lost decorator needs what the maker returned, and 'made' was null.");
        }
        if (given is null)
        {
            throw new ArgumentNullException(nameof(given), "Reporting a lost decorator needs what the maker was given, and 'given' was null.");
        }
        if (context is null)
        {
            throw new ArgumentNullException(nameof(context), "Reporting a lost decorator needs its context (empty if none), and 'context' was null.");
        }
        var tail = context.Length == 0 ? string.Empty : $" {context}";
        return Breach.Of($"{maker} returned a {Describe(made)} that does not wrap what it was given, a {Describe(given)}.{tail}").ToException();
    }
}
