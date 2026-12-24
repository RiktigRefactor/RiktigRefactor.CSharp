// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class Q { static int s = Init(); static int Init() { Console.WriteLine("init"); return 1; } public static int Get(int x) => x + s; }
class P
{
    static void Main()
    {
        Console.WriteLine("start");
        Console.WriteLine(/*@a*/Q.Get(3));
        Console.WriteLine("end");
    }
}
