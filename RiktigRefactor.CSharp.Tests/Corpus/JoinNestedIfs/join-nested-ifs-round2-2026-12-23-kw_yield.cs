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
                if (o is int yield)
                {
                    W(yield);
                }
            }
            foreach (var z in It()) W(z); IEnumerable<int> It() { yield return 1; }
        }
        {
            /*@b*/if (a)
            {
                if (o is int yield)
                {
                    W(yield);
                }
            }
        }
        {
            /*@c*/if (a)
                if (Get(out Func<object, string> yield))
                    W(yield(1));
            foreach (var z in It()) W(z); IEnumerable<int> It() { yield return 1; }
        }
    }
    static bool Get(out Func<object, string> f) { f = x => "dlg"; return true; }
}
