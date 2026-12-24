// ATTACK a -
// ATTACK b -
using System;
using System.Diagnostics.CodeAnalysis;
class C<T> where T : allows ref struct { public Func<int, T>? f; public void Deconstruct([UnscopedRef] out int x, out T y) { x = 1; y = Mk(ref x); } static T Mk(ref int x) => throw new Exception(); }
class D { public void Deconstruct([UnscopedRef] out int x, out Span<int> y) { x = 1; y = new Span<int>(ref x); } }
class P
{
    static void Main()
    {
        object o = new D();
        if (o is D(var v, var s))
        {
            /*@a*/if (v == 1) { Console.WriteLine("one"); s[0] = 2; }
            if (v == 2) { Console.WriteLine("two"); }
        }
        if (o is D(var v2, var s2) d)
        {
            Action a = () => { };
            /*@b*/if (v2 == 1) { Console.WriteLine("one"); a(); }
            if (v2 == 2) { Console.WriteLine("two"); }
        }
    }
}
