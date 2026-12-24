using System.Runtime.CompilerServices;
using System.Threading;

class Order
{
    public static bool /*|*/Locked()
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        static bool Check() => Monitor.IsEntered(typeof(Order));
        return Check();
    }
}

class Pricing
{
    public static bool /*keep:|*/Held()
    {
        [MethodImpl(MethodImplOptions.Synchronized)]
        static bool Check() => Monitor.IsEntered(typeof(Order));
        return Check();
    }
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
