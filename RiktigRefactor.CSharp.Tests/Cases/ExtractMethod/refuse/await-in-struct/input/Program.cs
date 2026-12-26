using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    struct Counter
    {
        int count;

        public async Task<int> Next()
        {
            /*[*/count++;
            await Task.Yield();/*]*/
            return count;
        }
    }

    static int Run() => new Counter().Next().GetAwaiter().GetResult();

    static void Main()
    {
        Check(Run(), 1);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
