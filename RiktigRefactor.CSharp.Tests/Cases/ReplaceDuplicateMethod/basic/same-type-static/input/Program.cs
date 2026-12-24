using System;
using System.Linq;

/// <summary>Prices; see <see cref="Pricing.Subtotal(int, int)"/>.</summary>
static class Pricing
{
    public static int /*keep:|*/Total(int price, int quantity)
    {
        var sum = price * quantity;
        return sum + 1;
    }

    // Copied from Total.
    public static int /*|*/Subtotal(int unitPrice, int count)
    {
        var result = unitPrice   *   count; // the same thing
        return result + 1;
    }

    public static int Twice(int price) => Subtotal(price, 2);
}

class Program
{
    static void Main()
    {
        Func<int, int, int> subtotal = Pricing.Subtotal;
        var all = new[] { 1, 2 }.Select(n => Pricing.Subtotal(n, 3)).Sum();
        if (Pricing.Twice(5) != 11 || subtotal(2, 2) != 5 || all != 11)
        {
            throw new Exception("wrong totals");
        }
    }
}
