// ATTACK a -
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

using System.Text;
[InterpolatedStringHandler] ref struct H { StringBuilder sb; public H(int lit, int holes) { sb = new StringBuilder(); } public void AppendLiteral(string s) => sb.Append(s); public void AppendFormatted<T>(T v, [CallerArgumentExpression("v")] string e = "") => sb.Append("[" + e + "=" + v + "]"); public override string ToString() => sb.ToString(); }
static class X { public static void Log(H h) => Console.WriteLine(h.ToString()); }
class P
{
    static void T(object s) => Console.WriteLine(s);
    static async Task Main()
    {
        int a = 1, b = 2;
        await Task.Yield();
        if (a > 0)
        {
            T("pos");
        }
        else
        {
            T("neg");
        }
        /*@a*/X.Log($"""
                v {a +
                   b} end
                """);
    }
}
