// ATTACK 1 T
// ATTACK 1_2 U
// ATTACK 2 T
// ATTACK 3 T
// ATTACK 3_2 U
// ATTACK 1_3 New --create-target
using System;
static class S {
    static int X = L.Log("S.X");
    public static int /*@1_2*//*@1_3*//*@1*/M() { Console.WriteLine("M"); return 2; }
    public static int /*@2*/R() { Console.WriteLine("R"); return X; }
    public static int /*@3_2*//*@3*/P => 7;
}
static class L { public static int Log(string s) { Console.WriteLine(s); return 1; } }
static class T { static int Y = L.Log("T.Y"); public static int Get() => Y; }
static class U { static U() { Console.WriteLine("U cctor"); } public static void Touch() { } }
static class Program { static void Main() {
    Console.WriteLine(S.M()); Console.WriteLine(S.P); Console.WriteLine(T.Get()); Console.WriteLine(S.R()); U.Touch(); } }
