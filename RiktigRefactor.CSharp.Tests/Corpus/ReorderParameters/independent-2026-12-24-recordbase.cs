// ATTACK a y,x
using System;
record RB
{
    public string S;
    public /*@a*/RB(int x, int y) { S = x + "-" + y; }
}
record R(int A, int C) : RB(A, C);
class P
{
    static void Main()
    {
        Console.WriteLine(new R(1, 2).S);
    }
}
