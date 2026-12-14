using Halcyon.Composition.Cli.Options;
using Halcyon.Domain;
using Halcyon.Domain.Addressing;
using Halcyon.Output.Formatting;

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

        var recipients = greetings.Select(greeting => greeting.Recipient.ToString()).ToArray();
        foreach (var (option, named) in presentation.Personal.Named())
        {
            var absent = new PersonalRules<bool>(named.Select(key => KeyValuePair.Create(key, true))).Unmatched(recipients).FirstOrDefault();
            if (absent is not null)
            {
                problem = $"{option} names '{absent}', who is not being greeted.";
                return false;
            }
        }

        if (!TryFillBanner(values, CommandLine.HeaderOption, greetings, delivery, out var header, out problem)
            || !TryFillBanner(values, CommandLine.FooterOption, greetings, delivery, out var footer, out problem))
        {
            return false;
        }

        if (!RoundOrderOption.TryRead(values, out var roundOrder, out problem)
            || !TryFillRoundLines(values, CommandLine.RoundHeaderOption, greetings, delivery, out var roundHeaders, out problem)
            || !TryFillRoundLines(values, CommandLine.RoundFooterOption, greetings, delivery, out var roundFooters, out problem)
            || !TryFillRoundLines(values, CommandLine.RoundDividerOption, greetings, delivery, out var roundDividers, out problem))
        {
            return false;
        }

        request = new GreetingRequest(greetings, presentation, delivery.Times, delivery.Target, delivery.Numbering, values.ContainsKey(CommandLine.DryRunOption))
        {
            Summary = values.ContainsKey(CommandLine.SummaryOption),
            Check = values.ContainsKey(CommandLine.CheckOption),
            RoundGap = delivery.RoundGap,
            Numbers = delivery.Numbers,
            ToStandardError = delivery.ToStandardError,
            Header = header,
            Footer = footer,
            RoundHeaders = roundHeaders,
            RoundFooters = roundFooters,
            RoundDividers = roundDividers,
            RoundOrder = roundOrder,
        };
        return true;
    }

    /// <summary>Fills in the placeholders of a per-round line (the round header or footer) once for every round.</summary>
    private static bool TryFillRoundLines(IReadOnlyDictionary<string, string> values, string option, IReadOnlyList<Greeting> greetings, Delivery delivery, out IReadOnlyList<string> lines, out string? problem)
    {
        problem = null;
        lines = [];
        if (!values.TryGetValue(option, out var typed))
        {
            return true;
        }

        var names = greetings.Select(greeting => greeting.Recipient.ToString()).ToArray();
        var filled = new List<string>();
        for (var round = 1; round <= delivery.Times; round++)
        {
            if (!BannerText.TryFill(typed, new BannerText.Facts(greetings.Count, delivery.Times, names[0], names[^1], names, round), out var line, out var reason))
            {
                problem = $"{option} cannot be used: {reason}";
                return false;
            }

            filled.Add(line);
        }

        lines = filled;
        return true;
    }

    /// <summary>Fills in the counting placeholders of a header or footer.</summary>
    private static bool TryFillBanner(IReadOnlyDictionary<string, string> values, string option, IReadOnlyList<Greeting> greetings, Delivery delivery, out string? banner, out string? problem)
    {
        problem = null;
        banner = null;
        if (!values.TryGetValue(option, out var typed))
        {
            return true;
        }

        if (!BannerText.TryFill(typed, new BannerText.Facts(greetings.Count, delivery.Times, greetings[0].Recipient.ToString(), greetings[^1].Recipient.ToString(), greetings.Select(greeting => greeting.Recipient.ToString()).ToArray()), out var filled, out var reason))
        {
            problem = $"{option} cannot be used: {reason}";
            return false;
        }

        banner = filled;
        return true;
    }
}
