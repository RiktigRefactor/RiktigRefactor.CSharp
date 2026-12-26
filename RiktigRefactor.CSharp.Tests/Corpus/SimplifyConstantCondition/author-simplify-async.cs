// ATTACK a -
// ATTACK b -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static async System.Threading.Tasks.Task<int> F() { /*@a*/if (false) { await System.Threading.Tasks.Task.Yield(); } throw new InvalidOperationException("late"); }
    static async System.Threading.Tasks.Task<int> G() { /*@b*/if (true) { await System.Threading.Tasks.Task.Yield(); return 3; } else { return 4; } }
    static void Main() { var t = F(); Console.WriteLine(t.IsFaulted); Console.WriteLine(G().GetAwaiter().GetResult()); }
}
