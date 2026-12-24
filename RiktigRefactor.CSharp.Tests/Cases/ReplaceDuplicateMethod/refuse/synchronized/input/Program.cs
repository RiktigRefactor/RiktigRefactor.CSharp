using System.Runtime.CompilerServices;
using System.Threading;

class Order
{
    [MethodImpl(MethodImplOptions.Synchronized)]
    public static bool /*|*/Locked() => Monitor.IsEntered(typeof(Order));
}

class Pricing
{
    [MethodImpl(MethodImplOptions.Synchronized)]
    public static bool /*keep:|*/Held() => Monitor.IsEntered(typeof(Order));
}

class Program
{
    static void Main()
    {
        if (!Order.Locked())
        {
            throw new System.Exception("not locked on Order");
        }
    }
}
