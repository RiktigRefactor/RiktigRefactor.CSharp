// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
public class P
{
    static async IAsyncEnumerable<int> M(bool c)
    {
            await Task.Yield();
            /*@a*/if (c)
            {
                Console.WriteLine("t");
                yield return 7;
            }
            else
            {
                Console.WriteLine("f");
                yield return 7;
            }
    }
    static async Task Go(bool c) { await foreach (var v in M(c)) Console.WriteLine(v); }
    static void Main()
    {
        foreach (var c in new[] { true, false })
        {
            Go(c).Wait();
        }
    }
}
