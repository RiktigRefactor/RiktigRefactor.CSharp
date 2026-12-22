using System;

static class Order
{
    public static int Count() => 1;

    public static Func<int> /*|*/One() => Count;

    public static Func<int> Two() => Count;
}

static class Pricing
{
}

static class Program
{
    static void Main()
    {
        if (!ReferenceEquals(Order.One(), Order.Two()))
            throw new Exception("the conversions no longer share their delegate");
    }
}
