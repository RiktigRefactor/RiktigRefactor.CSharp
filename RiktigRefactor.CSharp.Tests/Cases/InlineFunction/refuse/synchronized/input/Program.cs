using System;
using System.Runtime.CompilerServices;
using System.Threading;

class Pricing
{
    [MethodImpl(MethodImplOptions.Synchronized)]
    public static bool IsLocked(int number) => Monitor.IsEntered(typeof(Pricing));
}

class Program
{
    static void Main()
    {
        var isLocked = Pricing./*|*/IsLocked(1);
        if (!isLocked)
        {
            throw new Exception("the type is not locked");
        }
    }
}
