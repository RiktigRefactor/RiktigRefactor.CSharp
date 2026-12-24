// ATTACK partial -
// ATTACK cond -
// ATTACK partialnested -
using System;
using System.Diagnostics;
static partial class Program
{
    static int g;
    static int Tick() { Console.WriteLine("tick"); return ++g; }
    static partial void Trace(int x);
    static int Id(int x) => x;
    [Conditional("NEVER_DEFINED")] static void Verbose(int x) { }
    static void Main()
    {
        var /*@partial*/a = Tick();
        Trace(a);
        var /*@cond*/b = Tick();
        Verbose(b);
        var /*@partialnested*/c = Tick();
        Trace(Id(c) + 1);
        Console.WriteLine(g);
    }
}
