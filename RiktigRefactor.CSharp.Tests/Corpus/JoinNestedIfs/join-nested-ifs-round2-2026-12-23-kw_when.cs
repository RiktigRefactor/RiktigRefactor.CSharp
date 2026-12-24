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
                if (o is int when)
                {
                    W(when);
                }
            }
            try { throw new Exception("e"); } catch (Exception e) when (e.Message == "e") { W("when"); }
        }
        {
            /*@b*/if (a)
            {
                if (o is int when)
                {
                    W(when);
                }
            }
        }
        {
            /*@c*/if (a)
                if (Get(out Func<object, string> when))
                    W(when(1));
            try { throw new Exception("e"); } catch (Exception e) when (e.Message == "e") { W("when"); }
        }
    }
    static bool Get(out Func<object, string> f) { f = x => "dlg"; return true; }
}
