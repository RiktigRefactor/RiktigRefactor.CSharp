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
        
        /*@a*/if (v == 1) { Console.WriteLine("one"); R()() = 2; }
        if (v == 2) { Console.WriteLine("two"); }
        Rd R() { return () => ref v; }
    }
    static void Main() { for (var i = 0; i < 4; i++) T(i); }
}
