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
                if (o is int managed)
                {
                    W(managed);
                }
            }
            W("after");
        }
        {
            /*@b*/if (a)
            {
                if (o is int managed)
                {
                    W(managed);
                }
            }
        }
        {
            /*@c*/if (a)
                if (Get(out Func<object, string> managed))
                    W(managed(1));
            W("after");
        }
    }
    static bool Get(out Func<object, string> f) { f = x => "dlg"; return true; }
}
