// ATTACK a Q
// ATTACK b Q
#define FOO
using System;
using System.Diagnostics;
class P
{
    [Conditional("FOO")] public static void /*@a*/Log(string s) => Console.WriteLine("log " + s);
    [Conditional("FOO"), Conditional("BAR")] public static void /*@b*/Log2(string s) => Console.WriteLine("log2 " + s);
    static int n;
    static int Next() => ++n;
    static void Main() { Log("a" + Next()); Log2("b" + Next()); Console.WriteLine(n); Other.Run(); Console.WriteLine(n); }
    public static int N2() => Next();
}
//// FILE Other.cs
using System;
class Other { public static void Run() { P.Log("o" + P.N2()); P.Log2("o" + P.N2()); } }
//// FILE Q.cs
#define BAR
class Q { }
