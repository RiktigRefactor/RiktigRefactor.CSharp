// ATTACK a -
// ATTACK b -
// ATTACK c -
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
using System;
class P
{
    static int n;
    static bool G(string s) { Console.WriteLine("G " + s); return true; }
    static void A(string s) { Console.WriteLine(s); }
    static void M(int v, bool c)
    {

        /*@a*/if (v == 1) { A("a1"); } if (v == 2) { A("a2"); }
        /*@b*/if (v == 1) { A("b1"); } /* c */ if (v == 2) { A("b2"); }
        /*@c*/if (v == 1) { A("c1"); } // tail
        // own line

        /* block */ if (v == 2) { A("c2"); }
        /*@l*/if/*x*/(/*y*/v/*z*/==/*w*/1/*q*/)/*r*/{ A("l1"); }/*s*/if/*t*/(2 == v) A("l2");
        /*@m*/if (v == 1) { A("m1"); }
        /// <summary>doc</summary>
        if (v == 2) { A("m2"); }
        /*@n*/if (((v) == (1))) { A("n1"); }
        if ((2) == ((v))) { A("n2"); }
        /*@o*/if (v == 1) { A("o1"); }
if (v == 2) { A("o2"); }
        /*@p*/if (v == 1)
        {
            A("p1");
        }	if (v == 2) { A("p2"); }
        /*@q*/if (v == 1) { A("q1"); } // else
        if (v == 2) { A("q2"); }
        /*@r*/if (v == 1) { A("r1"); }
        if (v == 2) { A("r2"); }
        if (v == 3) { A("r3"); }
        if (v == 1) { A("r1b"); }
        /*@s*/if (v
            == 1) { A("s1"); }
        if (
            v == 2) { A("s2"); }
        /*@t*/if (v == 1) { A("t1"); } else if (v == 3) { A("t3"); }
        if (v == 2) { A("t2"); } else if (v == 4) { A("t4"); }
        if/*@u*/ (v == 1) { A("u1"); }
        if (v == 2) { A("u2"); }

    }
    static void Main()
    {
        for (var i = 0; i < 5; i++) for (var j = 0; j < 2; j++) M(i, j == 1);
    }
}
