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

        if (c)
            /*@a*/if (v == 1) { A("a1"); }
        if (v == 2) { A("a2"); }
        if (c) { }
        else
            /*@b*/if (v == 1) { A("b1"); }
        if (v == 2) { A("b2"); }
        foreach (var q in "ab")
            /*@c*/if (v == 1) { A("c1"); }
        if (v == 2) { A("c2"); }
        L1:
        /*@d*/if (v == 1) { A("d1"); }
        if (v == 2) { A("d2"); }
        /*@e*/if (v == 1) { A("e1"); }
        L2:
        if (v == 2) { A("e2"); }
        /*@f*/if (v == 1) { A("f1"); };
        if (v == 2) { A("f2"); }
        /*@g*/if (v == 1) { A("g1"); }
        { if (v == 2) { A("g2"); } }
        {
            /*@h*/if (v == 1) { A("h1"); }
        }
        if (v == 2) { A("h2"); }
        /*@i*/if (v == 1) { A("i1"); }
        A("between");
        if (v == 2) { A("i2"); }
        /*@j*/if (v == 1) { A("j1"); if (v == 1) { A("j1in"); } }
        if (v == 2) { A("j2"); }
        if (v == 0) { A("k0"); } else /*@k*/if (v == 1) { A("k1"); }
        if (v == 2) { A("k2"); }
        while (n++ % 2 == 0)
            /*@l*/if (v == 1) { A("l1"); }
        if (v == 2) { A("l2"); }
        /*@m*/if (v == 1) { A("m1"); }
        if (n < 0) goto L1;
        if (n < 0) goto L2;
        switch (v)
        {
            case 1:
                /*@n*/if (v == 1) { A("n1"); }
                break;
            case 2:
                if (v == 2) { A("n2"); }
                break;
        }
        /*@o*/if (v == 1) { A("o1"); }
        void LF() { }
        if (v == 2) { A("o2"); }
        /*@p*/if (v == 1) { A("p1"); }
        int decl = 0;
        if (v == 2) { A("p2" + decl); }
        /*@q*/if (v == 1) { A("q1"); }

    }
    static void Main()
    {
        for (var i = 0; i < 5; i++) for (var j = 0; j < 2; j++) M(i, j == 1);
    }
}
