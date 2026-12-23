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
// ATTACK r -
// ATTACK s -
// ATTACK t -
// ATTACK u -
// ATTACK w -
// ATTACK x -
// ATTACK y -
// ATTACK z -
using System;
class P
{
    static int n;
    static bool G(string s) { Console.WriteLine("G " + s); return true; }
    static void A(string s) { Console.WriteLine(s); }
    static void M(int v, bool c)
    {

        /*@a*/if (v == 1) { A("a1"); } else if (G("a")) { A("aG"); }
        if (v == 2) { A("a2"); }
        /*@b*/if (v == 1) { A("b1"); }
        if (v == 2) { A("b2"); } else if (G("b")) { A("bG"); }
        /*@c*/if (v == 1) { A("c1"); } else if (c) { A("cc"); } else if (v == 3) { A("c3"); }
        if (v == 2) { A("c2"); }
        /*@d*/if (v == 1) { A("d1"); }
        if (v == 2 || c) { A("d2"); }
        /*@e*/if (v == 1 || c) { A("e1"); }
        if (v == 2) { A("e2"); }
        /*@f*/if (v == 1) { A("f1"); }
        if (v != 1) { A("f2"); }
        /*@g*/if (v == 1) { A("g1"); }
        if (v is 2) { A("g2"); }
        /*@h*/if (v is 1) { A("h1"); }
        if (v is 2) { A("h2"); }
        /*@i*/if (v == 1) { A("i1"); }
        if (v == 2 && G("i")) { A("i2"); }
        /*@j*/if (v == 1 && c) { A("j1"); }
        if (v == 2) { A("j2"); }
        /*@k*/if (v == 1) { A("k1"); }
        if (!(v == 1)) { A("k2"); }
        /*@l*/if (v == 1) { A("l1"); }
        if (v >= 1) { A("l2"); }
        /*@m*/if (v == 1) { A("m1"); }
        if (v.Equals(2)) { A("m2"); }
        /*@n*/if (v == 1) { A("n1"); }
        if ((v == 2) == true) { A("n2"); }
        /*@o*/if (v == 1) { A("o1"); }
        if (v == 2 == c) { A("o2"); }
        /*@p*/if (v == 1) { A("p1"); }
        if (c) { A("p2"); }
        /*@q*/if (v == 1) { A("q1"); }
        if (true) { A("q2"); }
        /*@r*/if (v == 1) { A("r1"); }
        if (v == 2 | c) { A("r2"); }
        /*@s*/if (v == 1) { A("s1"); }
        if (v == 2 ^ c) { A("s2"); }
        /*@t*/if (v == 1) { A("t1"); }
        if (v == 2 ? true : c) { A("t2"); }
        /*@u*/if (v == 1) { A("u1"); }
        if (v is 2 or 1) { A("u2"); }
        /*@w*/if (v == 1) { A("w1"); }
        if (v == (c ? 1 : 2)) { A("w2"); }
        /*@x*/if (v == 1) { A("x1"); }
        if (v++ == 2) { A("x2"); }
        /*@y*/if (v == 1) { A("y1"); }
        if ((v = 2) == 2) { A("y2"); }
        /*@z*/if (v == 1) { A("z1"); }
        if (v == n) { A("z2"); }

    }
    static void Main()
    {
        for (var i = 0; i < 5; i++) for (var j = 0; j < 2; j++) M(i, j == 1);
    }
}
