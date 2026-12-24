// ATTACK a -
using System;
using System.Runtime.CompilerServices;

class P
{
    static unsafe void T(int i)
    {
        var v = i;
        var w = 0;
        /*@a*/if (v == 1) { Console.WriteLine("one"); R(true) = 2; }
        if (v == 2) { Console.WriteLine("two"); }
        ref int R(bool b) => ref (b ? ref v : ref w);
    }
    static void Main() { for (var i = 0; i < 4; i++) T(i); }
}
