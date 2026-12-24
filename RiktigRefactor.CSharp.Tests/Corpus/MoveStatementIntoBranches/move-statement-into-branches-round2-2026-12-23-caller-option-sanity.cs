// ATTACK b - --allow-caller-info-changes
using System;
using System.Runtime.CompilerServices;
class P
{
    static void Check(bool v, [CallerArgumentExpression("v")] string e = "", [CallerMemberName] string m = "", [CallerFilePath] string f = "") => Console.WriteLine("[" + e.Length + "]" + m + System.IO.Path.GetFileName(f));
    static void Check1(bool v, [CallerArgumentExpression("v")] string e = "") => Console.WriteLine("[" + e + "]");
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
        /*@a*/Check(a <
            b);
        if (a > 0)
        {
            Console.WriteLine("pos");
        }
        else
        {
            Console.WriteLine("neg");
        }
        /*@b*/Check1(a < b && @"x
  y".Length > 0 && $"""
            q{a}
            """.Length > 0);
    }
}
