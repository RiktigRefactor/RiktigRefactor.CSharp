// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
using System;
using System.Collections.Generic;
var fns = new List<Func<int>>();
foreach (var x in new[] { 1, -2, 3 })
{
    /*@a*/if (x > 0)
    {
        Console.WriteLine(x);
    }
    else
    {
        continue;
    }
    Console.WriteLine("after " + x);
}
for (int i = 0; i < 3; i++)
{
    /*@b*/if (i != 1)
    {
        int v = i;
        fns.Add(() => v++);
    }
    continue;
}
foreach (var f in fns) Console.WriteLine(f() + f());
{
    int k = 0;
    again:
    k++;
    /*@c*/if (k < 3)
    {
        int v = k;
        fns.Add(() => v++);
    }
    else
    {
        goto done;
    }
    goto again;
    done:
    foreach (var f in fns) Console.WriteLine(f() + f());
}
try
{
    /*@d*/if (args.Length == 0)
    {
        Console.WriteLine("no args");
    }
    else
    {
        throw new Exception("args");
    }
    Console.WriteLine("end");
}
finally { Console.WriteLine("fin"); }
