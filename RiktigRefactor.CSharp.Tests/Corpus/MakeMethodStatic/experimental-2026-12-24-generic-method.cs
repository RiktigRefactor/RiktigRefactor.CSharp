// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    string /*@a*/Name<T>(T x) => typeof(T).Name + GetType().Name;
    static void Main()
    {
        Console.WriteLine(new P().Name<string>("x") + new P().Name(1));
    }
}
