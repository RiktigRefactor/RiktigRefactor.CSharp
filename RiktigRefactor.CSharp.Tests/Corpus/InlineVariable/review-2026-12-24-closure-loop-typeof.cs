// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static void Main() => M(3);
    static void M(int p)
    {
        var list = new List<Action>();
        for (var i = 0; i < 2; i++)
        {
            var /*@a*/value = typeof(P);
            void F() => Console.Write(value);
            list.Add(() => Console.Write(value));
        }
        Console.WriteLine(list[0] == list[1]);
    }
}
