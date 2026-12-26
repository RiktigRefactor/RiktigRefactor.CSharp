// ATTACK a second
// ATTACK b second
using System;
using System.Diagnostics;
partial class P
{
    [Conditional("NEVER_DEFINED_SYMBOL")]
    static void Trace(int v) { Console.WriteLine("trace " + v); }
    static partial void Log(int v);
    static void Main()
    {
        int x = 0;
        Console.WriteLine(x);
        /*@a*/x = 1;
        Trace(x = 5);
        Console.WriteLine(x);
        int y = 0;
        Console.WriteLine(y);
        /*@b*/y = 1;
        Log(y = 5);
        Console.WriteLine(y);
    }
}
