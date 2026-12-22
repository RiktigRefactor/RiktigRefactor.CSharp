// ATTACK a Q
// ATTACK b Q
using System;
using System.Diagnostics;
partial class P
{
    public static void /*@a*/Work(int x) { L.Log("work " + x); Console.WriteLine("did " + x); }
    static void Main() { Work(1); Work2(2); }
}
//// FILE P2.cs
#define FOO
using System;
partial class P
{
    public static void /*@b*/Work2(int x) { L.Log("work2 " + x); Console.WriteLine("did2 " + x); }
}
//// FILE L.cs
using System;
using System.Diagnostics;
static class L
{
    [Conditional("FOO")] public static void Log(string s) => Console.WriteLine("log " + s);
}
//// FILE Q1.cs
#define FOO
partial class Q { }
//// FILE Q2.cs
partial class Q { }
