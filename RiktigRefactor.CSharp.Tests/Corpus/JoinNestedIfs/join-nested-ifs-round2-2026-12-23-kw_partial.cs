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
                if (o is int partial)
                {
                    W(partial);
                }
            }
            W("after");
        }
        {
            /*@b*/if (a)
            {
                if (o is int partial)
                {
                    W(partial);
                }
            }
        }
        {
            /*@c*/if (a)
                if (Get(out Func<object, string> partial))
                    W(partial(1));
            W("after");
        }
    }
    static bool Get(out Func<object, string> f) { f = x => "dlg"; return true; }
}
