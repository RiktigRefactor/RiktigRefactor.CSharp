// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
using System;
class P
{
    static int n;
    static bool G(string s) { Console.WriteLine("G " + s); return true; }
    static void A(string s) { Console.WriteLine(s); }
    static void M(int v, bool c)
    {

        /*@a*/if (v == 1) { A("a1"); } else if (v == 2) { A("a2"); }
        if (v == 5) { A("a5"); } else if (v == 2) { A("a2b"); }
        /*@b*/if (v == 1) { A("b1"); } else if (v == 2) { A("b2"); }
        if (v == 2) { A("b2b"); } else if (v == 3) { A("b3"); }
        /*@c*/if (v == 1) { A("c1"); } else if (v == 2) { A("c2"); } else if (v == 3) { A("c3"); }
        if (v == 4) { A("c4"); } else if (v == 0) { A("c0"); } else if (v == 1) { A("c1b"); }
        /*@d*/if (v == 1) { A("d1"); } else if (v == 2) { A("d2"); } else if (v == 3) { A("d3"); }
        if (v == 4) { A("d4"); } else if (v == 0) { A("d0"); }
        /*@e*/if (v == 1) { A("e1"); } else if (v == 1) { A("e1b"); }
        if (v == 4) { A("e4"); } else if (v == 4) { A("e4b"); }
        /*@f*/if (v == 1) { A("f1"); } else if (v == 2) { A("f2"); }
        if (v == 4) { A("f4"); } else if (v == 0x2) { A("f2b"); }
        /*@g*/if (v == 3) { A("g3"); } else if (v == 2L) { A("g2"); }
        if (v == 4) { A("g4"); } else if (v == 2) { A("g2b"); }

    }
    static void Main()
    {
        for (var i = 0; i < 5; i++) for (var j = 0; j < 2; j++) M(i, j == 1);
    }
}
