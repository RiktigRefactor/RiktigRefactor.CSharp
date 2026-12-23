// ATTACK a -
using System;
bool p = Environment.ProcessorCount > 0;
/*@a*/if (p && Console.Out != null)
    Console.WriteLine("s");
