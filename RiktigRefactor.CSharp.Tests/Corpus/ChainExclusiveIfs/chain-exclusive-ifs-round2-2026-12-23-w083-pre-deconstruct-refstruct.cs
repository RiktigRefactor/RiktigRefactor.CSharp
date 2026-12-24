// ATTACK a -
using System;
ref struct RS { public int q; public void Set() { } public void Deconstruct(out int x, out int y) { x = 1; y = 0; } }
class P
{
    static void T(int i)
    {
        var s = new RS();
        int v, w; (v, w) = s;
        v = i;
        /*@a*/if (v == 1) { Console.WriteLine("first"); s.Set(); }
        if (v == 2) { Console.WriteLine("second"); }
        Console.WriteLine(v + w);
    }
    static void Main()
    {
        for (var i = 0; i < 4; i++) { T(i); }
    }
}
