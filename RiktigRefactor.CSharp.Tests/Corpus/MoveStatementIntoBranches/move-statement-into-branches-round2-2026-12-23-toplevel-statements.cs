// ATTACK a -
// ATTACK b -
// ATTACK c -
using System;
using System.Threading.Tasks;
int count = args.Length;
if (count > 0)
{
    Console.WriteLine("args");
}
else
{
    Console.WriteLine("none");
}
/*@a*/count += Helper.Twice(3);
Console.WriteLine(count);
if (count > 5)
{
    await Task.Yield();
}
else
{
    Console.WriteLine("small");
}
/*@b*/await Show(count);
if (count > 5)
{
    Console.WriteLine("big");
}
else
{
    return;
}
/*@c*/return;
async Task Show(int n) { await Task.Yield(); Console.WriteLine("show " + n); }
static class Helper { public static int Twice(int x) => x * 2; }
