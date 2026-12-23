// ATTACK a -
using System;
using System.Collections.Generic;
var fs = new List<Func<int>>();
int n = 0;
top:
n++;
/*@a*/if (n < 4 && S.F(n, out var x))
{
    fs.Add(() => x);
    goto top;
}
foreach (var f in fs) Console.WriteLine(f());
static class S { public static bool F(int n, out int v) { v = n; return true; } }
