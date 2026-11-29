using System.Linq;

namespace Shop;

internal static class Pricing
{
    public static decimal Tax(decimal[] amounts) => amounts.Sum() * Order.Rate;
}
