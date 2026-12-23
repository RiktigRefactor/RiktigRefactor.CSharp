// ATTACK a -
using System;
/*@a*/if (args.Length == 0)
{
    if (G.O() is int x)
    {
        Console.WriteLine("in " + x);
    }
}
int y = 5;
Console.WriteLine(y);
static class G { public static object O() => 7; }
