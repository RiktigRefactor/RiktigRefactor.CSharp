using System;
using System.Runtime.CompilerServices;

class Source
{
    [MethodImpl((short)32)]
    public static void /*|*/Work()
    {
        bool entered = System.Threading.Monitor.IsEntered(Program.Lock);
        Console.WriteLine(entered);
        if (!entered)
            throw new Exception("not synchronized on the type");
    }
}

class Target
{
}

class Program
{
    public static readonly object Lock = typeof(Source);

    static void Main() => Source.Work();
}
