// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
// ATTACK d Q
// ATTACK e Q
// ATTACK f Q
using System;
class P
{
    public static int /*@a*/M(int x) => x + 1;
    public const int /*@b*/K = 5;
    public static int /*@c*/F = 3;
    public static int /*@d*/G => 4;
    public const string /*@e*/S = "s";
    public static event Action? /*@f*/Ev;
}
class Q { }
class Prog
{
    static int Q => 2;
    const string CS = $"{P.S}!";
    static void Main()
    {
        Console.WriteLine($"a{P.M(1)}b");
        Console.WriteLine($@"a{P.K}b");
        Console.WriteLine($"""a{P.F}b""");
        Console.WriteLine($"a{P.G,5}b{(P.G)}{P.G + 1}{nameof(P.G)}");
        Console.WriteLine(Q + CS);
        Console.WriteLine($"{new Action(() => P.Ev += null)}");
    }
}
