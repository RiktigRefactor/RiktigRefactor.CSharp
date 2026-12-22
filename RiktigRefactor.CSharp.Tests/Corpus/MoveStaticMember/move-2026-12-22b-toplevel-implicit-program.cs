// ATTACK a Program
// ATTACK b Q
// ATTACK c Program
using System;
Console.WriteLine(P.N(1));
Console.WriteLine(Loc(1));
static string /*@b*/Loc(int x) => "local func";
class P
{
    public static string /*@a*/N(long x) => "P.N";
    public const int /*@c*/K = 1;
}
class Q { }
