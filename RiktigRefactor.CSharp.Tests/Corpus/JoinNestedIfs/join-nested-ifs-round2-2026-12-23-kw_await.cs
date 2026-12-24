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
                if (o is int await)
                {
                    W(await);
                }
            }
            W(1);
        }
        {
            /*@b*/if (a)
            {
                if (o is int await)
                {
                    W(await);
                }
            }
        }
        {
            /*@c*/if (a)
                if (Get(out Func<object, string> await))
                    W(await(1));
            W(1);
        }
    }
    static bool Get(out Func<object, string> f) { f = x => "dlg"; return true; }
}
