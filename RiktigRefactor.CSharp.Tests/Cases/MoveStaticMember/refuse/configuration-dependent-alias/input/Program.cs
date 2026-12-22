using System;
using Billing;
#if TRACING
using Pricing = Tracing;
#endif

namespace Billing
{
    static class Pricing
    {
    }
}

static class Order
{
    public static string /*|*/Name() => "Order";
}

static class Tracing
{
    public static string Name() => "Tracing";
}

static class Program
{
    static void Main()
    {
        if (Order.Name() != "Order")
            throw new Exception("another method is called");
    }
}
