// ATTACK a -
using System;
bool p = Environment.ProcessorCount > 0;
Console.WriteLine("x");
/*@a*/if (p && Console.Out != null) {
    Console.WriteLine("s"); }