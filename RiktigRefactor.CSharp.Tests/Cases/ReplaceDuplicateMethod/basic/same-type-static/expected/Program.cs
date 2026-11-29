using System;
using System.Linq;

/// <summary>Prices; see <see cref="Pricing.Total(int, int)"/>.</summary>
static class Pricing
{
    public static int Total(int price, int quantity)
    {
        var sum = price * quantity;
        return sum + 1;
    }

    public static int Twice(int price) => Total(price, 2);
}

class Program
{
    static void Main()
    {
        Func<int, int, int> subtotal = Pricing.Total;
        var all = new[] { 1, 2 }.Select(n => Pricing.Total(n, 3)).Sum();
        if (Pricing.Twice(5) != 11 || subtotal(2, 2) != 5 || all != 11)
        {
            throw new Exception("wrong totals");
        }
    }
}
