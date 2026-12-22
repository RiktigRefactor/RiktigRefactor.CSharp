// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
// ATTACK e Extracted
// ATTACK f Extracted
using System;
using System.Runtime.CompilerServices;
struct S { public int x; }
static class Ext
{
    extension(ref S s)
    {
        public void Inc() => s.x++;
        public int Bump { get { s.x += 10; return s.x; } }
        public void operator +=(int n) { s.x += n; }
    }
    extension(in S s) { public int Sneak() => Unsafe.AsRef(in s).x++; }
    extension<T>(ref T t) where T : struct { public void Reset() => t = default; }
    public static void Old(this ref S s) => s.x += 100;
}
class P
{
    static void Main()
    {
        S s = default;
        /*[a*/s.Inc();/*]a*/
        Console.WriteLine(s.x);
        int b = /*[b*/s.Bump/*]b*/;
        Console.WriteLine(s.x + b);
        /*[c*/s += 5;/*]c*/
        Console.WriteLine(s.x);
        Console.WriteLine(/*[d*/s.Sneak()/*]d*/);
        Console.WriteLine(s.x);
        /*[e*/s.Old(); s.Reset();/*]e*/
        Console.WriteLine(s.x);
        Console.WriteLine(/*[f*/s is { Bump: > 5 }/*]f*/);
        Console.WriteLine(s.x);
    }
}
