using System;

static class Order
{
    public static Func<int> /*|*/One() => () => 1;

    public static Func<int> Two() => () => 2;
}

static class Pricing
{
}

static class Program
{
    static void Main()
    {
        if (!ReferenceEquals(Order.One().Target, Order.Two().Target))
            throw new Exception("the lambdas no longer share their target");
    }
}
