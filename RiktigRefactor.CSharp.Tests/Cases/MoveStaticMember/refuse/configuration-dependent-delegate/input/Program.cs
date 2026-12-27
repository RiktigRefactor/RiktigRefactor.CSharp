using System;

static class Order
{
    public static Func<int> /*|*/One() => () => 1;
}

static class Pricing
{
    public static bool SharesTarget(Func<int> other)
    {
#if TRACING
        Func<int> two = () => 2;
        return ReferenceEquals(two.Target, other.Target);
#else
        return false;
#endif
    }
}

static class Program
{
    static void Main()
    {
        if (Order.One()() != 1 || Pricing.SharesTarget(Order.One()))
            throw new Exception("The delegates of Order and Pricing share nothing.");
    }
}
