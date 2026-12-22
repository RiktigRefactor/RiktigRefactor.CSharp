// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
using System;
class P
{
    public static int /*@a*/M(int x) => x + 1;
    public const int /*@b*/K = 5;
    public static int /*@c*/F = 3;
}
class Q { }
class Prog
{
    static void Main()
    {
        int Q = 2; int global = 42;
        Console.WriteLine($"{P.M(1)}");
        Console.WriteLine($"{P.K}");
        Console.WriteLine($"{P.F:X}");
        Console.WriteLine(Q + global);
    }
}
