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
        if (Order.One() != Order.One() || Order.One() == Order.Two() || Order.One()() != 1)
            throw new Exception("the delegates compare differently");
    }
}
