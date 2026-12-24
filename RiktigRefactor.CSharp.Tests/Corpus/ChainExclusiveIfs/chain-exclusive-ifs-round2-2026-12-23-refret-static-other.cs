// ATTACK a -
using System;
using System.Runtime.CompilerServices;

class P
{
    static unsafe void T(int i)
    {
        var v = i;
        
        /*@a*/if (v == 1) { Console.WriteLine("one"); R(ref i) = 2; }
        if (v == 2) { Console.WriteLine("two"); }
        static ref int R(ref int x) => ref x;
    }
    static void Main() { for (var i = 0; i < 4; i++) T(i); }
}
