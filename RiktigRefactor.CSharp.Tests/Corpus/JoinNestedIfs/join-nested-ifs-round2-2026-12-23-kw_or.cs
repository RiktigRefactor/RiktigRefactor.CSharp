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
                if (o is int or)
                {
                    W(or);
                }
            }
            W(o is 1 or 3);
        }
        {
            /*@b*/if (a)
            {
                if (o is int or)
                {
                    W(or);
                }
            }
        }
        {
            /*@c*/if (a)
                if (Get(out Func<object, string> or))
                    W(or(1));
            W(o is 1 or 3);
        }
    }
    static bool Get(out Func<object, string> f) { f = x => "dlg"; return true; }
}
