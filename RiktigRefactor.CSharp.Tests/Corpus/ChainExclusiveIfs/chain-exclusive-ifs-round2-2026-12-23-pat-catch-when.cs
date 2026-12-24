// ATTACK a -
using System;
using System.Diagnostics.CodeAnalysis;
class Ex : Exception { public void Deconstruct([UnscopedRef] out int x, out Span<int> y) { x = 1; y = new Span<int>(ref x); } }
class P
{
    static void Main()
    {
        try { throw new Ex(); }
        catch (Ex ex) when (ex is (var v, var s))
        {
            /*@a*/if (v == 1) { Console.WriteLine("one"); s[0] = 2; }
            if (v == 2) { Console.WriteLine("two"); }
        }
    }
}
