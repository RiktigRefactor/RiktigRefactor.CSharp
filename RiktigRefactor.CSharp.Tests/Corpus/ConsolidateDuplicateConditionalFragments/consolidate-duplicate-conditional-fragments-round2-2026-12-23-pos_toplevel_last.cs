// ATTACK a -
using System;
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