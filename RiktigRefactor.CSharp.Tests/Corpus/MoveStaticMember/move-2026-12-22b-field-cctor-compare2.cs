// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
// ATTACK d Q
// ATTACK e Q
using System;
class P
{
    public static int /*@a*/a = 5;
    public static int b = 5;
}
class P2
{
    public static int /*@b*/a = 5;
    public static int b = 5;
    public static int c = 5;
}
class P3
{
    public static int a = 5;
    public static int /*@c*/b = 5;
    public static int c = 5;
}
class P4
{
    public static int a = 5;
    public static int b = 5;
    public static int /*@d*/c = 5;
}
class P5
{
    public static int a = 1;
    public static int /*@e*/b = 2;
    public static int c = 3;
    public static int d = 4;
}
class Q { }
class Prog { static void Main() { Console.WriteLine(P.a + P.b + P2.a + P3.b + P4.c + P5.b); } }
