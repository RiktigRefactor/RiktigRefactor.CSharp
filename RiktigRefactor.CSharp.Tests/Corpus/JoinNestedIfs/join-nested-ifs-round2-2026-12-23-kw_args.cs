// ATTACK a -
// ATTACK b -
// ATTACK c -
using System;
using System.Collections.Generic;
using System.Linq;
record RR(int V);
class P
{
    static void W(object? o) { Console.WriteLine(o); }
    static void Main()
    {
        object o = 3; bool a = true;
        {
            /*@a*/if (a)
            {
                if (o is int args)
                {
                    W(args);
                }
            }
            W("after");
        }
        {
            /*@b*/if (a)
            {
                if (o is int args)
                {
                    W(args);
                }
            }
        }
        {
            /*@c*/if (a)
                if (Get(out Func<object, string> args))
                    W(args(1));
            W("after");
        }
    }
    static bool Get(out Func<object, string> f) { f = x => "dlg"; return true; }
}
