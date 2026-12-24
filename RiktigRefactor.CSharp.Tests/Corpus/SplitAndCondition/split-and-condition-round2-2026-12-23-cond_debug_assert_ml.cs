// ATTACK a -
using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
class P
{
    static bool A() => true;
    static bool B() => true;
    [Conditional("X")] static void Log(int v, [CallerArgumentExpression("v")] string e = "") { Console.WriteLine("[" + e + "]"); }
    [Conditional("DEBUG")] static void Dbg(int v, [CallerArgumentExpression("v")] string e = "") { Console.WriteLine("[" + e + "]"); }
    static void Main()
    {
        /*@a*/if (A() && B())
        {
            Debug.Assert(A() ||
                B());
        }
        Console.WriteLine("end");
    }
}
