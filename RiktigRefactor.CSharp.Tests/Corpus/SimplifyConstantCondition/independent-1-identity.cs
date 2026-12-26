// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
using System;
using System.Collections.Generic;
class P
{
    int f = 3;
    Func<int> A()
    {
        return () => { /*@a*/if (false) { return f; } return 1; };
    }
    Action A2()
    {
        return () => { /*@b*/if (false) { Console.WriteLine(f); } };
    }
    static Action B(int v)
    {
        return () => { /*@c*/if (false) { Console.WriteLine(v); } };
    }
    static Action C(int v)
    {
        void L() { /*@d*/if (false) { Console.WriteLine(v); } }
        return L;
    }
    static List<Action> D()
    {
        var list = new List<Action>();
        int outer = 1;
        for (int i = 0; i < 2; i++)
        {
            list.Add(() => { /*@e*/if (false) { Console.WriteLine(outer); } });
        }
        return list;
    }
    static List<Action> E()
    {
        var list = new List<Action>();
        for (int i = 0; i < 2; i++)
        {
            int inner = i;
            list.Add(() => Console.WriteLine("k"));
            /*@f*/if (false) { list.Add(() => Console.WriteLine(inner)); }
        }
        return list;
    }
    static void Main()
    {
        var p = new P();
        Console.WriteLine(ReferenceEquals(p.A(), p.A()) + " " + p.A().Equals(p.A()) + " " + (p.A().Target == p));
        Console.WriteLine(ReferenceEquals(p.A2(), p.A2()) + " " + p.A2().Equals(p.A2()) + " " + (p.A2().Target == p));
        Console.WriteLine(ReferenceEquals(B(1), B(1)) + " " + B(1).Equals(B(1)));
        Console.WriteLine(ReferenceEquals(C(1), C(1)) + " " + C(1).Equals(C(1)));
        var d = D(); Console.WriteLine(ReferenceEquals(d[0], d[1]) + " " + d[0].Equals(d[1]));
        var e = E(); Console.WriteLine(ReferenceEquals(e[0], e[1]) + " " + e[0].Equals(e[1]));
    }
}
