using System;
using System.Linq;

static class Order
{

    public static Func<int> Two() => () => 2;
}

static class Pricing
{
    public static int Total(int[] prices, int discount)
    {
        Func<int, int> reduce = price => price - discount;
        return prices.Where(price => price > 0).Sum(reduce);
    }
}

static class Program
{
    static void Main()
    {
        if (Pricing.Total([10, -1, 5], 1) != 13 || Order.Two()() != 2)
            throw new Exception("wrong total");
    }
}
