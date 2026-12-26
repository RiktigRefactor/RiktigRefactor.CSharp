// ATTACK a -
// ATTACK b -
// ATTACK c -
using System;
using System.Collections.Generic;
using static Consts;
var fns = new List<Func<int>>();
int i = 0;
/*@a*/if (args.Length > 5)
{
    return 3;
}
else
{
    var Pi = 4;
    Console.WriteLine(Pi);
}
Console.WriteLine(Show());
/*@b*/if (i < 3)
{
    int v = i;
    fns.Add(() => v++);
}
else
{
    return 1;
}
/*@c*/if (i < 3)
{
    int w = i;
    Console.WriteLine(w);
}
return 0;
int Show() => Pi;
static class Consts { public const int Pi = 3; }
