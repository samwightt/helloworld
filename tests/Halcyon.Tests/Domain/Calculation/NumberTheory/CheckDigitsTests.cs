using Halcyon.Domain.Calculation.NumberTheory;

namespace Halcyon.Tests.Domain.Calculation.NumberTheory;

public class CheckDigitsTests
{
    [Theory]
    [InlineData((int)CheckScheme.Luhn, "7992739871", '3')]
    [InlineData((int)CheckScheme.Luhn, "411111111111111", '1')]
    [InlineData((int)CheckScheme.Isbn13, "978030640615", '7')]
    [InlineData((int)CheckScheme.Isbn13, "400638133393", '1')]
    [InlineData((int)CheckScheme.Isbn10, "043942089", 'X')]
    [InlineData((int)CheckScheme.Isbn10, "030640615", '2')]
    [InlineData((int)CheckScheme.Verhoeff, "236", '3')]
    [InlineData((int)CheckScheme.Damm, "572", '4')]
    public void KnownCheckDigits(int scheme, string payload, char expected) => Assert.Equal(expected, CheckDigits.Compute((CheckScheme)scheme, payload));

    [Theory]
    [InlineData((int)CheckScheme.Luhn, "79927398713", true)]
    [InlineData((int)CheckScheme.Luhn, "79927398710", false)]
    [InlineData((int)CheckScheme.Isbn10, "043942089X", true)]
    [InlineData((int)CheckScheme.Isbn10, "043942089x", true)]
    [InlineData((int)CheckScheme.Isbn13, "9780306406157", true)]
    [InlineData((int)CheckScheme.Verhoeff, "2363", true)]
    [InlineData((int)CheckScheme.Damm, "5724", true)]
    [InlineData((int)CheckScheme.Damm, "5727", false)]
    public void Validation(int scheme, string full, bool expected) => Assert.Equal(expected, CheckDigits.IsValid((CheckScheme)scheme, full));

    [Theory]
    [InlineData((int)CheckScheme.Luhn)]
    [InlineData((int)CheckScheme.Verhoeff)]
    [InlineData((int)CheckScheme.Damm)]
    public void EveryAdjacentSwapAndSingleDigitErrorIsCaughtByTheStrongSchemesAndLuhnCatchesSingles(int scheme)
    {
        var kind = (CheckScheme)scheme;
        var payload = "8472910356";
        var full = payload + CheckDigits.Compute(kind, payload);
        Assert.True(CheckDigits.IsValid(kind, full));
        for (var index = 0; index < payload.Length; index++)
        {
            foreach (var digit in "0123456789".Where(d => d != payload[index]))
            {
                Assert.False(CheckDigits.IsValid(kind, string.Concat(full.AsSpan(0, index), digit.ToString(), full.AsSpan(index + 1))));
            }

            if (kind != CheckScheme.Luhn && index < full.Length - 1 && full[index] != full[index + 1])
            {
                var chars = full.ToCharArray();
                (chars[index], chars[index + 1]) = (chars[index + 1], chars[index]);
                Assert.False(CheckDigits.IsValid(kind, new string(chars)));
            }
        }
    }

    [Fact]
    public void ComputedDigitsAlwaysValidateAcrossRandomNumbers()
    {
        var random = new Random(3);
        foreach (var scheme in new[] { CheckScheme.Luhn, CheckScheme.Verhoeff, CheckScheme.Damm })
        {
            for (var round = 0; round < 200; round++)
            {
                var payload = string.Concat(Enumerable.Range(0, random.Next(1, 20)).Select(_ => (char)('0' + random.Next(10))));
                Assert.True(CheckDigits.IsValid(scheme, payload + CheckDigits.Compute(scheme, payload)));
            }
        }
    }

    [Theory]
    [InlineData((int)CheckScheme.Isbn13, "12345")]
    [InlineData((int)CheckScheme.Isbn10, "1234567890")]
    [InlineData((int)CheckScheme.Luhn, "")]
    [InlineData((int)CheckScheme.Luhn, "12a4")]
    public void BadPayloadsAreRefused(int scheme, string payload) => Assert.Throws<ArgumentException>(() => CheckDigits.Compute((CheckScheme)scheme, payload));

    [Theory]
    [InlineData((int)CheckScheme.Luhn, "7")]
    [InlineData((int)CheckScheme.Luhn, "123x")]
    [InlineData((int)CheckScheme.Isbn13, "9780306406X57")]
    public void BadFullNumbersAreRefused(int scheme, string full) => Assert.Throws<ArgumentException>(() => CheckDigits.IsValid((CheckScheme)scheme, full));

    [Fact]
    public void OnlyIsbnTenMayEndInX() => Assert.Throws<ArgumentException>(() => CheckDigits.IsValid(CheckScheme.Luhn, "123X"));
}
