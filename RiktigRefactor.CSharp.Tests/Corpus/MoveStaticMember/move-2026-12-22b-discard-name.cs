// ATTACK a Q
// ATTACK b Q2
// ATTACK c Q3
// ATTACK d Q4
// ATTACK e Q5
// ATTACK f Q6
using System;
using static Q6;
class P
{
    public static int /*@a*/_ { get => 0; set => Console.WriteLine("setter " + value); }
    static int store;
}
class P2 { public static int /*@b*/_ = 0; }
class P3 { public static int /*@c*/_ { get => 0; set => Console.WriteLine("setter3 " + value); } }
class P4 { public const int /*@d*/_ = 5; }
class P5 { public static object /*@e*/_ { get => 0; set => Console.WriteLine("setter5 " + value); } }
class P6 { public static int /*@f*/_ { get => 0; set => Console.WriteLine("setter6 " + value); } }
class Q
{
    public static void Run() { _ = Compute(); }
    static int Compute() => 42;
}
class Q2
{
    public static void Run() { int.TryParse("7", out _); _ = 9; }
}
class Q3 { public class Nested { public static void Run() { _ = 3; (_, var y) = (4, 5); } } }
class Q4 { public static string Run(int x) { switch (x) { case 5: return "five"; default: return "other"; } } public static string Run2(object o) => o is int _ ? "int" : "no"; }
class Q5 { }
class Q5D : Q5 { public static void Run() { _ = "str"; foreach (var _ in new[] { 1 }) { } } }
class Q6 { }
class Prog
{
    static void Main()
    {
        Q.Run(); Q2.Run(); Console.WriteLine(P2._); Q3.Nested.Run(); Console.WriteLine(Q4.Run(5) + Q4.Run2(1)); Q5D.Run();
        _ = 77;
        Console.WriteLine(P._ + P3._ + P4._ + P6._ + (P5._?.ToString() ?? ""));
    }
}
