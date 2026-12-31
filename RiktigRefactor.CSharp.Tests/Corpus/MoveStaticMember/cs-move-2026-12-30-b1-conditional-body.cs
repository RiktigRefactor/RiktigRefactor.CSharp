// ATTACK a Q
using System;
using System.Diagnostics;
class P
{
    static void Main() { R.F(); }
}
//// FILE R.cs
#define FOO
using System;
using System.Diagnostics;
class R { [Conditional("FOO")] public static void L(string s) => Console.WriteLine(s); public static void /*@a*/F() { L("hi"); Console.WriteLine("F"); } }
//// FILE Q.cs
class Q { }
