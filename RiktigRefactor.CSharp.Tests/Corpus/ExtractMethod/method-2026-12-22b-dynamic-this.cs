// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
// ATTACK e Extracted
// ATTACK f Extracted
// ATTACK g Extracted
using System;
using System.Collections.Generic;
class P
{
    int f = 1;
    static void M(int x) => Console.WriteLine("static M(int)");
    void M(string s) => Console.WriteLine("inst M(string) " + f);
    static void N(int x) => Console.WriteLine("N(int)");
    static void N(object x) => Console.WriteLine("N(object)");
    static void B(byte x) => Console.WriteLine("B(byte)");
    void Run()
    {
        dynamic d = 5, s = "s";
        /*[a*/M(d); M(s);/*]a*/
        var list = new List<dynamic> { 1, "x" };
        /*[b*/N(list[0]);/*]b*/
        var t = (d, 1);
        /*[c*/N(t.Item1);/*]c*/
        object o = 7;
        /*[d*/N((dynamic)o);/*]d*/
        dynamic[] da = { 1 };
        /*[e*/foreach (var q in da) N(q);/*]e*/
        Console.WriteLine(/*[f*/d + f/*]f*/);
        var r = /*[g*/list[0] + 1/*]g*/;
        N(r);
    }
    static void Main() { new P().Run(); }
}
