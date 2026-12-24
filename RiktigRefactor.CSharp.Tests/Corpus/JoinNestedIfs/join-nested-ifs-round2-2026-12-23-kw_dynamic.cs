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
                if (o is int dynamic)
                {
                    W(dynamic);
                }
            }
            dynamic q = 1; W(q);
        }
        {
            /*@b*/if (a)
            {
                if (o is int dynamic)
                {
                    W(dynamic);
                }
            }
        }
        {
            /*@c*/if (a)
                if (Get(out Func<object, string> dynamic))
                    W(dynamic(1));
            dynamic q = 1; W(q);
        }
    }
    static bool Get(out Func<object, string> f) { f = x => "dlg"; return true; }
}
