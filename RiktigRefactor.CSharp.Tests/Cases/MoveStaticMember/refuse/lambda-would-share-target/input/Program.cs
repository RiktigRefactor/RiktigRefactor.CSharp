using System;

static class Order
{
    public static Func<int> /*|*/One() => () => 1;
}

static class Pricing
{
    public static Func<int> Two() => () => 2;
}

static class Program
{
    static void Main()
    {
        if (ReferenceEquals(Order.One().Target, Pricing.Two().Target))
            throw new Exception("the lambdas share their target");
    }
}
