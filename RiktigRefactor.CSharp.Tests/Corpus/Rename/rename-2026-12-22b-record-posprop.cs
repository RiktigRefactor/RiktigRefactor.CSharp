// ATTACK a X
// ATTACK b2 P
// ATTACK c X
// ATTACK d X
// ATTACK e Z
// ATTACK f Y
using System;
record Base { public int /*@e*/X { get; init; } = 7; public int /*@d*/W { get; init; } = 8; }
record D(int /*@a*/Y) : Base;
record E(int /*@f*/X) : Base;
record F(int /*@c*/P) { public int /*@b2*/X { get; init; } = 42; }
record G(int Z) : Base;
class P
{
    static void Main()
    {
        var d = new D(1);
        Console.WriteLine(d);
        Console.WriteLine(d.Y);
        Console.WriteLine(new E(2));
        Console.WriteLine(new F(3));
        Console.WriteLine(new G(4));
        d.Deconstruct(out int q);
        Console.WriteLine(q);
    }
}
