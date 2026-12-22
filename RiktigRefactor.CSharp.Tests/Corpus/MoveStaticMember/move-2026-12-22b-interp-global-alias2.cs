// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
// ATTACK d Q
using System;
class Fmt : IFormattable { public string ToString(string? format, IFormatProvider? p) => "FMT[" + format + "]"; }
class P
{
    public static int /*@a*/M(int x) => x + 1;
    public const int /*@b*/K = 5;
    public static int /*@c*/F = 3;
    public static int /*@d*/G => 4;
}
class Q { }
class Prog
{
    static Fmt global = new Fmt();
    static int Q => 2;
    static void Main()
    {
        Console.WriteLine($"a{P.M(1)}b");
        Console.WriteLine($@"a{P.K}b");
        Console.WriteLine($"""a{P.F}b""");
        Console.WriteLine($"a{P.G,5}b");
        Console.WriteLine(Q);
    }
}
