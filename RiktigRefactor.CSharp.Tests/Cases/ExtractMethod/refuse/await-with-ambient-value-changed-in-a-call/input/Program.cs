using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static readonly AsyncLocal<string> user = new AsyncLocal<string>();

    static void Login(string name)
    {
        Remember(name);
    }

    static string Remember(string name) => user.Value = name;

    static async Task<string> Run()
    {
        user.Value = "root";
        /*[*/Login("ann");
        await Task.Yield();/*]*/
        return user.Value;
    }

    static void Main()
    {
        Check(Run().GetAwaiter().GetResult(), "ann");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
