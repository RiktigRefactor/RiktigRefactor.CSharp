// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
// ATTACK d Q
using System;
using static Q;
class P
{
    public static string /*@a*/M(int x) => "P.M(int)";
    public static string M(long x) => "P.M(long)";
    public static string /*@b*/N(int x) => "P.N(int)";
    public static string /*@c*/O(int x) => "P.O(int)";
    public static string /*@d*/R(int x) => "P.R(int)";
    public static string Go(dynamic d) => R(d);
}
class Q
{
    public static string N(long x) => "Q.N(long)";
    public static string Go(dynamic d) => O(d);
    static string O(long x) => "Q.O(long)";
}
class QD : Q { public static string Go2(dynamic d) => N(d); }
class Prog
{
    static void Main()
    {
        dynamic i = 1, l = 1L;
        Console.WriteLine(P.M(i) + P.M(l) + Q.N(i) + QD.Go2(i) + N(i) + P.N(1) + Q.Go(i) + P.O(2) + P.Go(i));
    }
}
