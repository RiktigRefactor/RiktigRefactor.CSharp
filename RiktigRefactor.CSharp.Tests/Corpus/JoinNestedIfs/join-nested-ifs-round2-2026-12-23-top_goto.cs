// ATTACK a -
using System;
using System.Collections.Generic;
object o = 3; bool a = true; int n = 0; var fs = new List<Func<int>>();
L:
/*@a*/if (a)
{
    if (o is int t)
    {
        n++;
        Console.WriteLine(t + n);
    }
}
if (n < 3) goto L;
