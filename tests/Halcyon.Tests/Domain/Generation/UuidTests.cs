using System.Text.RegularExpressions;
using Halcyon.Domain.Generation;

namespace Halcyon.Tests.Domain.Generation;

public class UuidTests
{
    [Fact]
    public void Version4HasTheVersionAndVariantBits()
    {
        var random = new Random(1);

        for (var i = 0; i < 100; i++)
        {
            var bytes = Uuid.Version4(random);

            Assert.Equal(4, bytes[6] >> 4);
            Assert.Equal(0b10, bytes[8] >> 6);
        }
    }

    [Fact]
    public void Version4IsReproducibleAndVaries()
    {
        Assert.Equal(Uuid.Version4(new Random(3)), Uuid.Version4(new Random(3)));
        Assert.NotEqual(Uuid.Version4(new Random(3)), Uuid.Version4(new Random(4)));
    }

    [Fact]
    public void Version7StartsWithTheMillisecondTimestamp()
    {
        var moment = DateTimeOffset.FromUnixTimeMilliseconds(0x0123_4567_89AB);
        var bytes = Uuid.Version7(moment, new Random(1));

        Assert.Equal([0x01, 0x23, 0x45, 0x67, 0x89, 0xAB], bytes[..6]);
        Assert.Equal(7, bytes[6] >> 4);
        Assert.Equal(0b10, bytes[8] >> 6);
    }

    [Fact]
    public void Version7SortsByTime()
    {
        var random = new Random(1);
        var earlier = Uuid.Format(Uuid.Version7(DateTimeOffset.FromUnixTimeMilliseconds(1_700_000_000_000), random), false, true);
        var later = Uuid.Format(Uuid.Version7(DateTimeOffset.FromUnixTimeMilliseconds(1_700_000_000_001), random), false, true);

        Assert.True(string.CompareOrdinal(earlier, later) < 0);
    }

    [Fact]
    public void Version7AcceptsTheLatestDate() =>
        Assert.Equal(7, Uuid.Version7(DateTimeOffset.MaxValue, new Random(1))[6] >> 4);

    [Fact]
    public void FormatWritesGroupedLowerCaseByDefault()
    {
        var bytes = Enumerable.Range(0, 16).Select(i => (byte)(i * 17)).ToArray();

        Assert.Equal("00112233-4455-6677-8899-aabbccddeeff", Uuid.Format(bytes, false, true));
        Assert.Equal("00112233-4455-6677-8899-AABBCCDDEEFF", Uuid.Format(bytes, true, true));
        Assert.Equal("00112233445566778899aabbccddeeff", Uuid.Format(bytes, false, false));
    }

    [Fact]
    public void FormattedVersion4MatchesTheStandardShape() =>
        Assert.Matches(new Regex("^[0-9a-f]{8}-[0-9a-f]{4}-4[0-9a-f]{3}-[89ab][0-9a-f]{3}-[0-9a-f]{12}$"), Uuid.Format(Uuid.Version4(new Random(9)), false, true));

    [Fact]
    public void BadArgumentsAreRefused()
    {
        Assert.Throws<ArgumentNullException>(() => Uuid.Version4(null!));
        Assert.Throws<ArgumentNullException>(() => Uuid.Version7(DateTimeOffset.UnixEpoch, null!));
        Assert.Throws<ArgumentOutOfRangeException>(() => Uuid.Version7(DateTimeOffset.UnixEpoch.AddMilliseconds(-1), new Random(1)));
        Assert.Throws<ArgumentNullException>(() => Uuid.Format(null!, false, true));
        Assert.Throws<ArgumentException>(() => Uuid.Format(new byte[15], false, true));
    }
}
