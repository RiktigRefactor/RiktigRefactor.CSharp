// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
// ATTACK i -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    enum Color { None, Red }
    static string B() => "b";
    static int Five()
    {
        L("five");
        return 5;
    }
    static int Zero() => 0;
    static bool Yes() => true;
    static string Pick(short s) => "short";
    static string Pick(long l) => "long";
    static string Kind(object o) => "object";
    static string Kind(Color c) => "color";
    static void Main()
    {
        var a = "a" + /*@a*/B();
        L(ReferenceEquals(a, "ab"));
        uint u = 0;
        var b = u - /*@b*/Five();
        L(b);
        L(b.GetType().Name);
        var c = Pick(/*@c*/Five());
        L(c);
        var d = Kind(/*@d*/Zero());
        L(d);
        var e = $"{/*@e*/B()}";
        L(ReferenceEquals(e, "b"));
        byte by = 1;
        var f = true ? /*@f*/Five() : by;
        L(f.GetType().Name);
        long g = int.MaxValue + /*@g*/Five();
        L(g);
        var h = /*@h*/Yes() ? 1 : 2.5;
        L(h);
        object i = /*@i*/Five();
        L(i is int);
    }
}
