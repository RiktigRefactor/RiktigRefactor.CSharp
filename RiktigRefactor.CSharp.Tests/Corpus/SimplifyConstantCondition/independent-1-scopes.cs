// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
using System;
using System.Collections.Generic;
class D : IDisposable { string n; public D(string n) { this.n = n; } public void Dispose() => Console.WriteLine("dispose " + n); }
class P
{
    static bool T(out int v) { v = 1; return true; }
    static void Main()
    {
        var fs = new List<Func<int>>();
        for (int i = 0; i < 3; i++)
            /*@a*/if (true) fs.Add(T(out var q) ? (() => q++) : (() => 0));
        for (int i = 0; i < 3; i++)
        {
            /*@b*/if (false) { } else if (T(out var q2) && i < 9) fs.Add(() => q2++);
        }
        foreach (var f in fs) Console.Write(f() + "" + f() + " ");
        Console.WriteLine();
        /*@c*/if (true) { using var d = new D("c"); Console.WriteLine("in c"); }
        Console.WriteLine("after c");
        /*@d*/if (true) { using (new D("d")) Console.WriteLine("in d"); }
        switch (fs.Count)
        {
            case 6:
                /*@e*/if (true) { var (m, n) = (1, 2); Console.WriteLine(m + n); }
                break;
            default:
                { int m = 5; Console.WriteLine(m); }
                break;
        }
        int k = 0;
        while (k < 2)
            /*@f*/if (true) { k++; var z = k; fs.Add(() => z); }
        Console.WriteLine(fs[^1]() + fs[^2]());
        /*@g*/if (true) { goto L; L: Console.WriteLine("L"); }
        { goto L; L: Console.WriteLine("L2"); }
        /*@h*/if (true)
        {
            foreach (var e in new[] { 1 }) Console.WriteLine(e);
            for (int e = 0; e < 1; e++) Console.WriteLine(e);
            try { throw new Exception("x"); } catch (Exception e) { Console.WriteLine(e.Message); }
            Func<int, int> _ = e => e;
        }
        { int e = 9; Console.WriteLine(e); }
    }
}
