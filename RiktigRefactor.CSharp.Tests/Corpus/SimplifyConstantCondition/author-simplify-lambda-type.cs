// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void M(Func<long> f) => Console.WriteLine("long");
    static void M(Func<int> f) => Console.WriteLine("int");
    static void A(Action f) => Console.WriteLine("action");
    static void A(Func<int> f) => Console.WriteLine("func");
    static void L(Action<string> f) => Console.WriteLine("string");
    static void L(Action<object> f) => Console.WriteLine("object");
    static void Main()
    {
        var f = () => { /*@a*/if (false) { return 1L; } return 1; };
        Console.WriteLine(f().GetType());
        M(() => { /*@b*/if (false) { return 1L; } return 1; });
        A(() => { /*@c*/if (false) { return 1; } throw new Exception(); });
        L(x => { /*@d*/if (false) { Console.WriteLine(x.Length); } });
        new C(x => { /*@e*/if (false) { Console.WriteLine(x.Length); } });
        A(() => { /*@f*/if (true) { return 1; } });
        var g = () => { /*@g*/if (true) { return 1; } else { return 2; } };
        Console.WriteLine(g());
    }
    class C { public C(Action<string> f) => Console.WriteLine("c-string"); public C(Action<object> f) => Console.WriteLine("c-object"); }
}
