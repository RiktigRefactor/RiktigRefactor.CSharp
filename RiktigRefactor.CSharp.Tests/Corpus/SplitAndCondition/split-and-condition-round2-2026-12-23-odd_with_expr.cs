// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
class D : IDisposable { public void Dispose() => Console.WriteLine("D"); }
class P
{
    static int n;
    static bool A() { Console.Write("A"); return true; }
    static bool B() { Console.Write("B"); return n++ % 2 == 0; }
    static bool C() { Console.Write("C"); return true; }
    static void S(int k = 0) => Console.WriteLine("S" + k);
    static void Main()
    {
        for (int i = 0; i < 3; i++) { Run(i); }
    }
    static void Run(int i)
    {
        var r = new R(1);
        /*@a*/if (A() && r with { X = 2 } is { X: 2 } q && q.X == 2) S(q.X);
    }
    record R(int X);
    static void Z()
    {
    }
}
