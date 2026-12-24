// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static async System.Threading.Tasks.Task T()
    {
        var /*@a*/value = c;
        Console.WriteLine(await G() + value);
    }
    static int c = 1;
    static async System.Threading.Tasks.Task<int> G() { c = 5; await System.Threading.Tasks.Task.Yield(); return 0; }
    static void Main()
    {
        T().Wait();
    }
}
