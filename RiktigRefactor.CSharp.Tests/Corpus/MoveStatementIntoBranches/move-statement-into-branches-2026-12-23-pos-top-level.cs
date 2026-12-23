// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
using System;
for (int k = 0; k < 3; k++)
{
    Console.WriteLine(k);
}
int z = args.Length;
if (z % 2 == 0)
{
    Console.WriteLine("t");
}
else
{
    Console.WriteLine("e");
}
/*@a*/Console.WriteLine("s" + z);
if (z == 0)
{
    using var d = new D();
    Console.WriteLine("t2");
}
else
{
    Console.WriteLine("e2");
}
/*@b*/Console.WriteLine("s2");
if (z == 0)
{
    int total = 1;
    Console.WriteLine(total);
}
else
{
    Console.WriteLine("e3");
}
/*@c*/G.total = 5;
Console.WriteLine(G.total);
if (z == 0)
{
    Console.WriteLine("t4");
}
else
{
    Console.WriteLine("e4");
}
/*@d*/return;
class D : IDisposable { public void Dispose() => Console.WriteLine("disp"); }
static class G { public static int total; }
