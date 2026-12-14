namespace Halcyon.Composition.Cli.Assembly;

/// <summary>Assembles the whole <see cref="GreetingRequest"/> from the scanned options by asking each part of the request's assemblies in turn: what is said, how a line looks, and how the lines are delivered.</summary>
internal static class RequestAssembly
{
    /// <summary>Reads the request from the scanned values.</summary>
    /// <param name="values">The scanned option values.</param>
    /// <param name="request">The request, when every option is valid.</param>
    /// <param name="problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when the options make a valid request.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="values"/> is <see langword="null"/>.</exception>
    public static bool TryRead(IReadOnlyDictionary<string, string> values, out GreetingRequest? request, out string? problem)
    {
        ArgumentNullException.ThrowIfNull(values);

        request = null;
        if (!PresentationAssembly.TryRead(values, out var presentation, out problem)
            || !GreetingAssembly.TryRead(values, out var greetings, out problem)
            || !Delivery.TryRead(values, out var delivery, out problem))
        {
            return false;
        }

        request = new GreetingRequest(greetings, presentation, delivery.Times, delivery.Target, delivery.Numbering, values.ContainsKey(CommandLine.DryRunOption))
        {
            Summary = values.ContainsKey(CommandLine.SummaryOption),
            Check = values.ContainsKey(CommandLine.CheckOption),
            RoundGap = delivery.RoundGap,
            NumberFrom = delivery.NumberFrom,
            ToStandardError = delivery.ToStandardError,
            Header = delivery.Header,
            Footer = delivery.Footer,
        };
        return true;
    }
}
