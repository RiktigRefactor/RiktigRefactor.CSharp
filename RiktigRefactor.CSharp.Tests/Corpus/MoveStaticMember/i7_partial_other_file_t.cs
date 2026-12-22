// ATTACK 1 T
//// FILE P.cs
using System;
static class L { public const string KS = "k"; public static int Log(string s) { Console.WriteLine(s); return 1; } }
static class S {
    
    public static int /*@1*/Zz = 7;
    public static int Keep = 1;
}
static partial class T { public static int Y = 1;  }
static class Program { static void Main() {
    Console.WriteLine("start"); Console.WriteLine(S.Zz); Console.WriteLine("mid"); Console.WriteLine(T.Y); Console.WriteLine("mid2"); Console.WriteLine(S.Keep); Console.WriteLine("end"); } }
//// FILE Q.cs
using System;
static partial class T { public static int Q = L.Log("T.Q"); }
