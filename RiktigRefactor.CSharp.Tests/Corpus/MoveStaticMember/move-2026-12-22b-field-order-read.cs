// ATTACK a Q
// ATTACK b Q
// ATTACK c Q2
// ATTACK d Q3
using System;
class P
{
    public static int /*@a*/x = 5;
    public static readonly int /*@b*/r = 7;
    public static int /*@c*/x2 = 5;
    public static int /*@d*/x3 = 5;
}
class Q
{
    public static int y = P.x + 1;
    public static int z = P.r + 1;
}
class Q2
{
    public static int y = Get();
    static int Get() => P.x2 + 1;
}
class Q3
{
    public static Func<int> f = () => P.x3 + 1;
    public static int y = f();
}
class Prog { static void Main() { Console.WriteLine(Q.y + " " + Q.z + " " + Q2.y + " " + Q3.y + " " + P.x + P.r + P.x2 + P.x3); } }
