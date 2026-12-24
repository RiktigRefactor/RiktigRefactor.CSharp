// ATTACK a -
using System;
using System.Diagnostics.CodeAnalysis;
class C
{
    public void Deconstruct([UnscopedRef] out int x, out Span<int> y) { x = 1; y = new Span<int>(ref x); }
}
class P
{
    static void Main()
    {
        if (new C() is (var v, var s))
        {
            /*@a*/if (v == 1) { Console.WriteLine("one"); s[0] = 2; }
            if (v == 2) { Console.WriteLine("two"); }
        }
    }
}
