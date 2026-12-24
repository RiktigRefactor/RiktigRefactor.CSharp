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
                if (o is int select)
                {
                    W(select);
                }
            }
            W((from z in new[] { 1 } select z).First());
        }
        {
            /*@b*/if (a)
            {
                if (o is int select)
                {
                    W(select);
                }
            }
        }
        {
            /*@c*/if (a)
                if (Get(out Func<object, string> select))
                    W(select(1));
            W((from z in new[] { 1 } select z).First());
        }
    }
    static bool Get(out Func<object, string> f) { f = x => "dlg"; return true; }
}
