// ATTACK 1 T
// ATTACK 2 T
// ATTACK 3 T
// ATTACK 4 T2
// ATTACK 5 T3
// ATTACK 6 T4
// ATTACK 7 T5
// ATTACK 8 T6
using System;
static class S {
    public static int /*@1*/_;
    public static string /*@2*/nameof(object o) => "hijack";
    public static int /*@3*/rate = 100;
    public static int /*@4*/rate2 = 100;
    public static string /*@5*/BodyDiscard() { _ = Compute(); int.TryParse("12", out _); return "bd"; }
    static int Compute() => 42;
    public static string /*@6*/BodyNameof() => nameof(BodyNameof);
    public const int /*@7*/var = 3;
    public static int /*@8*/field = 3;
}
static class T { public static int Count = 3;
    public static void Run() { _ = Calc(); int.TryParse("77", out _); }
    static int Calc() => 99;
    public static string Nm() => nameof(Count); }
class T2(int rate, int rate2) { public int Get() => rate + rate2; }
static class T3 { public static int _ = 1; }
static class T4 { public static string nameof(object o) => "hijack"; }
static class T5 { public static string Go() { var x = 5; return x.GetType().Name; } }
class T6 { public static int P { get => field; set => field = value + 1; } }
static class Program { static void Main() {
    T.Run(); Console.WriteLine(S._); Console.WriteLine(T.Nm()); Console.WriteLine(S.nameof(1)); Console.WriteLine(new T2(5, 6).Get() + S.rate + S.rate2);
    Console.WriteLine(S.BodyDiscard() + T3._); Console.WriteLine(S.BodyNameof()); Console.WriteLine(T5.Go() + S.var); T6.P = 5; Console.WriteLine(T6.P + S.field); } }
