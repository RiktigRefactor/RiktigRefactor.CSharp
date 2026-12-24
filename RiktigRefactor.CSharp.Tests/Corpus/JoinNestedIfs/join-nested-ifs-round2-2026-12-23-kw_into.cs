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
                if (o is int into)
                {
                    W(into);
                }
            }
            W((from z in new[] { 1 } select z into y select y).First());
        }
        {
            /*@b*/if (a)
            {
                if (o is int into)
                {
                    W(into);
                }
            }
        }
        {
            /*@c*/if (a)
                if (Get(out Func<object, string> into))
                    W(into(1));
            W((from z in new[] { 1 } select z into y select y).First());
        }
    }
    static bool Get(out Func<object, string> f) { f = x => "dlg"; return true; }
}
