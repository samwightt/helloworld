namespace Halcyon.Domain.Calculation.NumberTheory;

/// <summary>The check-digit schemes that guard identifiers against typing mistakes.</summary>
internal enum CheckScheme
{
    /// <summary>The Luhn algorithm of payment cards.</summary>
    Luhn,

    /// <summary>The EAN-13 / ISBN-13 weights of 1 and 3.</summary>
    Isbn13,

    /// <summary>The ISBN-10 weighted sum modulo 11 (the check may be X).</summary>
    Isbn10,

    /// <summary>Verhoeff's dihedral-group scheme, which catches every single-digit error and every adjacent swap.</summary>
    Verhoeff,

    /// <summary>Damm's quasigroup scheme, which also catches every single-digit error and adjacent swap.</summary>
    Damm,
}

/// <summary>Computes and verifies check digits.</summary>
internal static class CheckDigits
{
    private static readonly int[][] VerhoeffD =
    [
        [0, 1, 2, 3, 4, 5, 6, 7, 8, 9], [1, 2, 3, 4, 0, 6, 7, 8, 9, 5], [2, 3, 4, 0, 1, 7, 8, 9, 5, 6], [3, 4, 0, 1, 2, 8, 9, 5, 6, 7], [4, 0, 1, 2, 3, 9, 5, 6, 7, 8],
        [5, 9, 8, 7, 6, 0, 4, 3, 2, 1], [6, 5, 9, 8, 7, 1, 0, 4, 3, 2], [7, 6, 5, 9, 8, 2, 1, 0, 4, 3], [8, 7, 6, 5, 9, 3, 2, 1, 0, 4], [9, 8, 7, 6, 5, 4, 3, 2, 1, 0],
    ];

    private static readonly int[][] VerhoeffP =
    [
        [0, 1, 2, 3, 4, 5, 6, 7, 8, 9], [1, 5, 7, 6, 2, 8, 3, 0, 9, 4], [5, 8, 0, 3, 7, 9, 6, 1, 4, 2], [8, 9, 1, 6, 0, 4, 3, 5, 2, 7],
        [9, 4, 5, 3, 1, 2, 6, 8, 7, 0], [4, 2, 8, 6, 5, 7, 3, 9, 0, 1], [2, 7, 9, 3, 8, 0, 6, 4, 1, 5], [7, 0, 4, 6, 9, 1, 3, 2, 5, 8],
    ];

    private static readonly int[] VerhoeffInverse = [0, 4, 3, 2, 1, 5, 6, 7, 8, 9];

    private static readonly int[][] DammTable =
    [
        [0, 3, 1, 7, 5, 9, 8, 6, 4, 2], [7, 0, 9, 2, 1, 5, 4, 8, 6, 3], [4, 2, 0, 6, 8, 7, 1, 3, 5, 9], [1, 7, 5, 0, 9, 8, 3, 4, 2, 6], [6, 1, 2, 3, 0, 4, 5, 9, 7, 8],
        [3, 6, 7, 4, 2, 0, 9, 5, 8, 1], [5, 8, 6, 9, 7, 2, 0, 1, 3, 4], [8, 9, 4, 5, 3, 6, 2, 0, 1, 7], [9, 4, 3, 8, 6, 1, 7, 2, 0, 5], [2, 5, 8, 1, 4, 3, 6, 7, 9, 0],
    ];

    /// <summary>Gets how many payload digits a scheme needs, or 0 if any length from 1 to <see cref="MostDigits" /> will do.</summary>
    /// <param name="scheme">The scheme.</param>
    /// <returns>The required payload length, or 0.</returns>
    public static int FixedLength(CheckScheme scheme) => scheme switch
    {
        CheckScheme.Isbn13 => 12,
        CheckScheme.Isbn10 => 9,
        _ => 0,
    };

    /// <summary>The most digits a payload may have.</summary>
    public const int MostDigits = 100;

    /// <summary>Works out the check digit to append to some digits.</summary>
    /// <param name="scheme">The scheme.</param>
    /// <param name="payload">Decimal digits only, without the check digit.</param>
    /// <returns>The check character: a digit, or <c>X</c> for ISBN-10.</returns>
    /// <exception cref="ArgumentException">The payload has the wrong length or non-digits.</exception>
    public static char Compute(CheckScheme scheme, string payload)
    {
        Require(scheme, payload);
        var digits = payload.Select(character => character - '0').ToArray();
        return scheme switch
        {
            CheckScheme.Luhn => Digit((10 - (LuhnSum(digits, true) % 10)) % 10),
            CheckScheme.Isbn13 => Digit((10 - (digits.Select((value, index) => value * (index % 2 == 0 ? 1 : 3)).Sum() % 10)) % 10),
            CheckScheme.Isbn10 => IsbnTenDigit((11 - (digits.Select((value, index) => value * (10 - index)).Sum() % 11)) % 11),
            CheckScheme.Verhoeff => Digit(VerhoeffInverse[VerhoeffRemainder(digits.Reverse().ToArray(), 1)]),
            _ => Digit(DammRemainder(digits)),
        };
    }

    /// <summary>Checks a whole number whose last character is its check digit.</summary>
    /// <param name="scheme">The scheme.</param>
    /// <param name="full">The digits followed by the check character (for ISBN-10, the check may be <c>X</c>).</param>
    /// <returns>Whether the check character is correct.</returns>
    /// <exception cref="ArgumentException">The text has the wrong length or invalid characters.</exception>
    public static bool IsValid(CheckScheme scheme, string full)
    {
        ArgumentNullException.ThrowIfNull(full);
        if (full.Length < 2)
        {
            throw new ArgumentException("Give a number and its check digit (at least two characters).", nameof(full));
        }

        var payload = full[..^1];
        Require(scheme, payload);
        var check = char.ToUpperInvariant(full[^1]);
        if (check is not (>= '0' and <= '9') && !(scheme == CheckScheme.Isbn10 && check == 'X'))
        {
            throw new ArgumentException($"'{full[^1]}' is not a valid check character.", nameof(full));
        }

        return Compute(scheme, payload) == check;
    }

    private static void Require(CheckScheme scheme, string payload)
    {
        ArgumentNullException.ThrowIfNull(payload);
        var length = FixedLength(scheme);
        if (payload.Length == 0 || payload.Length > MostDigits || payload.Any(character => character is < '0' or > '9'))
        {
            throw new ArgumentException($"The digits must be 1 to {MostDigits} decimal digits.", nameof(payload));
        }

        if (length != 0 && payload.Length != length)
        {
            throw new ArgumentException($"{scheme} needs exactly {length} digits before its check digit.", nameof(payload));
        }
    }

    private static char Digit(int value) => (char)('0' + value);

    private static char IsbnTenDigit(int value) => value == 10 ? 'X' : Digit(value);

    private static int LuhnSum(int[] digits, bool doubleFirstFromRight)
    {
        var sum = 0;
        for (var offset = 0; offset < digits.Length; offset++)
        {
            var value = digits[^(offset + 1)];
            if ((offset % 2 == 0) == doubleFirstFromRight)
            {
                value *= 2;
                value = value > 9 ? value - 9 : value;
            }

            sum += value;
        }

        return sum;
    }

    private static int VerhoeffRemainder(int[] rightToLeft, int shift)
    {
        var state = 0;
        for (var index = 0; index < rightToLeft.Length; index++)
        {
            state = VerhoeffD[state][VerhoeffP[(index + shift) % 8][rightToLeft[index]]];
        }

        return state;
    }

    private static int DammRemainder(int[] digits) => digits.Aggregate(0, (interim, digit) => DammTable[interim][digit]);
}
