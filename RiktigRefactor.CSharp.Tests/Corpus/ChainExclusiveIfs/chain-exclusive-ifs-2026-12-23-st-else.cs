// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
// ATTACK i -
using System;
class P
{
    static int n;
    static bool G(string s) { Console.WriteLine("G " + s); return true; }
    static void A(string s) { Console.WriteLine(s); }
    static void M(int v, bool c)
    {

        /*@a*/if (v == 1) { A("a1"); } else { A("aE"); }
        if (v == 2) { A("a2"); }
        /*@b*/if (v == 1) { A("b1"); }
        if (v == 2) { A("b2"); } else { A("bE"); }
        /*@c*/if (v == 1) { A("c1"); }
        if (v == 2) { A("c2"); } else if (v == 3) { A("c3"); } else { A("cE"); }
        /*@d*/if (v == 1) { A("d1"); } else if (v == 3) { A("d3"); } else { A("dE"); }
        if (v == 2) { A("d2"); }
        /*@e*/if (v == 1) { A("e1"); }
        if (v == 2) if (c) A("e2c"); else A("e2E");
        /*@f*/if (v == 1) { A("f1"); }
        if (v == 2) { A("f2"); } else if (v == 3) if (c) A("f3c"); else A("f3E");
        /*@g*/if (v == 1) { A("g1"); }
        if (v == 2) { A("g2"); } else { if (v == 3) { A("g3"); } }
        /*@h*/if (v == 1) { A("h1"); } else { }
        if (v == 2) { A("h2"); }
        /*@i*/if (v == 1) { A("i1"); }
        if (v == 2) { A("i2"); } else ;

    }
    static void Main()
    {
        for (var i = 0; i < 5; i++) for (var j = 0; j < 2; j++) M(i, j == 1);
    }
}
