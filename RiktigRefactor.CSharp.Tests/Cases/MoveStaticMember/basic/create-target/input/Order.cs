using System.Linq;

namespace Shop;

public static class Order
{
    public const decimal Rate = 0.25m;

    public static decimal /*|*/Tax(decimal[] amounts) => amounts.Sum() * Rate;

    public static decimal Total(decimal[] amounts) => amounts.Sum() + Tax(amounts);
}
