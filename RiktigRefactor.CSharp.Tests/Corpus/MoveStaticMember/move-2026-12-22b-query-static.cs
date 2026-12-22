// ATTACK a Q
// ATTACK b Q
using System;
class B
{
    public static int Select(Func<int, int> f) => f(100);
}
class P : B
{
    public new static int /*@a*/Select(Func<int, int> f) => f(1);
    public static int /*@b*/Where(Func<int, bool> f) => f(1) ? 1 : 0;
}
class Q { }
class Prog
{
    static void Main()
    {
        var r = from x in P select x + 1;
        Console.WriteLine(r);
    }
}
