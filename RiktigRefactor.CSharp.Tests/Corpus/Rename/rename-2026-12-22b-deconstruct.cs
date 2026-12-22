// ATTACK a Deconstruct
// ATTACK b Split
// ATTACK c Deconstruct
// ATTACK d Deconstruct
using System;
class A
{
    public void /*@a*/Parts(out int x, out int y) { x = 1; y = 2; }
    public void /*@b*/Deconstruct(out int x, out string y) { x = 5; y = "five"; }
}
static class X
{
    public static void Deconstruct(this A a, out int x, out int y) { x = 10; y = 20; }
    public static void Deconstruct(this B b, out int x, out int y) { x = 30; y = 40; }
    public static void /*@d*/Take(this object b, out long x, out long y) { x = 50; y = 60; }
}
class B
{
    public void /*@c*/Parts(out long x, out long y) { x = 3; y = 4; }
}
class P
{
    static void Main()
    {
        var (p, q) = new A();
        Console.WriteLine($"{p} {q}");
        var (r, s) = new B();
        Console.WriteLine($"{r} {s}");
        (long u, long v) = new B();
        Console.WriteLine($"{u} {v}");
        if (new A() is (int m, string n)) Console.WriteLine($"{m} {n}");
        object o = new B();
        if (o is B(var k, var l)) Console.WriteLine($"{k} {l}");
    }
}
