// ATTACK a Q
// ATTACK b Q2
using System;
class P
{
    public static readonly int /*@a*/x = 5;
    public static readonly int z = x + 1;
}
class Q
{
    public static readonly int w = P.z;
}
class P2
{
    public const int c = 5;
    public static readonly int /*@b*/x = 5;
    public static readonly int z = c + 1;
}
class Q2
{
    public static readonly int w = P2.z + P2.x;
}
class Prog { static void Main() { Console.WriteLine(P.z + " " + Q.w + " " + P.x); Console.WriteLine(Q2.w + " " + P2.z); } }
