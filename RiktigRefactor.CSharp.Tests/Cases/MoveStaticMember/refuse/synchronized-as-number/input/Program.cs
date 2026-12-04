using System;
using System.Runtime.CompilerServices;

class Source
{
    [MethodImpl((short)32)]
    public static void /*|*/Work() => Console.WriteLine(System.Threading.Monitor.IsEntered(Program.Lock));
}

class Target
{
}

class Program
{
    public static readonly object Lock = typeof(Source);

    static void Main() => Source.Work();
}
