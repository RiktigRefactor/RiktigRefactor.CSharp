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
                if (o is int on)
                {
                    W(on);
                }
            }
            W((from z in new[] { 1 } join y in new[] { 1 } on z equals y select y).First());
        }
        {
            /*@b*/if (a)
            {
                if (o is int on)
                {
                    W(on);
                }
            }
        }
        {
            /*@c*/if (a)
                if (Get(out Func<object, string> on))
                    W(on(1));
            W((from z in new[] { 1 } join y in new[] { 1 } on z equals y select y).First());
        }
    }
    static bool Get(out Func<object, string> f) { f = x => "dlg"; return true; }
}
