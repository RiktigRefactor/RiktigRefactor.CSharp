// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
using System;
class P
{
    static int n;
    static bool G(string s) { Console.WriteLine("G " + s); return true; }
    static void A(string s) { Console.WriteLine(s); }
    static void M(int v, bool c)
    {

        for (var k = 0; k < 2; k++)
        {
            /*@a*/if (v == 1) { A("a1"); continue; }
            if (v == 2) { A("a2"); break; }
            A("a-end");
        }
        try
        {
            /*@b*/if (v == 1) { A("b1"); throw new Exception("x"); }
            if (v == 2) { A("b2"); throw new InvalidOperationException("y"); }
        }
        catch (Exception e) { A(e.Message); }
        n = 0;
        again:
        /*@c*/if (v == 1) { A("c1"); if (n++ < 2) goto again; }
        if (v == 2) { A("c2"); if (n++ < 2) goto again; }
        switch (v)
        {
            case 1:
            case 2:
                /*@d*/if (v == 1) { A("d1"); goto case 3; }
                if (v == 2) { A("d2"); goto default; }
                break;
            case 3: A("case3"); break;
            default: A("default"); break;
        }
        /*@e*/if (v == 1) { A("e1"); goto skip; }
        if (v == 2) { A("e2"); }
        skip:
        /*@f*/if (v == 1) { A("f1"); return; }
        if (v == 2) { A("f2"); return; }
        A("end");

    }
    static void Main()
    {
        for (var i = 0; i < 5; i++) for (var j = 0; j < 2; j++) M(i, j == 1);
    }
}
