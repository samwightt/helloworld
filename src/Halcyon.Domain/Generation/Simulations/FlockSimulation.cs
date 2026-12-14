namespace Halcyon.Domain.Generation.Simulations;

/// <summary>A flock of "boids" on a wrapping (toroidal) field, each steering by three local rules: separate from close neighbours, align with their heading and move towards their centre.</summary>
internal sealed class FlockSimulation
{
    /// <summary>The fewest boids.</summary>
    public const int LeastBoids = 2;

    /// <summary>The most boids.</summary>
    public const int MostBoids = 400;

    /// <summary>The smallest side of the field.</summary>
    public const int LeastSide = 10;

    /// <summary>The largest side of the field.</summary>
    public const int MostSide = 200;

    /// <summary>The most steps that may be simulated.</summary>
    public const int MostSteps = 5000;

    /// <summary>The fixed speed of every boid, in cells per step.</summary>
    public const double Speed = 0.6;

    private const double Vision = 8;
    private const double Crowding = 2;
    private const double Turn = 0.25;

    private readonly double[] x;
    private readonly double[] y;
    private readonly double[] heading;

    private FlockSimulation(int width, int height, double[] x, double[] y, double[] heading)
    {
        (Width, Height) = (width, height);
        (this.x, this.y, this.heading) = (x, y, heading);
    }

    /// <summary>Gets the field's width.</summary>
    public int Width { get; }

    /// <summary>Gets the field's height.</summary>
    public int Height { get; }

    /// <summary>Gets how many boids there are.</summary>
    public int Count => x.Length;

    /// <summary>Gets the boids' positions, as (column, row) with fractions.</summary>
    public IReadOnlyList<(double X, double Y)> Positions => [.. x.Zip(y)];

    /// <summary>Gets how aligned the flock is, from about 0 (everyone heading differently) to 1 (all heading the same way): the length of the average heading vector.</summary>
    public double Order => Math.Sqrt(Math.Pow(heading.Sum(Math.Cos), 2) + Math.Pow(heading.Sum(Math.Sin), 2)) / Count;

    /// <summary>Scatters a flock at random places with random headings.</summary>
    /// <param name="boids">How many boids, <see cref="LeastBoids" /> to <see cref="MostBoids" />.</param>
    /// <param name="width">The field's width.</param>
    /// <param name="height">The field's height.</param>
    /// <param name="random">The source of positions and headings.</param>
    /// <returns>The flock at time zero.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An argument is out of range.</exception>
    public static FlockSimulation Scatter(int boids, int width, int height, Random random)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(boids, LeastBoids);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(boids, MostBoids);
        ArgumentOutOfRangeException.ThrowIfLessThan(width, LeastSide);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(width, MostSide);
        ArgumentOutOfRangeException.ThrowIfLessThan(height, LeastSide);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(height, MostSide);
        return new FlockSimulation(
            width,
            height,
            [.. Enumerable.Range(0, boids).Select(_ => random.NextDouble() * width)],
            [.. Enumerable.Range(0, boids).Select(_ => random.NextDouble() * height)],
            [.. Enumerable.Range(0, boids).Select(_ => random.NextDouble() * 2 * Math.PI)]);
    }

    /// <summary>Moves every boid forward by the given number of steps.</summary>
    /// <param name="steps">How many steps, 0 to <see cref="MostSteps" />.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="steps" /> is out of range.</exception>
    public void Advance(int steps)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(steps);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(steps, MostSteps);
        for (var step = 0; step < steps; step++)
        {
            var next = new double[Count];
            for (var i = 0; i < Count; i++)
            {
                next[i] = Steer(i);
            }

            for (var i = 0; i < Count; i++)
            {
                heading[i] = next[i];
                x[i] = Wrap(x[i] + Speed * Math.Cos(heading[i]), Width);
                y[i] = Wrap(y[i] + Speed * Math.Sin(heading[i]), Height);
            }
        }
    }

    /// <summary>Draws the flock, each boid as an arrow-like letter for its heading (<c>&gt;</c>, <c>v</c>, <c>&lt;</c> or <c>^</c>), or <c>#</c> where several share a cell.</summary>
    /// <returns>One line per row.</returns>
    public IReadOnlyList<string> Render()
    {
        var grid = Enumerable.Range(0, Height).Select(_ => Enumerable.Repeat(' ', Width).ToArray()).ToArray();
        for (var i = 0; i < Count; i++)
        {
            var (column, row) = (Math.Min(Width - 1, (int)x[i]), Math.Min(Height - 1, (int)y[i]));
            grid[row][column] = grid[row][column] == ' ' ? Arrow(heading[i]) : '#';
        }

        return [.. grid.Select(line => new string(line).TrimEnd())];
    }

    private static char Arrow(double angle)
    {
        var quarter = (int)Math.Round(Wrap(angle, 2 * Math.PI) / (Math.PI / 2)) % 4;
        return ">v<^"[quarter];
    }

    private static double Wrap(double value, double size) => ((value % size) + size) % size;

    private static double Shortest(double from, double to, int size)
    {
        var delta = to - from;
        return delta > size / 2.0 ? delta - size : delta < -size / 2.0 ? delta + size : delta;
    }

    private double Steer(int self)
    {
        double sinSum = 0, cosSum = 0, awayX = 0, awayY = 0, towardX = 0, towardY = 0;
        var neighbours = 0;
        for (var other = 0; other < Count; other++)
        {
            if (other == self)
            {
                continue;
            }

            double dx = Shortest(x[self], x[other], Width), dy = Shortest(y[self], y[other], Height);
            var distance = Math.Sqrt(dx * dx + dy * dy);
            if (distance > Vision)
            {
                continue;
            }

            neighbours++;
            sinSum += Math.Sin(heading[other]);
            cosSum += Math.Cos(heading[other]);
            towardX += dx;
            towardY += dy;
            if (distance < Crowding && distance > 0)
            {
                awayX -= dx / distance;
                awayY -= dy / distance;
            }
        }

        if (neighbours == 0)
        {
            return heading[self];
        }

        var desiredX = cosSum / neighbours + 0.3 * towardX / neighbours + 2 * awayX;
        var desiredY = sinSum / neighbours + 0.3 * towardY / neighbours + 2 * awayY;
        if (desiredX == 0 && desiredY == 0)
        {
            return heading[self];
        }

        var difference = Math.Atan2(desiredY, desiredX) - heading[self];
        difference = Math.Atan2(Math.Sin(difference), Math.Cos(difference));
        return heading[self] + Turn * difference;
    }
}
