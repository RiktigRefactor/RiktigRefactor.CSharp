using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static string log = "";

    static async Task Send(int id)
    {
        if (id < 0)
        {
            await ((Func<Task>)(static async () =>
            {
                await Task.Yield();
                log += "minus ";
                return;
            }))();
            return;
        }

        log += id + " ";
    }

    static string Run()
    {
        Send(-1).GetAwaiter().GetResult();
        Send(3).GetAwaiter().GetResult();
        return log;
    }

    static void Main()
    {
        Check(Run(), "minus 3 ");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
