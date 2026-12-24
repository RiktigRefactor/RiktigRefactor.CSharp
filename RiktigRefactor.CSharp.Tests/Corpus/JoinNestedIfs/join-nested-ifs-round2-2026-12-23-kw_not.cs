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
                if (o is int not)
                {
                    W(not);
                }
            }
            W(o is not null);
        }
        {
            /*@b*/if (a)
            {
                if (o is int not)
                {
                    W(not);
                }
            }
        }
        {
            /*@c*/if (a)
                if (Get(out Func<object, string> not))
                    W(not(1));
            W(o is not null);
        }
    }
    static bool Get(out Func<object, string> f) { f = x => "dlg"; return true; }
}
