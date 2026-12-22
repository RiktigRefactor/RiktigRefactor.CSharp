using System;

static class Order
{

    public static Func<int> Two() => () => 2;
}

static class Pricing
{
    public static Func<int> One() => () => 1;
}

static class Program
{
    static void Main()
    {
        if (Pricing.One() != Pricing.One() || Pricing.One() == Order.Two() || Pricing.One()() != 1)
            throw new Exception("the delegates compare differently");
    }
}
