// ATTACK a Q
// ATTACK b R
#define FOO
using System;
using System.Diagnostics;
class P
{
    public static void /*@a*/Work(int x) { L.Log("work " + x); Console.WriteLine("did " + x); }
    public static void /*@b*/Work2(int x) { L.Log2("work2 " + x); Console.WriteLine("did2 " + x); }
    static void Main() { Work(1); Work2(2); Q.Run(); R.Run(); }
}
//// FILE L.cs
using System;
using System.Diagnostics;
static class L
{
    [Conditional("FOO")] public static void Log(string s) => Console.WriteLine("log " + s);
    [Conditional("BAR")] public static void Log2(string s) => Console.WriteLine("log2 " + s);
}
//// FILE Q.cs
using System;
class Q { public static void Run() { L.Log("q"); L.Log2("q"); } }
//// FILE R.cs
#define BAR
using System;
class R { public static void Run() { L.Log("r"); L.Log2("r"); } }
