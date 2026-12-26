// ATTACK a second
// ATTACK b second
// ATTACK c second
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void L(object o) => Console.WriteLine(o);
    static void Main()
    {
        int x = 1; Func<int> f = () => x; L(f());
        /*@a*/x = 2; L(x + f());
        int y = 1; void G() { y++; }
        /*@b*/y = 5; G(); L(y);
        int z = 1; L(z); /*@c*/z = 2; L((from q in new[] { 1, 2 } where q == z select q).Count());
    }
}
