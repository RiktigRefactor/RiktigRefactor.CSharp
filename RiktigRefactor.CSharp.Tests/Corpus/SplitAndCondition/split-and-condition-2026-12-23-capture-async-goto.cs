// ATTACK a -
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
class P
{
    static bool F(int n, out int v) { v = n; return true; }
    static async Task Run(List<Func<int>> fs)
    {
        int n = 0;
    top:
        n++;
        await Task.Yield();
        /*@a*/if (n < 4 && F(n, out var x))
        {
            fs.Add(() => x);
            await Task.Yield();
            goto top;
        }
    }
    static void Main()
    {
        var fs = new List<Func<int>>();
        Run(fs).GetAwaiter().GetResult();
        foreach (var f in fs) Console.WriteLine(f());
    }
}
