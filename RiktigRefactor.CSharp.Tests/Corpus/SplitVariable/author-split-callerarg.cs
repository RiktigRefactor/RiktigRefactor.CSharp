// ATTACK a second
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void L(object o) => Console.WriteLine(o);
    static void Main()
    {
        int x = 1; L(x);
        /*@a*/x = 2; T(x);
    }
    static void T(int v, [System.Runtime.CompilerServices.CallerArgumentExpression("v")] string s = "") => L(s + v);
}
