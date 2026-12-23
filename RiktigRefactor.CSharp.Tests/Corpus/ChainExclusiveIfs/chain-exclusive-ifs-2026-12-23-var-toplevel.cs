// ATTACK a -
// ATTACK b -
using System;
int v = int.Parse("1");
/*@a*/if (v == 1)
{
    Console.WriteLine("first");
    Chg();
}
if (v == 2)
{
    Console.WriteLine("second");
}
int w = int.Parse("1");
/*@b*/if (w == 1)
{
    Console.WriteLine("w first");
    Rd();
}
if (w == 2)
{
    Console.WriteLine("w second");
}
void Chg() { v = 2; }
void Rd() { Console.WriteLine(w); }
