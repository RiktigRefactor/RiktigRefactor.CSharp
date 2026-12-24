// ATTACK a -
using System;
class B { protected int t = 7; public int T => t; }
class P : B
{
    static object o = 5;
    static bool A() => true;
    void Run()
    {
        /*@a*/if (A() && o is int t) Console.WriteLine(t);
        @t = 9;
    }
    static void Main() { var p = new P(); p.Run(); Console.WriteLine(p.T); }
}
