using System;
using System.Runtime.CompilerServices;
using System.Threading;

class Order
{
    [MethodImpl(MethodImplOptions.Synchronized)]
    public bool /*|*/IsLocked() => Monitor.IsEntered(this);
}

class Program
{
    static void Main()
    {
        if (!new Order().IsLocked())
        {
            throw new Exception("the order is not locked");
        }
    }
}
