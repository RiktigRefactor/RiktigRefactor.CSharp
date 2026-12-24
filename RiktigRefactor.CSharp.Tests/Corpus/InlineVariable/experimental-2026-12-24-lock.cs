// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static void Main()
    {
        var /*@a*/value = new object();
        lock (value) { Console.WriteLine("in"); }
    }
}
