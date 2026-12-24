// ATTACK a y,x
using System;
class P
{
    static void Main()
    {
        int n = 0;
        string /*@a*/L(int x, int y = 5) => x + "-" + y + "-" + n;
        Console.WriteLine(L(1));
        Console.WriteLine(L(n++, n++));
        Console.WriteLine(L(y: n++, x: n++));
        Func<int, int, string> f = (a, b) => L(a, b);
        Console.WriteLine(f(1, 2));
    }
}
