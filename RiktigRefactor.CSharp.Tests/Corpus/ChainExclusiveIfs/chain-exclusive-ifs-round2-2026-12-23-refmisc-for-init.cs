// ATTACK a -
using System;
using System.Runtime.CompilerServices;

class P
{
    static unsafe void T(int i)
    {
        var v = i;
        
        /*@a*/if (v == 1) { Console.WriteLine("one"); for (ref int r = ref v; r == 1; ) { r = 2; } }
        if (v == 2) { Console.WriteLine("two"); }
        
    }
    static void Main() { for (var i = 0; i < 4; i++) T(i); }
}
