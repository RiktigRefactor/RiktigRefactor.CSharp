// ATTACK a -
// ATTACK b -
using System;
using System.Threading.Tasks;
int z = args.Length;
if (z % 2 == 0)
{
    await Task.Yield();
    Console.WriteLine("t");
}
else
{
    Console.WriteLine("e");
}
/*@a*/await Task.Delay(1);
Console.WriteLine("after");
if (z > 5)
{
    return 3;
}
else
{
    Console.WriteLine("e2");
}
/*@b*/return 0;
