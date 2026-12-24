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
                if (o is int let)
                {
                    W(let);
                }
            }
            W((from z in new[] { 1 } let y = z select y).First());
        }
        {
            /*@b*/if (a)
            {
                if (o is int let)
                {
                    W(let);
                }
            }
        }
        {
            /*@c*/if (a)
                if (Get(out Func<object, string> let))
                    W(let(1));
            W((from z in new[] { 1 } let y = z select y).First());
        }
    }
    static bool Get(out Func<object, string> f) { f = x => "dlg"; return true; }
}
