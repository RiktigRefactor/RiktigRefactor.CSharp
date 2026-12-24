// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static void F() { }
    static void Main()
    {
        var list = new List<Action>();
        /*@a*/for (var i = 0; i < 2; i++)
        {
            list.Add(() => Console.Write(1));
        }
        Console.WriteLine(list[0] == list[1]);
    }
}
