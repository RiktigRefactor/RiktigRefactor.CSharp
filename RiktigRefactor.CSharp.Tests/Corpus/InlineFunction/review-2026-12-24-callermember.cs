// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static string Who([CallerMemberName] string n = "") => n;
    static string F() => Who();
    static void Main()
    {
        Console.WriteLine(/*@a*/F());
    }
}
