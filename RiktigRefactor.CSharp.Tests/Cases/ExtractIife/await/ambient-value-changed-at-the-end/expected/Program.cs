using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static readonly AsyncLocal<string> user = new AsyncLocal<string>();

    static async Task Work(string name)
    {
        if (name != "")
        {
            await ((Func<string, Task>)(static async (name) =>
            {
                user.Value = name;
                await Task.Yield();
            }))(name);
        }
    }

    static async Task<string> Run()
    {
        user.Value = "root";
        await Work("ann");
        return user.Value;
    }

    static void Main()
    {
        Check(Run().GetAwaiter().GetResult(), "root");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
