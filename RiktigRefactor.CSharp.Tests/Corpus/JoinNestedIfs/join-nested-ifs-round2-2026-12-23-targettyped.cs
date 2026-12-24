// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
using System;
class P
{
    static bool T(string s) { Console.WriteLine(s); return true; }
    static void Main()
    {
        object o = 3; bool p = true; bool? nb = true; int n = 1;
        /*@a*/if (T("a"))
        {
            if (o switch { int => new(), _ => T("sw") })
            {
                Console.WriteLine("body a");
            }
        }
        /*@b*/if (T("b"))
        {
            if (p ? new() : T("c"))
            {
                Console.WriteLine("body b");
            }
        }
        /*@c*/if (nb == true)
        {
            if (nb.Value)
            {
                Console.WriteLine("body c");
            }
        }
        /*@d*/if (nb is true)
        {
            if (nb.GetValueOrDefault())
            {
                Console.WriteLine("body d");
            }
        }
        /*@e*/if (T("e"))
        {
            if (n switch { 1 => true, _ => throw new Exception() })
            {
                Console.WriteLine("body e");
            }
        }
        /*@f*/if (o switch { int => T("f1"), _ => false })
        {
            if (o switch { int => T("f2"), _ => false })
            {
                Console.WriteLine("body f");
            }
        }
        /*@g*/if (T("g"))
        {
            if (new())
            {
                Console.WriteLine("body g");
            }
        }
        /*@h*/if (Get<bool>())
        {
            if (Id(T("h")))
            {
                Console.WriteLine("body h");
            }
        }
    }
    static U Get<U>() where U : new() => typeof(U) == typeof(bool) ? (U)(object)true : new U();
    static U Id<U>(U u) => u;
}
