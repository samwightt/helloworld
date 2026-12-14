namespace Halcyon.Domain.Generation.Simulations;

/// <summary>What a queueing run measured.</summary>
/// <param name="MeanWait">The average time a customer waited before service began.</param>
/// <param name="MeanTimeInSystem">The average time from arrival to leaving.</param>
/// <param name="Utilisation">The share of the servers' time spent serving, from 0 to 1.</param>
/// <param name="LongestQueue">The most customers ever waiting at once.</param>
/// <param name="QueueLengths">The number waiting at evenly spaced moments across the arrivals.</param>
internal sealed record QueueReport(double MeanWait, double MeanTimeInSystem, double Utilisation, int LongestQueue, IReadOnlyList<int> QueueLengths);

/// <summary>A first-come first-served queue with Poisson arrivals, exponential service and one or more servers (M/M/c), simulated customer by customer and compared with the exact Erlang C result.</summary>
internal static class QueueSimulation
{
    /// <summary>The most servers.</summary>
    public const int MostServers = 50;

    /// <summary>The fewest customers in a run.</summary>
    public const int LeastCustomers = 10;

    /// <summary>The most customers in a run.</summary>
    public const int MostCustomers = 200_000;

    /// <summary>The number of moments at which the queue length is sampled.</summary>
    public const int Samples = 60;

    /// <summary>Simulates a run.</summary>
    /// <param name="arrivalRate">The mean arrivals per time unit; positive.</param>
    /// <param name="serviceRate">The mean customers one server finishes per time unit; positive.</param>
    /// <param name="servers">The number of servers, from 1 to <see cref="MostServers" />.</param>
    /// <param name="customers">The customers to serve, from <see cref="LeastCustomers" /> to <see cref="MostCustomers" />.</param>
    /// <param name="random">The source of randomness.</param>
    /// <returns>What the run measured.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An argument is out of range.</exception>
    public static QueueReport Run(double arrivalRate, double serviceRate, int servers, int customers, Random random)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(arrivalRate, 0);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(serviceRate, 0);
        ArgumentOutOfRangeException.ThrowIfLessThan(servers, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(servers, MostServers);
        ArgumentOutOfRangeException.ThrowIfLessThan(customers, LeastCustomers);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(customers, MostCustomers);
        ArgumentNullException.ThrowIfNull(random);
        var free = new PriorityQueue<double, double>();
        for (var i = 0; i < servers; i++)
        {
            free.Enqueue(0, 0);
        }

        var arrivals = new double[customers];
        var starts = new double[customers];
        double clock = 0, totalWait = 0, totalService = 0, lastFinish = 0, totalSojourn = 0;
        for (var i = 0; i < customers; i++)
        {
            clock += Exponential(random, arrivalRate);
            var service = Exponential(random, serviceRate);
            var start = Math.Max(clock, free.Dequeue());
            var finish = start + service;
            free.Enqueue(finish, finish);
            arrivals[i] = clock;
            starts[i] = start;
            totalWait += start - clock;
            totalSojourn += finish - clock;
            totalService += service;
            lastFinish = Math.Max(lastFinish, finish);
        }

        var lengths = new int[Samples];
        for (var s = 0; s < Samples; s++)
        {
            var moment = arrivals[^1] * (s + 1) / Samples;
            lengths[s] = Math.Max(0, CountUpTo(arrivals, moment) - CountUpTo(starts, moment));
        }

        var longest = 0;
        for (int i = 0, begun = 0; i < customers; i++)
        {
            while (begun < customers && starts[begun] <= arrivals[i])
            {
                begun++;
            }

            longest = Math.Max(longest, i + 1 - begun);
        }

        return new QueueReport(totalWait / customers, totalSojourn / customers, totalService / (servers * lastFinish), longest, lengths);
    }

    /// <summary>Gives the exact mean wait in the queue (Erlang C).</summary>
    /// <param name="arrivalRate">The mean arrivals per time unit; positive.</param>
    /// <param name="serviceRate">The mean service completions per server per time unit; positive.</param>
    /// <param name="servers">The number of servers, at least 1.</param>
    /// <returns>The theoretical mean wait, or <see langword="null" /> when arrivals outpace the servers and the queue grows without bound.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An argument is not positive.</exception>
    public static double? TheoreticalWait(double arrivalRate, double serviceRate, int servers)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(arrivalRate, 0);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(serviceRate, 0);
        ArgumentOutOfRangeException.ThrowIfLessThan(servers, 1);
        var load = arrivalRate / serviceRate;
        if (load >= servers)
        {
            return null;
        }

        double sum = 0, term = 1;
        for (var k = 0; k < servers; k++)
        {
            sum += term;
            term *= load / (k + 1);
        }

        var waiting = term / (1 - (load / servers));
        return waiting / (sum + waiting) / ((servers * serviceRate) - arrivalRate);
    }

    private static double Exponential(Random random, double rate) => -Math.Log(1 - random.NextDouble()) / rate;

    private static int CountUpTo(double[] sorted, double moment)
    {
        int low = 0, high = sorted.Length;
        while (low < high)
        {
            var middle = (low + high) / 2;
            if (sorted[middle] <= moment)
            {
                low = middle + 1;
            }
            else
            {
                high = middle;
            }
        }

        return low;
    }
}
