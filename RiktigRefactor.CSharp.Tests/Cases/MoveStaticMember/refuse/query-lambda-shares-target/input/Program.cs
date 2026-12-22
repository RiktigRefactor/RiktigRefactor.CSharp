using System;

class Numbers
{
    public Delegate? Selector;

    public Numbers Select(Func<int, int> selector)
    {
        Selector = selector;
        return this;
    }
}

static class Order
{
    public static Numbers /*|*/Next(Numbers numbers) => from number in numbers select number + 1;

    public static Func<int> One() => () => 1;
}

static class Pricing
{
}

static class Program
{
    static void Main()
    {
        if (!ReferenceEquals(Order.Next(new Numbers()).Selector!.Target, Order.One().Target))
        {
            throw new Exception("The lambdas should share their target.");
        }
    }
}
