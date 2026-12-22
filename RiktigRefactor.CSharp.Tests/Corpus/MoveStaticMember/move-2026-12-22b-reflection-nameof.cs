// ATTACK b Q
using System;
class P
{
    public static int /*@a*/A() => 1;
    public static int /*@b*/B() => 2;
    public static int /*@c*/C = 3;
}
class Q { }
class Prog
{
    static void Main()
    {
        Console.WriteLine(typeof(P).GetMethod("A") != null);
        Console.WriteLine(typeof(P).GetMethod(nameof(P.B)) != null);
        Console.WriteLine(typeof(P).GetField(nameof(P.C)) != null);
    }
}
