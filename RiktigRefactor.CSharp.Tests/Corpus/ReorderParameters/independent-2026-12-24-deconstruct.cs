// ATTACK a y,x
using System;
class Pt
{
    public void /*@a*/Deconstruct(out int x, out int y) { x = 1; y = 2; }
}
class P
{
    static void Main()
    {
        var (a, b) = new Pt();
        Console.WriteLine(a + " " + b);
        Console.WriteLine(new Pt() is (1, 2));
        foreach (var (c, d) in new[] { new Pt() }) Console.WriteLine(c - d);
    }
}
