// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
using System;
class P
{
    int v = 2;
    static int sv = 2;
    void T(int i)
    {
        int w = i;
        /*@a*/if (w == 1) { Console.WriteLine("one"); v = 2; }
        if (v == 2) { Console.WriteLine("two"); }
        /*@b*/if (this.v == 1) { Console.WriteLine("one"); }
        if (this.v == 2) { Console.WriteLine("two"); }
        {
            int sv = i;
            /*@c*/if (sv == 1) { Console.WriteLine("one"); P.sv = 2; }
            if (P.sv == 2) { Console.WriteLine("two"); }
            /*@d*/if (sv == 1) { Console.WriteLine("one"); }
            if (sv == 2) { Console.WriteLine("two"); }
        }
    }
    static void Main() { for (var i = 0; i < 3; i++) new P().T(i); }
}
