// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
using System;
using System.Linq;
class P
{
    static string M(int i) => "P.M(int)";
    static string M(object o) => "P.M(object)";
    static string G<T>(T t) => "P.G";
    static void T(object s) => Console.WriteLine(s);
    static void A(bool c)
    {
        if (c)
        {
            T(M("x"));
            string M(string s) => "local M";
        }
        else
        {
            T("e");
        }
        /*@a*/T(M(1));
    }
    static void B(bool c)
    {
        if (c)
        {
            T("t");
        }
        else
        {
            static string G<T>(T t) => "local G";
            T(G(1));
        }
        /*@b*/T(new[] { 1 }.Select(G).First());
    }
    static void C(bool c)
    {
        if (c)
        {
            T("t");
        }
        else
        {
            string M(int i) => "local M";
            T(M(0));
        }
        /*@c*/T(nameof(M));
    }
    static void D(bool c)
    {
        if (c)
        {
            T("t");
        }
        else
        {
            string ToString() => "local ToString";
            T(ToString());
        }
        /*@d*/T(new P().ToString() + 1.ToString());
    }
    static void E(bool c)
    {
        if (c)
        {
            T("t");
        }
        else
        {
            void T(string s) => Console.WriteLine("local T " + s);
            T("e");
        }
        /*@e*/P.T("qualified");
    }
    static void Main() { foreach (var c in new[] { true, false }) { A(c); B(c); C(c); D(c); E(c); } }
}
