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
                if (o is int record)
                {
                    W(record);
                }
            }
            W(new RR(1));
        }
        {
            /*@b*/if (a)
            {
                if (o is int record)
                {
                    W(record);
                }
            }
        }
        {
            /*@c*/if (a)
                if (Get(out Func<object, string> record))
                    W(record(1));
            W(new RR(1));
        }
    }
    static bool Get(out Func<object, string> f) { f = x => "dlg"; return true; }
}
