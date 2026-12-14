namespace Halcyon.Domain.Generation.Simulations;

/// <summary>
/// A seeded text map of land and sea built from layered value noise: random heights are placed on a coarse grid, smoothly interpolated,
/// and added together at finer and finer scales to give coastlines, islands and mountain ranges. The same seed gives the same map.
/// </summary>
internal sealed class Terrain
{
    /// <summary>The smallest and largest width or height of a map, in characters.</summary>
    public const int LeastSide = 5, MostSide = 200;

    /// <summary>The smallest and largest size, in characters, of the coarsest noise cell (bigger means larger landforms).</summary>
    public const int LeastScale = 2, MostScale = 64;

    /// <summary>The largest share of the map, in percent, that may be sea.</summary>
    public const int MostSea = 90;

    private const string Glyphs = "~-.\"^A*";
    private const int Octaves = 4;

    private readonly double[,] _heights;
    private readonly double _seaLevel;
    private readonly double _lowest;
    private readonly double _highest;

    private Terrain(double[,] heights, int seaPercent)
    {
        _heights = heights;
        var sorted = heights.Cast<double>().Order().ToArray();
        _lowest = sorted[0];
        _highest = sorted[^1];
        _seaLevel = sorted[Math.Min(sorted.Length - 1, sorted.Length * seaPercent / 100)];
    }

    /// <summary>The number of columns.</summary>
    public int Width => _heights.GetLength(0);

    /// <summary>The number of rows.</summary>
    public int Height => _heights.GetLength(1);

    /// <summary>Creates a map.</summary>
    /// <param name="width">Columns, from <see cref="LeastSide" /> to <see cref="MostSide" />.</param>
    /// <param name="height">Rows, from <see cref="LeastSide" /> to <see cref="MostSide" />.</param>
    /// <param name="scale">The size in characters of the coarsest noise cell, from <see cref="LeastScale" /> to <see cref="MostScale" />.</param>
    /// <param name="seaPercent">The share of the map that is under water, 0 to <see cref="MostSea" />.</param>
    /// <param name="seed">Chooses the map; the same seed always gives the same one.</param>
    /// <returns>The map.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An argument is outside its range.</exception>
    public static Terrain Create(int width, int height, int scale, int seaPercent, int seed)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(width, LeastSide);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(width, MostSide);
        ArgumentOutOfRangeException.ThrowIfLessThan(height, LeastSide);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(height, MostSide);
        ArgumentOutOfRangeException.ThrowIfLessThan(scale, LeastScale);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(scale, MostScale);
        ArgumentOutOfRangeException.ThrowIfNegative(seaPercent);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(seaPercent, MostSea);
        var heights = new double[width, height];
        for (var x = 0; x < width; x++)
        {
            for (var y = 0; y < height; y++)
            {
                heights[x, y] = SampleHeight(x, y, scale, seed);
            }
        }

        return new Terrain(heights, seaPercent);
    }

    /// <summary>Gets the glyph at a position: <c>~</c> deep water, <c>-</c> shallows, <c>.</c> sand, <c>"</c> grass, <c>^</c> forest, <c>A</c> mountain, <c>*</c> snow.</summary>
    /// <param name="x">The column, from 0.</param>
    /// <param name="y">The row, from 0.</param>
    /// <returns>The glyph.</returns>
    /// <exception cref="IndexOutOfRangeException">The position is outside the map.</exception>
    public char At(int x, int y)
    {
        var height = _heights[x, y];
        if (height < _seaLevel)
        {
            return height < _lowest + (_seaLevel - _lowest) / 2 ? Glyphs[0] : Glyphs[1];
        }

        var land = _highest == _seaLevel ? 0 : (height - _seaLevel) / (_highest - _seaLevel);
        return land switch
        {
            < 0.1 => Glyphs[2],
            < 0.45 => Glyphs[3],
            < 0.75 => Glyphs[4],
            < 0.92 => Glyphs[5],
            _ => Glyphs[6],
        };
    }

    /// <summary>Draws the map.</summary>
    /// <returns>The rows, joined by <c>\n</c>.</returns>
    public string Render() =>
        string.Join('\n', Enumerable.Range(0, Height).Select(y => new string(Enumerable.Range(0, Width).Select(x => At(x, y)).ToArray())));

    private static double SampleHeight(int x, int y, int scale, int seed)
    {
        double total = 0, weight = 1, sum = 0;
        var cell = (double)scale;
        for (var octave = 0; octave < Octaves; octave++)
        {
            total += weight * Noise(x / cell, y / cell, seed + octave * 7919);
            sum += weight;
            weight /= 2;
            cell = Math.Max(1, cell / 2);
        }

        return total / sum;
    }

    private static double Noise(double x, double y, int seed)
    {
        var x0 = (int)Math.Floor(x);
        var y0 = (int)Math.Floor(y);
        var fx = Smooth(x - x0);
        var fy = Smooth(y - y0);
        var top = Lerp(Lattice(x0, y0, seed), Lattice(x0 + 1, y0, seed), fx);
        var bottom = Lerp(Lattice(x0, y0 + 1, seed), Lattice(x0 + 1, y0 + 1, seed), fx);
        return Lerp(top, bottom, fy);
    }

    private static double Lattice(int x, int y, int seed)
    {
        unchecked
        {
            var hash = (uint)(x * 374761393 + y * 668265263 + seed * 1274126177);
            hash = (hash ^ (hash >> 13)) * 1274126177;
            hash ^= hash >> 16;
            return hash / (double)uint.MaxValue;
        }
    }

    private static double Smooth(double t) => t * t * (3 - 2 * t);

    private static double Lerp(double a, double b, double t) => a + (b - a) * t;
}
