// ATTACK a second
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void L(object o) => Console.WriteLine(o);
    static void Main()
    {
        int x = 1; L(nameof(x));
        /*@a*/x = 2; L(x);
    }
}
