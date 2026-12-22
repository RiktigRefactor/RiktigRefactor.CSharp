// ATTACK 1 T
using System;
static class L { public static int Log(string s) { Console.WriteLine(s); return 1; } }
static class S {
    public static int Init = 1;
    public static int Back = 2;
    public static event Action /*@1*/Zz { add { Console.WriteLine("add"); } remove { } }
}
static class T { public static int Y = L.Log("T.Y"); }
static class Program { static void Main() {
    Console.WriteLine("start"); S.Zz += () => { }; Console.WriteLine("mid"); Console.WriteLine(T.Y); Console.WriteLine("mid2"); Console.WriteLine(S.Init); Console.WriteLine("end"); } }
