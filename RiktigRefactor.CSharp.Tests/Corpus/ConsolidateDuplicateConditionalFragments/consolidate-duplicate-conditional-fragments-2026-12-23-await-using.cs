// ATTACK a -
// ATTACK b -
// ATTACK d -
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
class P
{
    static void T(object? o) => Console.WriteLine(o);

    class D : IAsyncDisposable { string n; public D(string n) { this.n = n; } public ValueTask DisposeAsync() { T("dispose " + n); return default; } }
    static void Main()
    {
        Run(true).GetAwaiter().GetResult(); Run(false).GetAwaiter().GetResult();
    }
    static async Task Run(bool c)
    {

        /*@a*/if (c)
        {
            await using var d = new D("a");
            T("S");
        }
        else
        {
            T("S");
        }
        /*@b*/if (c)
        {
            await using (var d = new D("b")) { T("in"); }
            await Task.Yield();
            T("S");
        }
        else
        {
            T("S");
        }
        /*@d*/if (c)
        {
            L: await using var d = new D("d");
            T("S");
        }
        else
        {
            T("S");
        }
    }
}
