using System;
using System.Runtime.CompilerServices;

[InlineArray(4)]
struct Digits { byte _first; }

static class Program
{
    static void Expect(string expected, string actual)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected}, but got {actual}.");
        }
    }

    static int Fill(Span<byte> digits)
    {
        digits.Fill(9);
        return digits.Length;
    }

    static void Show(Digits digits, int count) => Expect("first digit 9, 4 digits", $"first digit {digits[0]}, {count} digits");

    static void Main()
    {
        var digits = new Digits();
        var /*|*/count = Fill(digits);
        Show(digits, count);
    }
}
