// ATTACK a value
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static string Side() { Console.WriteLine("side"); return "a"; }
    static void Main()
    {
        string s = null;
        Console.WriteLine(s?.IndexOf(/*[a*/Side()/*]a*/) == null);
    }
}
