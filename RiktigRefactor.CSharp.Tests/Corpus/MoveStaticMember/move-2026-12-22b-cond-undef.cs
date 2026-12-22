// ATTACK a Q
// ATTACK b Q
#undef DEBUG
#undef TRACE
using System;
using System.Diagnostics;
class P
{
    public static void /*@a*/Work(int x) { L.Log("work " + x); L.Log2("t"); Console.WriteLine("did " + x); }
    public static int /*@b*/Prop { get { int n = 0; L.Inc(ref n); return n; } }
    static void Main() { Work(1); Console.WriteLine(Prop); }
}
//// FILE L.cs
#define DEBUG
#define TRACE
using System;
using System.Diagnostics;
static class L
{
    [Conditional("DEBUG")] public static void Log(string s) => Console.WriteLine("log " + s);
    [Conditional("TRACE")] public static void Log2(string s) => Console.WriteLine("log2 " + s);
    [Conditional("DEBUG")] public static void Inc(ref int n) => n++;
}
//// FILE Q.cs
class Q { }
