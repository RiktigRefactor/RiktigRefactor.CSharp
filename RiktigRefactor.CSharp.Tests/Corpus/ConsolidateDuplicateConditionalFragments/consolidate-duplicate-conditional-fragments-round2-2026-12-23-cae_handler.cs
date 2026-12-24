// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    [InterpolatedStringHandler]
    public ref struct H { public string S; public H(int a, int b) { S = ""; } public void AppendLiteral(string s) { } public void AppendFormatted<T>(T v, [CallerArgumentExpression("v")] string e = "") { S += e; } }
    static void Show(H h) => Console.WriteLine(h.S);
    static void Run(bool c)
    {
        int n = 0;
        /*@a*/if (c)
        {
            n++;
            Show($"{n +
                1}");
        }
        else
        {
            n--;
            Show($"{n +
                1}");
        }
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
