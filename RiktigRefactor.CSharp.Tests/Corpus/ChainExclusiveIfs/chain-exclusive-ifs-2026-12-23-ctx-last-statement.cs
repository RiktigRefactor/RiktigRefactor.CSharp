// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
using System;
class P
{
    static void M(int v)
    {
        if (v == 0)
        {
            /*@a*/if (v == 1) { Console.WriteLine("a"); }
        }
        if (v == 2) { Console.WriteLine("b"); }
        /*@b*/if (v == 1) { Console.WriteLine("c"); }
    }
    static void N(int v)
    {
        /*@c*/if (v == 1) { Console.WriteLine("d"); }
        return;
    }
    static void O(int v)
    {
        /*@d*/if (v == 1) { Console.WriteLine("e"); }
        if (v == 2) { Console.WriteLine("f"); }
        if (v == 2) { Console.WriteLine("g"); }
        /*@e*/if (v == 3) { Console.WriteLine("h"); } else if (v == 4) { Console.WriteLine("i"); }
        if (v == 5) { Console.WriteLine("j"); }
        if (v == 3) { Console.WriteLine("k"); }
    }
    static int Q(int v) => v;
    static void Main()
    {
        for (var i = 0; i < 6; i++) { M(i); N(i); O(i); }
    }
}
//// FILE Other.cs
using System;
class Q2
{
    static void M(int v)
    {
        if (v == 1) { Console.WriteLine("a"); }
        if (v == 2) { Console.WriteLine("b"); }
    }
}
