// ATTACK a -
using System;
using System.Runtime.CompilerServices;
using System.Text;
[InterpolatedStringHandler]
ref struct H
{
    StringBuilder sb;
    public H(int lit, int holes) { sb = new StringBuilder(); }
    public void AppendLiteral(string s) => sb.Append(s);
    public void AppendFormatted<T>(T v, [CallerArgumentExpression("v")] string e = "") => sb.Append("[" + e + "=" + v + "]");
    public override string ToString() => sb.ToString();
}
class P
{
    static void Log(H h) => Console.WriteLine(h.ToString());
    static void Main()
    {
        int a = 1, b = 2;
        if (a > 0)
        {
            Console.WriteLine("pos");
        }
        else
        {
            Console.WriteLine("neg");
        }
        /*@a*/Log($"v {a +
                b} end");
    }
}
