// ATTACK 1 T
using System;
static class L { public static int Log(string s) { Console.WriteLine(s); return 1; } }
static class S {
    public static int Init = L.Log("S.Init");
    public static int Back = 2;
    public static int /*@1*/Zz { get { Func<int> f = () => field; return f(); } }
}
static class T { public static int Y = 1; }
static class Program { static void Main() {
    Console.WriteLine("start"); Console.WriteLine(S.Zz); Console.WriteLine("mid"); Console.WriteLine(T.Y); Console.WriteLine("mid2"); Console.WriteLine(S.Init); Console.WriteLine("end"); } }
