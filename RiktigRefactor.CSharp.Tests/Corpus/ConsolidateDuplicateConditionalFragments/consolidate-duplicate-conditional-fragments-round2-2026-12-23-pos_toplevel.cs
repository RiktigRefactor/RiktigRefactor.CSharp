// ATTACK a -
// ATTACK b -
using System;
foreach (var c in new[] { true, false })
{
    Console.WriteLine(c);
}
bool d = args.Length == 0;
int n = 0;
/*@a*/if (d)
{
    n++;
    Console.WriteLine("S" + n);
}
else
{
    n--;
    Console.WriteLine("S" + n);
}
/*@b*/if (!d)
{
    n++;
    Console.WriteLine("T" + n);
}
else
{
    n--;
    Console.WriteLine("T" + n);
}
static class Q { }
