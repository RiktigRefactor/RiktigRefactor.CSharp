// ATTACK a Program
// ATTACK b Program
// ATTACK c Program
// ATTACK d Q
using System;
using static US;
int local = 5;
Console.WriteLine(M(1) + local);
Console.WriteLine(P.M(2L) + P.N(1) + P.Loc(1) + Program.Stay(1));
string Loc(int x) => "local func";
Console.WriteLine(Loc(1));
static class US { public static string M(int x) => "US.M(int)"; }
class P
{
    public static string /*@a*/M(long x) => "P.M(long)";
    public static string /*@b*/N(long x) => "P.N";
    public static string /*@c*/Loc(long x) => "P.Loc";
}
partial class Program
{
    public static string /*@d*/Stay(long x) => "Stay";
}
class Q { }
