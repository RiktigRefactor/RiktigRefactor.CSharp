// ATTACK a -
using System;
using System.Runtime.CompilerServices;

class P
{
    static unsafe void T(int i)
    {
        var v = i;
        var w = 0; ref int r = ref w; for (var k = 0; k < 2; k++) { if (k == 1) {
        /*@a*/if (v == 1) { Console.WriteLine("one"); r = 2; }
        if (v == 2) { Console.WriteLine("two"); }
        } r = ref v; }
    }
    static void Main() { for (var i = 0; i < 4; i++) T(i); }
}
