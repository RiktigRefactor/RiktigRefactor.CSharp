// ATTACK a y,x
using System;
class B
{
    public string S;
    public /*@a*/B(int x, int y) { S = x + "-" + y; }
}
class D(int a, int b) : B(a, b);
record R(int A, int C) : RB(A, C);
record RB
{
    public string S;
    public RB(int x, int y) { S = x + "-" + y; }
}
class P
{
    static void Main()
    {
        Console.WriteLine(new D(1, 2).S);
        B t = new(3, 4);
        Console.WriteLine(t.S);
        Console.WriteLine(new B(y: 5, x: 6).S);
    }
}
