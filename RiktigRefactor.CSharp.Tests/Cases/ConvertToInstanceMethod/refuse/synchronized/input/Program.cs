using System;
using System.Runtime.CompilerServices;
using System.Threading;

class Order
{
}

static class Pricing
{
    [MethodImpl(MethodImplOptions.Synchronized)]
    public static bool /*|*/LocksOrder(Order order) => Monitor.IsEntered(order);
}

class Program
{
    static void Main()
    {
        if (Pricing.LocksOrder(new Order()))
        {
            throw new Exception("the order is locked");
        }
    }
}
