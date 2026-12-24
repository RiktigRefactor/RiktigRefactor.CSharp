// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static async System.Threading.Tasks.Task<int> F(int /*@a*/x) { await System.Threading.Tasks.Task.Yield(); return x; }
    static void Main()
    {
        Console.WriteLine(F(5).Result);
    }
}
