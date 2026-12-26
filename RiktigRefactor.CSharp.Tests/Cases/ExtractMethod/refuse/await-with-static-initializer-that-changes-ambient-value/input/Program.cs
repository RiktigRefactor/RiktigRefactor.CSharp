using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static readonly AsyncLocal<int> depth = new AsyncLocal<int>();

    class Holder
    {
        public static int Number = depth.Value = 7;
    }

    static async Task<int> Run()
    {
        /*[*/_ = Holder.Number;
        await Task.Yield();/*]*/
        return depth.Value;
    }

    static void Main()
    {
        Check(Run().GetAwaiter().GetResult(), 7);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
