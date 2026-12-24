// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static Action Make()
    {
        int x;
        return () =>
        {
            /*@a*/x = 1;
        };
    }
    static void Main() { Console.WriteLine(Make() == Make()); }
}
