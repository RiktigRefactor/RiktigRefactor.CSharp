// ATTACK a y,x
using System;
class Pt { }
static class X
{
    public static void /*@a*/Deconstruct(this Pt p, out int x, out int y) { x = 1; y = 2; }
}
class P
{
    static void Main()
    {
        var (a, b) = new Pt();
        Console.WriteLine(a + " " + b);
        Console.WriteLine(new Pt() is (1, 2));
    }
}
