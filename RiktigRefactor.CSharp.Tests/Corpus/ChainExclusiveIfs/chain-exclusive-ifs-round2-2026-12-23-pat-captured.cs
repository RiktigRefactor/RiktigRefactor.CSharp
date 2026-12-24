// ATTACK a -
using System;
using System.Diagnostics.CodeAnalysis;
class Cc { public void Deconstruct([UnscopedRef] out int x, out Span<int> y) { x = 0; y = new Span<int>(ref x); } }

class P
{
    static void Main()
    {
        for (var i = 0; i < 4; i++)
        {
            if (new Cc() is not (var v, var s)) return;
            v = i;
            Func<int> g = () => v;
            /*@a*/if (v == 1) { Console.WriteLine("first"); s[0] = 2; }
            if (v == 2) { Console.WriteLine("second"); }
            Console.WriteLine(g());
        }
    }
}
