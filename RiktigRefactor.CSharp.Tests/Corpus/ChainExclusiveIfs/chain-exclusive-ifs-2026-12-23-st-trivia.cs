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
        /*@d*/if (v == 1) { A("d1"); }
        #region r
        if (v == 2) { A("d2"); }
        #endregion
        /*@e*/if (v == 1) { A("e1"); }
        #pragma warning disable CS0162
        if (v == 2) { A("e2"); }
        /*@f*/if (v == 1) { A("f1"); }
        #if true
        if (v == 2) { A("f2"); }
        #endif
        /*@g*/if (v == 1) { A("g1"); }
        #if false
        else { A("gE"); }
        #endif
        if (v == 2) { A("g2"); }
        /*@h*/if (v == 1) {
        #if NOPE
            v = 2;
        #endif
            A("h1"); }
        if (v == 2) { A("h2"); }
        /*@i*/if (v == 1) { A("i1"); }
        if (v == 2) {
        #if !NOPE
            A("i2");
        #endif
        }
        /*@j*/if (v == 1) { A("j1"); }
        #line 500
        if (v == 2) { A("j2"); }
        #line default
        /*@k*/if (v == 1) { A("k1"); }
        #nullable disable
        if (v == 2) { A("k2"); }
        #nullable restore
        /*@l*/if/*x*/(/*y*/v/*z*/==/*w*/1/*q*/)/*r*/{ A("l1"); }/*s*/if/*t*/(2 == v) A("l2");
        /*@m*/if (v == 1) { A("m1"); }
        /// <summary>doc</summary>
        if (v == 2) { A("m2"); }
        /*@n*/if (((v) == (1))) { A("n1"); }
        if ((2) == ((v))) { A("n2"); }
        /*@o*/if (v == 1) { A("o1"); }
if (v == 2) { A("o2"); }
        /*@p*/if (v == 1) {
            #region inner
            A("p1");
            #endregion
        }
        if (v == 2) { A("p2"); }

    }
    static void Main()
    {
        for (var i = 0; i < 5; i++) for (var j = 0; j < 2; j++) M(i, j == 1);
    }
}
