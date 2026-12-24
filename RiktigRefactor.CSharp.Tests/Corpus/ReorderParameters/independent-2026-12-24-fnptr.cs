// ATTACK a y,x
using System;
unsafe class P
{
    static int /*@a*/Sub(int x, int y) => x - y;
    static void Main()
    {
        delegate*<int, int, int> f = &Sub;
        Console.WriteLine(f(5, 3));
        Console.WriteLine(Sub(5, 3));
    }
}
