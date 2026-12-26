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
        int x = 1;
        L(x);
        /*@a*/x = 2;
        L(x);
        /*@b*/x = x + 1;
        L(x + x);
        /*@c*/x = 5;
    }
}
