// ATTACK a Q
#define FOO
using System;
using System.Diagnostics;
class P
{
    [Conditional("FOO")] public static void /*@a*/L(string s) => Console.WriteLine(s);
    static string N() { Console.WriteLine("N"); return "x"; }
    static void Main() { L(N()); R.X(); }
}
//// FILE R.cs
class R { public static void X() { P.L("no" + new System.Random(1)); } }
//// FILE Q.cs
class Q { }
