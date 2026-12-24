// ATTACK a -
using System;
using System.Runtime.CompilerServices;
ref struct RS { public ref int r; }

class P
{
    static unsafe void T(int i)
    {
        var v = i;
        var s = new RS() with { r = ref v };
        /*@a*/if (v == 1) { Console.WriteLine("one"); s.r = 2; }
        if (v == 2) { Console.WriteLine("two"); }
        
    }
    static void Main() { for (var i = 0; i < 4; i++) T(i); }
}
