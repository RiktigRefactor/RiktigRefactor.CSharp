using System;

static class Order
{
    public static string /*|*/Name() => "Order";
}

static class Pricing
{
#if TRACING
    static Pricing() => Console.WriteLine("Pricing initialized");
#endif
}

static class Program
{
    static void Main()
    {
        if (Order.Name() != "Order")
            throw new Exception("another method is called");
    }
}
