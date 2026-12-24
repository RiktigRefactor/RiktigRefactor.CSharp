// ATTACK a -
using System;
using System.Runtime.CompilerServices;

class P
{
    static unsafe void T(int i)
    {
        var v = i;
        
        /*@a*/if (v == 1) { Console.WriteLine("one"); Unsafe.AsRef(in R()) = 2; }
        if (v == 2) { Console.WriteLine("two"); }
        ref readonly int R() => ref v;
    }
    static void Main() { for (var i = 0; i < 4; i++) T(i); }
}
