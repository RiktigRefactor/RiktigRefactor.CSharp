// ATTACK a -
// ATTACK b -
using System;
using System.Threading.Tasks;
int x = args.Length;
await Task.Yield();
/*@a*/if (x == 0)
{
    x++;
    await Task.Yield();
}
else
{
    x--;
    await Task.Yield();
}
Console.WriteLine(x);
/*@b*/if (x == 0)
{
    x++;
    return x;
}
else
{
    x--;
    return x;
}
class Q { }
