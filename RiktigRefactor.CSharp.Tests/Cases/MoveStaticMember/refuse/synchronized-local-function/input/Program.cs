using System;
using System.Runtime.CompilerServices;
using System.Threading;

class Source
{
    public static bool /*|*/IsLocked()
    {
        return Check();

        [MethodImpl(MethodImplOptions.Synchronized)]
        static bool Check() => Monitor.IsEntered(Program.Lock);
    }
}

class Target
{
}

class Program
{
    public static readonly object Lock = typeof(Source);

    static void Main()
    {
        if (!Source.IsLocked())
        {
            throw new Exception("The local function should lock Source.");
        }
    }
}
