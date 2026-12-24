// ATTACK partial V
// ATTACK cond V
using System;
using System.Diagnostics;
static partial class Program
{
    static int g;
    static int Tick() { Console.WriteLine("tick"); return ++g; }
    static partial void Trace(int x);
    [Conditional("NEVER_DEFINED")] static void Verbose(int x) { }
    static void Main()
    {
        Trace(/*[partial*/Tick()/*]partial*/);
        Verbose(/*[cond*/Tick()/*]cond*/);
        Console.WriteLine(g);
    }
}
