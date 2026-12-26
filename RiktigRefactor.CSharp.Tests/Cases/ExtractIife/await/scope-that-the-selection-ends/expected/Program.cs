using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static readonly AsyncLocal<string> user = new AsyncLocal<string>();

    class Scope : IDisposable
    {
        readonly string before = user.Value;

        public void Dispose() => user.Value = before;
    }

    static Scope BeginScope(string name)
    {
        return new Scope();
    }

    static async Task<string> Run()
    {
        var log = "";
        log = await ((Func<string, Task<string>>)(static async (log) =>
        {
            using (BeginScope("ann"))
            {
                await Task.Yield();
                log += "in ";
            }
            return log;
        }))(log);

        return log + user.Value;
    }

    static void Main()
    {
        Check(Run().GetAwaiter().GetResult(), "in ");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
