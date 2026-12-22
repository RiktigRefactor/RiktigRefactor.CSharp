// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
// ATTACK d Q
using System;
using static US;
static class US { public static string M3(object x) => "US.M3"; public static string M4(int x) => "US.M4"; }
class QB { public static string M(int x) => "QB.M(int)"; public static string M2(int x) => "QB.M2"; }
class Q : QB { }
class QD : Q { public static string Go() => M(1) + M2(1); }
class P
{
    public static string /*@a*/M(long x) => "P.M(long)";
    public static string /*@b*/M2<T>(T x) => "P.M2<T>";
    public static string /*@c*/M3(int x) => "P.M3";
    public static string /*@d*/M4(long x, int y = 0) => "P.M4";
}
class Other
{
    public static string Go() => Q.M(1) + Q.M2(1) + QD.M(1);
}
class QN : Q { class Deep { public static string Go() => M3(1) + M4(1); } public static string Go2() => Deep.Go(); }
class Prog { static void Main() { Console.WriteLine(QD.Go() + Other.Go() + QN.Go2() + P.M(1) + P.M2(1) + P.M3(1) + P.M4(1)); } }
