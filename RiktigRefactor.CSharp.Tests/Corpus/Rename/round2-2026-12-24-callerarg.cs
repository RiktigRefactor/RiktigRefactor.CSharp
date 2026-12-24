// ATTACK cae ok
// ATTACK cae2 ok2
using System;
using System.Runtime.CompilerServices;
static class Program
{
    static void Check(bool /*@cae*/condition, [CallerArgumentExpression("condition")] string text = "none") => Console.WriteLine(condition + " " + text);
    static void Check2(bool /*@cae2*/condition, [CallerArgumentExpression(nameof(condition))] string text = "none") => Console.WriteLine(condition + " " + text);
    static void Main()
    {
        int a = 1;
        Check(a > 0);
        Check2(a > 0);
    }
}
