// ATTACK a second
// ATTACK b second
// ATTACK c second
// ATTACK d second
// ATTACK e second
using System;
class P
{
    static string F(object o) => "object";
    static string F(string s) => "string";
    static string F(int s) => "int";
    static void A()
    {
        var t = (a: 1, b: 2); Console.WriteLine(t.a);
        /*@a*/t = (b: 3, a: 4);
        Console.WriteLine(t.a);
    }
    static void B()
    {
        var d = (dynamic)1; Console.WriteLine(F(d));
        /*@b*/d = (object)"s";
        Console.WriteLine(F(d));
    }
    static void C()
    {
        var o = new object(); Console.WriteLine(F(o));
        /*@c*/o = (dynamic)"s";
        Console.WriteLine(F(o));
    }
    static void D()
    {
        var t = (a: 1, b: 2); Console.WriteLine(t.a);
        /*@d*/t = (b: 3, a: 4);
        var u = new[] { t };
        Console.WriteLine(u[0].a);
        dynamic dd = t;
        Console.WriteLine(dd.Item1);
    }
    static void E()
    {
        var x = 1; Console.WriteLine(x);
        /*@e*/(x) = 2;
        Console.WriteLine(x);
        (x) = 3;
        Console.WriteLine(x);
    }
    static void Main() { A(); B(); C(); D(); E(); }
}
