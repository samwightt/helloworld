using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Charts;
using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Composition.Subcommands.Generators.Simulations;

/// <summary><c>halcyon queue</c>: simulates a queue with random arrivals and service times and compares the measured wait with the exact formula.</summary>
internal sealed class QueueSubcommand : OptionsSubcommand<(double Arrival, double Service, int Servers, int Customers, int Seed)>
{
    private const string Arrival = "--arrival";
    private const string Service = "--service";
    private const string Servers = "--servers";
    private const string Customers = "--customers";
    private const string Seed = "--seed";

    /// <inheritdoc />
    public override string Name => "queue";

    /// <inheritdoc />
    public override string Summary => "Simulate a shop queue (random arrivals, random service, any number of tills) and compare with queueing theory.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon queue [{Arrival} <rate>] [{Service} <rate>] [{Servers} <n>] [{Customers} <n>] [{Seed} <n>]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Arrival, Service, Servers, Customers, Seed];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (double Arrival, double Service, int Servers, int Customers, int Seed) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedDouble(Arrival, 0.001, 1000, 0.8, out var arrival, out problem)
            || !parsed.TryGetBoundedDouble(Service, 0.001, 1000, 1, out var service, out problem)
            || !parsed.TryGetBoundedNumber(Servers, 1, QueueSimulation.MostServers, 1, out var servers, out problem)
            || !parsed.TryGetBoundedNumber(Customers, QueueSimulation.LeastCustomers, QueueSimulation.MostCustomers, 5000, out var customers, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem))
        {
            return false;
        }

        options = (arrival, service, servers, customers, seed);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((double Arrival, double Service, int Servers, int Customers, int Seed) options, SubcommandIo io)
    {
        var report = QueueSimulation.Run(options.Arrival, options.Service, options.Servers, options.Customers, new Random(options.Seed));
        var theory = QueueSimulation.TheoreticalWait(options.Arrival, options.Service, options.Servers);
        io.Out.WriteLine("queue length: " + TextChart.Sparkline([.. report.QueueLengths.Select(length => new DataPoint(string.Empty, length))]));
        io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{options.Customers} customers, {options.Servers} server(s), arrivals {options.Arrival:0.###}/unit, service {options.Service:0.###}/unit each"));
        io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"mean wait {report.MeanWait:0.###} (theory {(theory is { } wait ? wait.ToString("0.###", CultureInfo.InvariantCulture) : "unbounded: arrivals outpace service")}), mean time in system {report.MeanTimeInSystem:0.###}"));
        io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"servers busy {report.Utilisation * 100:0}% of the time, longest queue {report.LongestQueue}"));
        return ExitCode.Success;
    }
}
