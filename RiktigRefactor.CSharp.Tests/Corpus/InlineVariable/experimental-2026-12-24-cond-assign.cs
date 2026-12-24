// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static object Get() { Console.WriteLine("get"); return 2; }
    static void Main()
    {
        object o = null;
        var /*@a*/value = Get();
        o ??= value;
        Console.WriteLine(o);
    }
}
