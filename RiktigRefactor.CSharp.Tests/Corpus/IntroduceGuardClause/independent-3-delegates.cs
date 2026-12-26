// ATTACK a -
// ATTACK b -
// ATTACK c -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    static int Foo() => 1;
    static Func<int> F(bool c)
    {
        /*@a*/if (c)
        {
            L("c");
        }
        return Foo;
    }
    static Func<int> G(bool c)
    {
        int Local() => 2;
        /*@b*/if (c)
        {
            L("c");
        }
        return Local;
    }
    static object H(bool c)
    {
        /*@c*/if (c)
        {
            L("c");
        }
        return "lit" + 1.ToString();
    }
    static void Main() { L(ReferenceEquals(F(true), F(false))); L(F(true) == F(false)); L(G(true) == G(false)); L(ReferenceEquals(G(true), G(false))); L(ReferenceEquals(H(true), H(false))); }
}
