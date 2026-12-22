// ATTACK a Q
// ATTACK b Q
// ATTACK c Q2
// ATTACK d Q3
using System;
class Fmt : IFormattable { public string ToString(string? format, IFormatProvider? p) => "FMT[" + format + "]"; }
class P
{
    public static int Rate = 2;
    public const int Lim = 3;
    public static string /*@a*/A() => $"a{Rate}b";
    public static string /*@b*/B() => $"a{Lim,4}b" + Rate;
    public static string /*@c*/C() => $"a{Rate}b";
    public static string /*@d*/D() => $"a{Rate:X}b{Lim}";
}
class Q
{
    public static Fmt global = new Fmt();
    public static int P = 0;
}
class Q2 { public static Fmt global = new Fmt(); }
class Q3 { public static Fmt global = new Fmt(); class P { } }
class Prog { static void Main() { Console.WriteLine(P.A() + P.B() + P.C() + P.D()); } }
