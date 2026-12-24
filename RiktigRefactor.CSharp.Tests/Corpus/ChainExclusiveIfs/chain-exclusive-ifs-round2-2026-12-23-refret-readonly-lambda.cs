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
        Rr r = () => ref v;
        /*@a*/if (v == 1) { Console.WriteLine("one"); Unsafe.AsRef(in r()) = 2; }
        if (v == 2) { Console.WriteLine("two"); }
        
    }
    static void Main() { for (var i = 0; i < 4; i++) T(i); }
}
