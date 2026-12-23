// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
// ATTACK i -
// ATTACK j -
// ATTACK k -
// ATTACK l -
// ATTACK m -
// ATTACK n -
// ATTACK o -
// ATTACK p -
// ATTACK q -
using System;
class P
{
    static int n;
    static bool G(string s) { Console.WriteLine("G " + s); return true; }
    static void A(string s) { Console.WriteLine(s); }
    static void M(int v, bool c)
    {

        /*@a*/if (v == 1) if (c) A("a1");
        if (v == 2) { A("a2"); }
        /*@b*/if (v == 1) A("b1");
        if (v == 2) { A("b2"); }
        /*@c*/if (v == 1) while (c) if (n++ % 2 == 0) break;
        if (v == 2) { A("c2"); }
        /*@d*/if (v == 1) foreach (var q in "ab") if (c) A("d1");
        if (v == 2) { A("d2"); }
        /*@e*/if (v == 1) lock (typeof(P)) if (c) A("e1");
        if (v == 2) { A("e2"); }
        /*@f*/if (v == 0) { A("f0"); } else if (v == 1) if (c) A("f1");
        if (v == 2) { A("f2"); }
        /*@g*/if (v == 1) for (var k = 0; k < 1; k++) if (c) A("g1");
        if (v == 2) { A("g2"); }
        /*@h*/if (v == 1) using (null) if (c) A("h1");
        if (v == 2) { A("h2"); }
        /*@i*/if (v == 1) checked { if (c) A("i1"); }
        if (v == 2) { A("i2"); }
        /*@j*/if (v == 1) ;
        if (v == 2) { A("j2"); }
        /*@k*/if (v == 1) try { A("k1"); } finally { }
        if (v == 2) { A("k2"); }
        /*@l*/if (v == 1) do if (c) A("l1"); while (false);
        if (v == 2) { A("l2"); }
        /*@m*/if (v == 1) switch (v) { default: if (c) A("m1"); break; }
        if (v == 2) { A("m2"); }
        /*@n*/if (v == 1) if (c) A("n1"); else if (v == 7) A("n7");
        if (v == 2) { A("n2"); }
        /*@o*/if (v == 1) { A("o1"); }
        if (v == 2) A("o2");
        /*@p*/if (v == 1) { A("p1"); } else if (v == 3) A("p3");
        if (v == 2) A("p2");
        /*@q*/if (v == 1) unsafe { if (c) A("q1"); }
        if (v == 2) { A("q2"); }

    }
    static void Main()
    {
        for (var i = 0; i < 5; i++) for (var j = 0; j < 2; j++) M(i, j == 1);
    }
}
