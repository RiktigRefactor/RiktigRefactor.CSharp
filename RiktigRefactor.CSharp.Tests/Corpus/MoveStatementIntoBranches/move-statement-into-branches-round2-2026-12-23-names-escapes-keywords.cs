// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
using System;
using System.Threading.Tasks;
class P
{
    static int x = 1, @class = 2, await = 3, var = 4, dynamic = 5;
    static void T(object s) => Console.WriteLine(s);
    static void A(bool c)
    {
        if (c)
        {
            int \u0078 = 100;
            T(x);
        }
        else
        {
            T("e");
        }
        /*@a*/T(@x);
    }
    static void B(bool c)
    {
        if (c)
        {
            int @class = 100;
            T(@class);
        }
        else
        {
            T("e");
        }
        /*@b*/T(P.@class + @class);
    }
    static void C(bool c)
    {
        if (c)
        {
            int await = 100;
            T(await);
        }
        else
        {
            T("e");
        }
        /*@c*/T(await);
    }
    static void D(bool c)
    {
        if (c)
        {
            T("t");
        }
        else
        {
            string var = "local var";
            T(var);
        }
        /*@d*/foreach (var q in new[] { 1 }) { var z = q + var; T(z); }
    }
    static void E(bool c)
    {
        if (c)
        {
            T("t");
        }
        else
        {
            string dynamic = "local dyn";
            T(dynamic);
        }
        /*@e*/{ dynamic z = 1; T(z + dynamic); }
    }
    static void Main() { foreach (var c in new[] { true, false }) { A(c); B(c); C(c); D(c); E(c); } }
}
