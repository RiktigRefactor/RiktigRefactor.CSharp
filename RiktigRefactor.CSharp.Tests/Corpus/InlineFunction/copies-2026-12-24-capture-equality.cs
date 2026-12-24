// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static int F(int x) => x;
    static Action M()
    {
        var y = /*@a*/F(3);
        return () => Console.Write(y);
    }
    static void Main()
    {
        Console.WriteLine(M() == M());
    }
}
