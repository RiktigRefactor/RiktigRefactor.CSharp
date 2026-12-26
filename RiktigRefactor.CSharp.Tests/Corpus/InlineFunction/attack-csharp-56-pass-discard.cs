// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    static int Area(int width, int height)
    {
        var scale = 2;
        return width * height * scale;
    }
    static int Plain(int width) => width;
    static void A()
    {
        int _ = 5;
        /*@a*/Area(2, 3);
        L(_);
    }
    static void B()
    {
        Action<int> act = _ =>
        {
            /*@b*/Area(2, 3);
            L(_);
        };
        act(7);
    }
    static void C(int _)
    {
        /*@c*/Plain(3);
        L(_);
    }
    static void D()
    {
        /*@d*/Area(4, 5);
        L("d");
    }
    static void E()
    {
        var _ = "text";
        /*@e*/Area(4, 5);
        L(_);
    }
    static void Main() { A(); B(); C(1); D(); E(); }
}
