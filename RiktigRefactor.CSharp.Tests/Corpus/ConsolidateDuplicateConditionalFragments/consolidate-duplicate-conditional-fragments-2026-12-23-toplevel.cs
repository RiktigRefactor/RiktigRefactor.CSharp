// ATTACK a -
// ATTACK b -
using System;
int x = args.Length;
/*@a*/if (x == 0)
{
    x++;
    Console.WriteLine(x);
}
else
{
    x--;
    Console.WriteLine(x);
}
/*@b*/if (x == 0)
{
    x++;
    return;
}
else
{
    x--;
    return;
}
