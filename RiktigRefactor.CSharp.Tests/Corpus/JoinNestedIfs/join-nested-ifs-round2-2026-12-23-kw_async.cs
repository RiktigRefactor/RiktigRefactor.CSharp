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
                if (o is int async)
                {
                    W(async);
                }
            }
            Func<System.Threading.Tasks.Task<int>> af = async () => { await System.Threading.Tasks.Task.Yield(); return 1; }; W(af().Result);
        }
        {
            /*@b*/if (a)
            {
                if (o is int async)
                {
                    W(async);
                }
            }
        }
        {
            /*@c*/if (a)
                if (Get(out Func<object, string> async))
                    W(async(1));
            Func<System.Threading.Tasks.Task<int>> af = async () => { await System.Threading.Tasks.Task.Yield(); return 1; }; W(af().Result);
        }
    }
    static bool Get(out Func<object, string> f) { f = x => "dlg"; return true; }
}
