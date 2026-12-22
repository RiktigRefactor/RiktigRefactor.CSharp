// ATTACK 1 T
// ATTACK 2 T
// ATTACK 3 T
// ATTACK 4 T
// ATTACK 5 T
// ATTACK 6 T
// ATTACK 7 T
// ATTACK 8 T
// ATTACK 9 T
// ATTACK 10 T
// ATTACK 11 T
// ATTACK 12 T
// ATTACK 13 T
using System;
using System.Collections.Generic;
static class L { public static int Log(string s) { Console.WriteLine(s); return 1; } }
static class S {
    public static int Init = L.Log("S.Init");
    public static int /*@1*/P1 => field + 1;
    public static int /*@2*/P2 { get; set; }
    public static int /*@3*/P3 { get => 1; set => field = value; }
    public static int /*@4*/P4 { get { Func<int> f = () => field; return f(); } }
    public static int /*@5*/P5 { get { int g() => field; return g(); } }
    public static event Action? /*@6*/E6;
    public static int /*@7*/P7 { get; } = 4;
    public static int /*@8*/F8;
    public static int /*@9*/F9 = 9;
    public static readonly decimal /*@10*/D10 = 1.5m;
    public const decimal /*@11*/K11 = 2.5m;
    public static List<int> /*@12*/P12 { get => field ??= new List<int>(); }
    public static int /*@13*/P13 { get => @field; } static int field = 13;
}
static class T { public static int Y = L.Log("T.Y"); }
static class Program { static void Main() {
    Console.WriteLine("start");
    Console.WriteLine(S.P1); Console.WriteLine("a"); Console.WriteLine(T.Y);
    S.P2 = 5; Console.WriteLine(S.P2); S.P3 = 4; Console.WriteLine(S.P3); Console.WriteLine(S.P4); Console.WriteLine(S.P5);
    S.E6 += () => { }; Console.WriteLine(S.P7); Console.WriteLine(S.F8); Console.WriteLine(S.F9); Console.WriteLine(S.D10); Console.WriteLine(S.K11);
    Console.WriteLine(S.P12.Count); Console.WriteLine(S.P13); Console.WriteLine(S.Init); } }
