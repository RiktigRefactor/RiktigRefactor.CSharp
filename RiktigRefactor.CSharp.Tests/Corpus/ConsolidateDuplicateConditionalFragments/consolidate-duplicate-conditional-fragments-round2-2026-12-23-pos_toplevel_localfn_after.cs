// ATTACK a -
using System;
bool d = args.Length == 0;
int n = 0;
/*@a*/if (d)
{
    n++;
    Show();
}
else
{
    n--;
    Show();
}
void Show() => Console.WriteLine("S" + n);
