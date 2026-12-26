// ATTACK a second
// ATTACK b second
// ATTACK c second
using System;
struct S
{
    public int V;
    public S(int v) { V = v; }
    public readonly void Show(int other) => Console.WriteLine(V + " " + other);
}
class P
{
    static int First(in int a, int b) => a;
    static void Main()
    {
        int x = 0;
        Console.WriteLine(x);
        /*@a*/x = 2;
        Console.WriteLine(x.CompareTo(x = 5));
        S s = new S(1);
        Console.WriteLine(s.V);
        /*@b*/s = new S(2);
        s.Show((s = new S(3)).V);
        int y = 0;
        Console.WriteLine(y);
        /*@c*/y = 2;
        Console.WriteLine(First(y, y = 5));
    }
}
