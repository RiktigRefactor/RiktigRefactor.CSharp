// ATTACK a -
using System;
using System.Runtime.CompilerServices;
delegate ref int Rd();
delegate ref readonly int Rr();

class P
{
    static unsafe void T(int i)
    {
        var v = i;
        Rd r = delegate { return ref v; };
        /*@a*/if (v == 1) { Console.WriteLine("one"); r() = 2; }
        if (v == 2) { Console.WriteLine("two"); }
        
    }
    static void Main() { for (var i = 0; i < 4; i++) T(i); }
}
