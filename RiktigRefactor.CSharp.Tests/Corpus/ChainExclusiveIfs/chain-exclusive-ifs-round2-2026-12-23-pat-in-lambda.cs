// ATTACK a -
using System;
using System.Diagnostics.CodeAnalysis;
class Cc { public void Deconstruct([UnscopedRef] out int x, out Span<int> y) { x = 0; y = new Span<int>(ref x); } }

class P
{
    static void Main()
    {
        Action<int> f = j =>
        {
            if (new Cc() is not (var v, var s)) return;
            v = j;
            /*@a*/if (v == 1) { Console.WriteLine("first"); s[0] = 2; }
            if (v == 2) { Console.WriteLine("second"); }
            Console.WriteLine(v);
        };
        for (var i = 0; i < 4; i++) f(i);
    }
}
