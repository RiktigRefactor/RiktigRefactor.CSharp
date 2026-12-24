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
                if (o is int scoped)
                {
                    W(scoped);
                }
            }
            scoped Span<int> sp = stackalloc int[1]; W(sp.Length);
        }
        {
            /*@b*/if (a)
            {
                if (o is int scoped)
                {
                    W(scoped);
                }
            }
        }
        {
            /*@c*/if (a)
                if (Get(out Func<object, string> scoped))
                    W(scoped(1));
            scoped Span<int> sp = stackalloc int[1]; W(sp.Length);
        }
    }
    static bool Get(out Func<object, string> f) { f = x => "dlg"; return true; }
}
