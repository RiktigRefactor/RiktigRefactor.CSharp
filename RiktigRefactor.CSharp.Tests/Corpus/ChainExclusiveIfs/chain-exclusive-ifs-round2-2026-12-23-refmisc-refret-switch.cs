// ATTACK a -
using System;
using System.Runtime.CompilerServices;

class P
{
    static unsafe void T(int i)
    {
        var v = i;
        var w = 0;
        /*@a*/if (v == 1) { Console.WriteLine("one"); R(1) = 2; }
        if (v == 2) { Console.WriteLine("two"); }
        ref int R(int k) { switch (k) { case 1: return ref v; default: return ref w; } }
    }
    static void Main() { for (var i = 0; i < 4; i++) T(i); }
}
