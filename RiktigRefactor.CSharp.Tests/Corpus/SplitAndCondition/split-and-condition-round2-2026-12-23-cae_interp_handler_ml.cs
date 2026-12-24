// ATTACK a -
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
[InterpolatedStringHandler] ref struct H { public H(int a, int b) { } public void AppendLiteral(string s) { } public void AppendFormatted<T>(T v, [CallerArgumentExpression("v")] string e = "") { Console.WriteLine("[" + e + "]"); } }
static class L { public static void Run(H h) { } }
class P
{
    static bool A() => true;
    static bool B() => true;
    static void Show(string s) => Console.WriteLine("[" + s + "]");
    static void Main()
    {
        /*@a*/if (A() && B())
        {
            L.Run($"a{1 +
                2}b");
        }
    }
}
