// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void Main()
    {
        Console.WriteLine(y);
        /*@a*/if (true)
        {
            { int y = 3; Console.WriteLine(y); }
            if (N() is int z) Console.WriteLine(z);
        }
        Console.WriteLine(z);
    }
    static int y = 42, z = 8;
    static object N() => 4;
}
