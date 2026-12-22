// ATTACK a value
// ATTACK b p2
// ATTACK c q2
// ATTACK d h2
// ATTACK e cond2
using System;
using System.Runtime.CompilerServices;
[InterpolatedStringHandler]
struct H
{
    public H(int a, int b, string prefix) { Console.Write(prefix); }
    public void AppendLiteral(string s) => Console.Write(s);
    public void AppendFormatted<T>(T t) => Console.Write(t);
}
class P
{
    static string Check(bool /*@a*/cond, [CallerArgumentExpression("cond")] string? expr = null) => expr ?? "null";
    static string Check2(bool /*@b*/p, [CallerArgumentExpression(nameof(p))] string? expr = null) => expr ?? "null";
    const string N = "q";
    static string Check3(bool /*@c*/q, [CallerArgumentExpression(N)] string? expr = null) => expr ?? "null";
    static void Log(string /*@d*/pre, [InterpolatedStringHandlerArgument("pre")] H h) => Console.WriteLine();
    static string Check4(bool cond, bool /*@e*/zz, [CallerArgumentExpression("cond")] string? expr = null) => expr ?? "null";
    static void Main()
    {
        Console.WriteLine(Check(1 > 0));
        Console.WriteLine(Check2(2 > 0));
        Console.WriteLine(Check3(3 > 0));
        Log(">", $"x{1}");
        Console.WriteLine(Check4(4 > 0, false));
    }
}
