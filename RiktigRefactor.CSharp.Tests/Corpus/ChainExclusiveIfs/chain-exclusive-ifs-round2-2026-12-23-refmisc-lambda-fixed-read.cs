// ATTACK a -
using System;
using System.Runtime.CompilerServices;

class P
{
    static unsafe void T(int i)
    {
        var v = i;
        Func<int> f = () => { int q = v; int* p = &q; return *p; };
        /*@a*/if (v == 1) { Console.WriteLine("one"); f(); }
        if (v == 2) { Console.WriteLine("two"); }
        
    }
    static void Main() { for (var i = 0; i < 4; i++) T(i); }
}
