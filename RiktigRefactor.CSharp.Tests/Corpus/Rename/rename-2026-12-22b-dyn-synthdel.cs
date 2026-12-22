// ATTACK a x
// ATTACK b total
// ATTACK c y
// ATTACK d Twice
using System;
class P
{
    static int M(int /*@b*/count = 1) => count * 2;
    static int /*@d*/N(int v = 1) => v * 3;
    static void Main()
    {
        var f = (int /*@a*/a, int b = 0) => a - b;
        dynamic d = f;
        try { Console.WriteLine(d(a: 5, b: 1)); } catch (Exception e) { Console.WriteLine(e.GetType().Name); }
        var g = M;
        dynamic dg = g;
        try { Console.WriteLine(dg(count: 4)); } catch (Exception e) { Console.WriteLine(e.GetType().Name); }
        Console.WriteLine(g(3));
        var h = (int /*@c*/q = 2) => q;
        Console.WriteLine(h() + h(3));
        var n = N;
        Console.WriteLine(n.Method.Name.Length > 0 ? n() : 0);
    }
}
