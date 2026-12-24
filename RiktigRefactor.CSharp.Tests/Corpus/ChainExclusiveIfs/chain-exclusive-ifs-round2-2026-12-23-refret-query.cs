// ATTACK a -
using System;
using System.Linq;
using System.Runtime.CompilerServices;
delegate ref int Rd();
delegate ref readonly int Rr();

class P
{
    static unsafe void T(int i)
    {
        var v = i;
        Rd r = () => ref v; var q = from x in new[] { 1 } select x;
        /*@a*/if (v == 1) { Console.WriteLine("one"); r() += 1; }
        if (v == 2) { Console.WriteLine("two"); }
        
    }
    static void Main() { for (var i = 0; i < 4; i++) T(i); }
}
