// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
// ATTACK d Q
// ATTACK e Q
// ATTACK f Q
using System;
class P
{
    public static int /*@a*/a = 5;
    public static int b = 5;
    public static int c = 6;
}
class P2
{
    public static int /*@b*/a = 5;
    public static int? b;
}
class P3
{
    public static int /*@c*/a = 5;
    public static int? b = 3;
}
class P4
{
    public static int /*@d*/a = 5;
    public static Action? b;
    public static int? P => 1;
}
class P5
{
    public static int /*@e*/a = 5;
    public static string s = "x";
    public static long l = 5;
}
class P6
{
    public static int /*@f*/a = 5;
    public static event Action? E { add { ev += value; } remove { ev -= value; } }
    public static Action? ev;
    public static int? X { get => s; set => s = value; }
    public static int? s;
}
class Q { }
class Prog { static void Main() { Console.WriteLine(P.a + P.b + P.c + P2.a + P3.a + P4.a + P5.a + P6.a); } }
