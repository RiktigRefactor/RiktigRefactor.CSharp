// ATTACK a -
using System;
using System.Collections.Generic;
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
        /*@a*/if (G<int>(1) && G < int > (2) && i < 5 && i > -1) S();
    }
    static bool G<T>(T t) { Console.Write("G" + t); return true; }
    static void Z()
    {
    }
}
